using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// Shared by the stylized maps: the map of the control panel (NetworkMapElement) and the minimap of the HUD (MinimapUI).
// Topography of the terrain (generated heights, ChunkManager.GeneratedHeightAt: tint by height, shading by slope,
// contour lines), and outlines of objects seen from above (convex hull of their meshes)
public static class MapUtility
{
    public const float ContourStep = 4f;

    public static readonly Color BaseColor = new Color(0.02f, 0.05f, 0.09f);
    public static readonly Color HighColor = new Color(0.06f, 0.16f, 0.24f);
    public static readonly Color ContourColor = new Color(0.2f, 0.65f, 0.85f);
    public static readonly Color GridColor = new Color(0.3f, 0.7f, 1f, 0.08f);
    public static readonly Color BuildingColor = new Color(0.55f, 0.85f, 1f);
    public static readonly Color PlacedColor = new Color(1f, 0.75f, 0.35f);

    // ---------- Topography ----------

    // Fills the texture with the topography of an area (tint and shading): southWest is the world (X, Z) of the bottom
    // left corner, step the meters between two pixels. Texture row 0 is at the bottom (the south). The contour lines are
    // given apart, as segments to draw (DrawContours)
    public static void FillTopography(Texture2D texture, Vector2 southWest, float stepX, float stepY, List<ContourSegment> contours)
    {
        FillTopography(texture, southWest, stepX, stepY, contours, BaseColor, HighColor, 1f);
    }

    // Same, with the colors of the low and high grounds and the opacity of the texture (lighter background of the minimap)
    public static void FillTopography(Texture2D texture, Vector2 southWest, float stepX, float stepY, List<ContourSegment> contours,
        Color lowColor, Color highColor, float alpha)
    {
        FillTopography(texture, southWest, stepX, stepY, contours, lowColor, highColor, alpha, new TopographyOptions());
    }

    // Reading of the relief (minimap): the fine relief of the ground smoothed away, the big rocks added on top, and a
    // minimum height range for the tint (a flat area stays one colour instead of stretching a few metres to full contrast)
    public struct TopographyOptions
    {
        // Radius of the smoothing of the ground heights, metres (0: none)
        public float smoothing;
        // Rocks of the decor at least this tall are added to the relief, metres (0: no rock)
        public float minRockHeight;
        // Smallest height difference between the low and the high colour, metres
        public float minTintRange;
    }

    // Synchronous: the whole topography at once (map of the control panel). The minimap uses TopographyBuild in the
    // background instead (a tile took about 100 ms on the main thread: a freeze each time it was drawn again)
    public static void FillTopography(Texture2D texture, Vector2 southWest, float stepX, float stepY, List<ContourSegment> contours,
        Color lowColor, Color highColor, float alpha, TopographyOptions options)
    {
        var build = new TopographyBuild(texture.width, texture.height, southWest, stepX, stepY, lowColor, highColor, alpha, options, contours != null);
        build.Wait();
        build.ApplyTo(texture, contours);
    }

    /// <summary>
    /// The topography of an area computed over a few frames, off the main thread: the heights (pure TerrainShape) and
    /// their smoothing in a task, the tops of the rocks by a batch of raycasts in a job (RaycastCommand), then the
    /// pixels and the contour lines in a second task. Poll it each frame on the main thread; once it returns true,
    /// ApplyTo uploads the texture. Cancel (or let it finish) before dropping it: it holds native arrays.
    /// </summary>
    public sealed class TopographyBuild
    {
        private readonly int width, height;
        private readonly Vector2 southWest;
        private readonly float stepX, stepY;
        private readonly Color lowColor, highColor;
        private readonly float alpha;
        private readonly TopographyOptions options;
        private readonly bool withContours;

        private float[,] heights;
        private float groundMin, groundMax;
        private Color32[] pixels;
        private readonly List<ContourSegment> segments = new List<ContourSegment>();

        private System.Threading.Tasks.Task heightsTask;
        private System.Threading.Tasks.Task finishTask;

        private Unity.Collections.NativeArray<RaycastCommand> commands;
        private Unity.Collections.NativeArray<RaycastHit> hits;
        private int[] commandCells;
        private float[] commandBottoms;
        private Unity.Jobs.JobHandle rayJob;
        private bool raysScheduled;

        public TopographyBuild(int width, int height, Vector2 southWest, float stepX, float stepY, Color lowColor, Color highColor,
            float alpha, TopographyOptions options, bool withContours)
        {
            this.width = width;
            this.height = height;
            this.southWest = southWest;
            this.stepX = stepX;
            this.stepY = stepY;
            this.lowColor = lowColor;
            this.highColor = highColor;
            this.alpha = alpha;
            this.options = options;
            this.withContours = withContours;

            TerrainShape shape = ChunkManager.Instance != null ? ChunkManager.Instance.Shape : null;
            heightsTask = System.Threading.Tasks.Task.Run(() => SampleHeights(shape));

            if (options.minRockHeight > 0f)
            {
                ScheduleRocks();
            }
        }

        // Main thread, once per frame: true when the result is ready for ApplyTo
        public bool Poll()
        {
            if (finishTask != null) return finishTask.IsCompleted;
            if (!heightsTask.IsCompleted || (raysScheduled && !rayJob.IsCompleted)) return false;

            if (heightsTask.IsFaulted)
            {
                Debug.LogException(heightsTask.Exception);
                heights = new float[width + 1, height + 1];
            }

            if (raysScheduled)
            {
                rayJob.Complete();
                MergeRocks();
            }

            finishTask = System.Threading.Tasks.Task.Run(Finish);
            return false;
        }

        // Main thread: waits for the whole build (synchronous use)
        public void Wait()
        {
            heightsTask.Wait();
            if (raysScheduled) rayJob.Complete();
            Poll();
            finishTask.Wait();
        }

        public void ApplyTo(Texture2D texture, List<ContourSegment> contours)
        {
            if (finishTask == null || !finishTask.IsCompleted) return;

            if (finishTask.IsFaulted)
            {
                Debug.LogException(finishTask.Exception);
                return;
            }

            texture.SetPixels32(pixels);
            texture.Apply();

            if (contours != null)
            {
                contours.Clear();
                contours.AddRange(segments);
            }
        }

        // Frees the native arrays of the raycasts if they are still held (the tasks finish on their own)
        public void Cancel()
        {
            if (!raysScheduled) return;
            rayJob.Complete();
            DisposeRays();
        }

        // ---- Task: the heights of the ground, smoothed, and their range
        private void SampleHeights(TerrainShape shape)
        {
            var grid = new float[width + 1, height + 1];

            // The generated height is a pure function (TerrainShape): the columns are sampled in parallel
            System.Threading.Tasks.Parallel.For(0, width + 1, x =>
            {
                for (int y = 0; y <= height; y++)
                {
                    grid[x, y] = shape != null ? shape.Sample(southWest.x + x * stepX, southWest.y + y * stepY).height : 0f;
                }
            });

            // Two box blurs (close to a gaussian): the small bumps of the ground no longer draw shading and wavy contours
            int blur = Mathf.RoundToInt(options.smoothing / Mathf.Max(stepX, stepY) * 0.5f);
            if (blur >= 1)
            {
                BoxBlur(grid, blur);
                BoxBlur(grid, blur);
            }

            // The tint range comes from the ground only: the rocks above take the high colour
            float min = float.MaxValue, max = float.MinValue;
            foreach (float value in grid)
            {
                min = Mathf.Min(min, value);
                max = Mathf.Max(max, value);
            }

            groundMin = min;
            groundMax = max;
            heights = grid;
        }

        // ---- Main thread: one ray down per sample under each decor rock at least minRockHeight tall (children of a
        // DecorSpawner; the small rocks have no collider), cast in a job. Only the loaded chunks have rocks
        // One ray per RockStride x RockStride samples (the canyon pans gave ~130 000 rays for a minimap tile)
        private const int RockStride = 2;

        private void ScheduleRocks()
        {
            Vector2 size = new Vector2(width * stepX, height * stepY);
            Vector3 center = new Vector3(southWest.x + size.x * 0.5f, 0f, southWest.y + size.y * 0.5f);
            int count = Physics.OverlapBoxNonAlloc(center, new Vector3(size.x * 0.5f, 5000f, size.y * 0.5f), overlap,
                Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);

            // First the rocks and their sample ranges, then the commands in arrays of the right size (a List of 40 000
            // commands and its growth took ~60 ms on the main thread)
            var rocks = new List<(int x0, int x1, int y0, int y1, float top, float bottom, float length, int layer)>();
            int total = 0;

            for (int c = 0; c < count; c++)
            {
                Collider collider = overlap[c];
                Bounds bounds = collider.bounds;

                if (collider is TerrainCollider || bounds.size.y < options.minRockHeight || collider.GetComponentInParent<DecorSpawner>() == null) continue;

                int x0 = Mathf.Max(0, Mathf.FloorToInt((bounds.min.x - southWest.x) / stepX));
                int x1 = Mathf.Min(width, Mathf.CeilToInt((bounds.max.x - southWest.x) / stepX));
                int y0 = Mathf.Max(0, Mathf.FloorToInt((bounds.min.z - southWest.y) / stepY));
                int y1 = Mathf.Min(height, Mathf.CeilToInt((bounds.max.z - southWest.y) / stepY));
                if (x1 < x0 || y1 < y0) continue;

                rocks.Add((x0, x1, y0, y1, bounds.max.y + 1f, bounds.min.y, bounds.size.y + 2f, collider.gameObject.layer));
                total += ((x1 - x0) / RockStride + 1) * ((y1 - y0) / RockStride + 1);
            }

            if (total == 0) return;

            var array = new RaycastCommand[total];
            commandCells = new int[total];
            commandBottoms = new float[total];
            PhysicsScene scene = Physics.defaultPhysicsScene;
            int i = 0;

            foreach (var rock in rocks)
            {
                // Only the layer of this rock (the decor rocks are on Default, the terrain on its own layer)
                var query = new QueryParameters(1 << rock.layer, false, QueryTriggerInteraction.Ignore, false);

                for (int x = rock.x0; x <= rock.x1; x += RockStride)
                {
                    for (int y = rock.y0; y <= rock.y1; y += RockStride, i++)
                    {
                        var command = new RaycastCommand();
                        command.from = new Vector3(southWest.x + x * stepX, rock.top, southWest.y + y * stepY);
                        command.direction = Vector3.down;
                        command.distance = rock.length;
                        command.queryParameters = query;
                        command.physicsScene = scene;
                        array[i] = command;
                        commandCells[i] = x * (height + 1) + y;
                        commandBottoms[i] = rock.bottom;
                    }
                }
            }

            commands = new Unity.Collections.NativeArray<RaycastCommand>(array, Unity.Collections.Allocator.Persistent);
            hits = new Unity.Collections.NativeArray<RaycastHit>(total, Unity.Collections.Allocator.Persistent);
            rayJob = RaycastCommand.ScheduleBatch(commands, hits, 64, 1);
            raysScheduled = true;
        }

        // ---- Main thread: the tops of the rocks raise the heights
        private void MergeRocks()
        {
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];
                // no hit: distance 0 (the rays start above the rock: a real hit is never at 0; reading hit.collider
                // for 40 000 rays was slow); a hit below the rock (another object of the layer under it) is not its top
                if (hit.distance <= 0f || hit.point.y < commandBottoms[i]) continue;

                int x0 = commandCells[i] / (height + 1), y0 = commandCells[i] % (height + 1);
                for (int x = x0; x < Mathf.Min(x0 + RockStride, width + 1); x++)
                    for (int y = y0; y < Mathf.Min(y0 + RockStride, height + 1); y++)
                        if (hit.point.y > heights[x, y]) heights[x, y] = hit.point.y;
            }

            DisposeRays();
        }

        private void DisposeRays()
        {
            if (commands.IsCreated) commands.Dispose();
            if (hits.IsCreated) hits.Dispose();
            raysScheduled = false;
        }

        // ---- Task: tint by height, shading by slope, and the contour lines
        private void Finish()
        {
            float range = Mathf.Max(Mathf.Max(1f, options.minTintRange), groundMax - groundMin);
            float low = (groundMin + groundMax - range) * 0.5f;
            var result = new Color32[width * height];
            Vector3 light = new Vector3(-1f, 1.5f, 1f).normalized;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float value = heights[x, y];
                    float right = heights[x + 1, y];
                    float up = heights[x, y + 1];

                    // Height as a tint, slope as a shading
                    Color color = Color.Lerp(lowColor, highColor, (value - low) / range);
                    Vector3 normal = new Vector3(value - right, stepX, value - up).normalized;
                    float shade = Mathf.Clamp01(Vector3.Dot(normal, light));
                    color *= 0.75f + shade * 0.5f;

                    color.a = alpha;
                    result[y * width + x] = color;
                }
            }

            pixels = result;

            if (withContours)
            {
                BuildContours(heights, southWest, stepX, stepY, segments);
            }
        }
    }

    // Box blur of radius r samples along x then y, the edges clamped
    private static void BoxBlur(float[,] heights, int r)
    {
        int w = heights.GetLength(0);
        int h = heights.GetLength(1);
        float[] line = new float[Mathf.Max(w, h)];
        float norm = 1f / (2 * r + 1);

        for (int pass = 0; pass < 2; pass++)
        {
            int n = pass == 0 ? w : h;
            int lines = pass == 0 ? h : w;

            for (int l = 0; l < lines; l++)
            {
                for (int i = 0; i < n; i++) line[i] = pass == 0 ? heights[i, l] : heights[l, i];

                float sum = 0f;
                for (int k = -r; k <= r; k++) sum += line[Mathf.Clamp(k, 0, n - 1)];

                for (int i = 0; i < n; i++)
                {
                    float value = sum * norm;
                    if (pass == 0) heights[i, l] = value; else heights[l, i] = value;
                    sum += line[Mathf.Min(i + r + 1, n - 1)] - line[Mathf.Max(i - r, 0)];
                }
            }
        }
    }

    // Colliders in the area of a topography (main thread only)
    private static readonly Collider[] overlap = new Collider[2048];

    // ---------- Contour lines ----------

    // A piece of contour line (world X, Z). Major: every fifth line, brighter
    public struct ContourSegment
    {
        public Vector2 a;
        public Vector2 b;
        public bool major;
    }

    // Marching squares on the height grid: the contour lines as segments, interpolated between the samples (smooth lines
    // drawn as vectors, not pixels of the texture)
    private static void BuildContours(float[,] heights, Vector2 southWest, float stepX, float stepY, List<ContourSegment> contours)
    {
        contours.Clear();

        int width = heights.GetLength(0) - 1;
        int height = heights.GetLength(1) - 1;
        Vector2[] crossings = new Vector2[4];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Corners counterclockwise from the south-west, and the edges between them
                float h0 = heights[x, y];
                float h1 = heights[x + 1, y];
                float h2 = heights[x + 1, y + 1];
                float h3 = heights[x, y + 1];

                float min = Mathf.Min(Mathf.Min(h0, h1), Mathf.Min(h2, h3));
                float max = Mathf.Max(Mathf.Max(h0, h1), Mathf.Max(h2, h3));

                Vector2 p0 = southWest + new Vector2(x * stepX, y * stepY);
                Vector2 p1 = p0 + new Vector2(stepX, 0f);
                Vector2 p2 = p0 + new Vector2(stepX, stepY);
                Vector2 p3 = p0 + new Vector2(0f, stepY);

                for (int level = Mathf.CeilToInt(min / ContourStep); level * ContourStep <= max; level++)
                {
                    float value = level * ContourStep;
                    int count = 0;

                    Cross(h0, h1, p0, p1, value, crossings, ref count);
                    Cross(h1, h2, p1, p2, value, crossings, ref count);
                    Cross(h2, h3, p2, p3, value, crossings, ref count);
                    Cross(h3, h0, p3, p0, value, crossings, ref count);

                    bool major = level % 5 == 0;

                    // Two crossings: one segment. Four (saddle): two segments, edge after edge
                    for (int i = 0; i + 1 < count; i += 2)
                    {
                        contours.Add(new ContourSegment { a = crossings[i], b = crossings[i + 1], major = major });
                    }
                }
            }
        }
    }

    // The level crosses the edge (one end below, the other at or above): point interpolated on it
    private static void Cross(float ha, float hb, Vector2 a, Vector2 b, float level, Vector2[] crossings, ref int count)
    {
        if ((ha < level) == (hb < level) || count >= crossings.Length) return;

        float t = (level - ha) / (hb - ha);
        crossings[count++] = Vector2.Lerp(a, b, t);
    }

    // Segments stroked per path: a UI Toolkit mesh holds at most 65535 vertices, a very zoomed out map has more segments
    private const int SegmentsPerStroke = 2000;

    // Contour lines, toLocal giving the position on the element of a world (X, Z). Stroked in batches (SegmentsPerStroke)
    public static void DrawContours(Painter2D painter, List<ContourSegment> contours, Func<Vector2, Vector2> toLocal)
    {
        if (contours == null || contours.Count == 0) return;

        for (int pass = 0; pass < 2; pass++)
        {
            bool major = pass == 1;

            painter.strokeColor = new Color(ContourColor.r, ContourColor.g, ContourColor.b, major ? 0.6f : 0.3f);
            painter.lineWidth = major ? 1.4f : 1f;
            int inPath = 0;

            foreach (ContourSegment segment in contours)
            {
                if (segment.major != major) continue;

                if (inPath == 0) painter.BeginPath();

                painter.MoveTo(toLocal(segment.a));
                painter.LineTo(toLocal(segment.b));

                if (++inPath >= SegmentsPerStroke)
                {
                    painter.Stroke();
                    inPath = 0;
                }
            }

            if (inPath > 0) painter.Stroke();
        }
    }

    // ---------- Outlines ----------

    // Outlines of every finished structure (buildings, corridors)
    // owners (optional): the structure of each outline, same index
    public static void CollectBuildings(List<Vector2[]> outlines, List<BuiltStructure> owners = null)
    {
        outlines.Clear();
        owners?.Clear();

        foreach (BuiltStructure structure in UnityEngine.Object.FindObjectsByType<BuiltStructure>())
        {
            Vector2[] outline = Footprint(structure);

            if (outline.Length < 3) continue;

            outlines.Add(outline);
            owners?.Add(structure);
        }
    }

    // The point (world X, Z) is inside the convex outline
    public static bool Contains(Vector2[] outline, Vector2 point)
    {
        if (outline == null || outline.Length < 3) return false;

        // Counterclockwise hull: the point is on the left of every edge
        for (int i = 0; i < outline.Length; i++)
        {
            if (Cross(outline[i], outline[(i + 1) % outline.Length], point) < 0f) return false;
        }

        return true;
    }

    // Outlines of every placed object (crates, machines, generators...)
    public static void CollectPlaced(List<Vector2[]> outlines)
    {
        outlines.Clear();

        foreach (PlacedObject placed in UnityEngine.Object.FindObjectsByType<PlacedObject>())
        {
            AddOutline(outlines, placed);
        }
    }

    private static void AddOutline(List<Vector2[]> outlines, Component root)
    {
        Vector2[] outline = Footprint(root);

        if (outline.Length >= 3)
        {
            outlines.Add(outline);
        }
    }

    // Convex outline (world X, Z) of the vertices of the meshes of the object. A mesh that cannot be read gives the
    // corners of its bounds
    public static Vector2[] Footprint(Component root)
    {
        List<Vector2> points = new List<Vector2>();

        foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
        {
            MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
            Mesh mesh = filter.sharedMesh;

            if (mesh == null || renderer == null || !renderer.enabled) continue;

            Matrix4x4 matrix = filter.transform.localToWorldMatrix;

            if (mesh.isReadable)
            {
                foreach (Vector3 vertex in mesh.vertices)
                {
                    Vector3 world = matrix.MultiplyPoint3x4(vertex);
                    points.Add(new Vector2(world.x, world.z));
                }
            }
            else
            {
                Bounds bounds = mesh.bounds;

                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 local = bounds.center + Vector3.Scale(bounds.extents, new Vector3(
                        (corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                    Vector3 world = matrix.MultiplyPoint3x4(local);
                    points.Add(new Vector2(world.x, world.z));
                }
            }
        }

        return ConvexHull(points);
    }

    // Monotone chain: the hull in counterclockwise order
    private static Vector2[] ConvexHull(List<Vector2> points)
    {
        if (points.Count < 3) return points.ToArray();

        points.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));

        Vector2[] hull = new Vector2[points.Count * 2];
        int count = 0;

        for (int i = 0; i < points.Count; i++)
        {
            while (count >= 2 && Cross(hull[count - 2], hull[count - 1], points[i]) <= 0f) count--;
            hull[count++] = points[i];
        }

        for (int i = points.Count - 2, lower = count + 1; i >= 0; i--)
        {
            while (count >= lower && Cross(hull[count - 2], hull[count - 1], points[i]) <= 0f) count--;
            hull[count++] = points[i];
        }

        // The last point is the first one
        Array.Resize(ref hull, Mathf.Max(0, count - 1));
        return hull;
    }

    private static float Cross(Vector2 o, Vector2 a, Vector2 b)
    {
        return (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
    }

    // Filled outline, toLocal giving the position on the element of a world (X, Z)
    public static void DrawOutline(Painter2D painter, Vector2[] outline, Func<Vector2, Vector2> toLocal, Color color, float lineWidth = 1.5f)
    {
        if (outline == null || outline.Length < 3) return;

        painter.fillColor = new Color(color.r, color.g, color.b, 0.12f);
        painter.strokeColor = new Color(color.r, color.g, color.b, 0.8f);
        painter.lineWidth = lineWidth;
        painter.BeginPath();
        painter.MoveTo(toLocal(outline[0]));

        for (int i = 1; i < outline.Length; i++)
        {
            painter.LineTo(toLocal(outline[i]));
        }

        painter.ClosePath();
        painter.Fill();
        painter.Stroke();
    }
}
