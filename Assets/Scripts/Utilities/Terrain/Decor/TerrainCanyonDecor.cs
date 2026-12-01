using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CanyonDecorSettings
{
    [Tooltip("Spacing of the samples of the canyons, metres")]
    [SerializeField] private float _sampleStep = 8f;
    [Tooltip("Small pieces against the big rocks: the boxes of the big rocks are shrunk by this factor (the rocks do not fill their box)")]
    [SerializeField] private float _boxShrink = 0.85f;

    [Header("Pans (Rock_Eroded_04-06), rule of Exemple_01")]
    [Tooltip("Pans per cell side (cells of 256 m): one pan per square, on the walls; they may cross each other")]
    [SerializeField] private int _panPerCell = 3;
    [Tooltip("Height of a pan, in wall heights")]
    [SerializeField] private float _panHeight = 1.25f;
    [Tooltip("Walls lower than this get no pan, metres")]
    [SerializeField] private float _panMinWall = 12f;
    [Tooltip("Width scale of a pan, as a part of its height scale: min, max")]
    [SerializeField] private Vector2 _panWidth = new Vector2(0.9f, 1f);
    [Tooltip("Depth scale of a pan, as a part of its height scale: min, max (scales of the pans of Exemple_01)")]
    [SerializeField] private Vector2 _panDepth = new Vector2(0.5f, 0.95f);
    [Tooltip("Turn of a pan around its facing of the wall normal, degrees")]
    [SerializeField] private float _panYaw = 20f;
    [Tooltip("Lean of a pan towards the wall, degrees: min, max")]
    [SerializeField] private Vector2 _panLean = new Vector2(3f, 16f);
    [Tooltip("Highest point of a pan above the top of the wall, metres: min, max")]
    [SerializeField] private Vector2 _panTop = new Vector2(-1f, 1.5f);
    [Tooltip("Distance of the face of a pan, at its middle, in front of the terrain of the wall, metres: min, max (18 m on average in Exemple_01)")]
    [SerializeField] private Vector2 _panStandOut = new Vector2(12f, 24f);
    [Tooltip("The front of a pan stays within this distance of the wall, metres, and this part of the free space ahead")]
    [SerializeField] private float _panFront = 40f;
    [SerializeField] private float _panFrontShare = 0.3f;

    [Header("Holes")]
    [Tooltip("A wall point is hidden when the rock is within this distance in front of it, metres")]
    [SerializeField] private float _coverDistance = 70f;
    [Tooltip("Uncovered wall points around (within 20 m) for a hole to be filled")]
    [SerializeField] private int _holeMinPoints = 5;
    [Tooltip("Filling pieces per cell side: at most one per square")]
    [SerializeField] private int _fillPerCell = 6;

    [Header("Scree cones")]
    [SerializeField] private float _coneSpacing = 60f;
    [SerializeField] private Vector2Int _coneRocks = new Vector2Int(8, 18);
    [SerializeField] private Vector2 _coneLength = new Vector2(12f, 26f);
    [Tooltip("Half angle of the fan of a cone, degrees")]
    [SerializeField] private float _coneSpread = 35f;

    [Header("Rockfall (corridors and cliff tops)")]
    [Tooltip("Chance of a group of fallen rocks per floor sample 8 to 45 m from the foot of the walls (every second sample)")]
    [SerializeField] private float _footChance = 0.2f;
    [Tooltip("Chance of a lone boulder of 1 to 2 m per sample of the floor and the bench")]
    [SerializeField] private float _boulderChance = 0.03f;
    [Tooltip("Chance of a group of loose blocks per sample of the top of the cliffs, 25 m behind the crest (every second sample)")]
    [SerializeField] private float _rimChance = 0.08f;

    [Header("Formations (hoodoos, spires, buttes)")]
    [Tooltip("Chance of a formation per floor sample (every fifth sample)")]
    [SerializeField] private float _formationChance = 0.35f;
    [SerializeField] private float _formationSpacing = 110f;

    public float SampleStep => Mathf.Max(2f, _sampleStep);
    public float BoxShrink => _boxShrink;
    public int PanPerCell => Mathf.Max(1, _panPerCell);
    public float PanHeight => _panHeight;
    public float PanMinWall => _panMinWall;
    public Vector2 PanWidth => _panWidth;
    public Vector2 PanDepth => _panDepth;
    public float PanYaw => _panYaw;
    public Vector2 PanLean => _panLean;
    public Vector2 PanTop => _panTop;
    public Vector2 PanStandOut => _panStandOut;
    public float PanFront => _panFront;
    public float PanFrontShare => _panFrontShare;
    public int FillPerCell => Mathf.Max(1, _fillPerCell);
    public float CoverDistance => _coverDistance;
    public int HoleMinPoints => _holeMinPoints;
    public float ConeSpacing => _coneSpacing;
    public Vector2Int ConeRocks => _coneRocks;
    public Vector2 ConeLength => _coneLength;
    public float ConeSpread => _coneSpread;
    public float FootChance => _footChance;
    public float RimChance => _rimChance;
    public float BoulderChance => _boulderChance;
    public float FormationChance => _formationChance;
    public float FormationSpacing => _formationSpacing;
}

/// <summary>
/// Dressing of the canyons, after the method validated on the scene Exemple_01 (note "07 - Habillage des falaises"):
/// full height pans on the walls, the large holes filled, scree cones at the exits of the gaps, a few blocks at the
/// foot, formations (hoodoos, spires, buttes) on the floor. Pure and thread-safe, everything from the seed and the
/// position.
/// The world is cut in cells of 256 m whose results are memoized; every stage only reads the neighbour cells, so the
/// result never depends on the order the chunks are generated. The pans and the filling pieces are one per square of
/// a cell and may cross each other (choice of the user, 2026-11-30); the small pieces (cones, blocks, formations) stay
/// inside their cell, out of the big rocks.
/// </summary>
public sealed class TerrainCanyonDecor
{
    private const float Cell = 256f;
    private const float HoleRadius = 20f;
    private const float LevelTolerance = 3f;    // a point within this height of the bench is on it, metres (the ground has bumps)

    private const int StageWalls = 0, StagePans = 1, StageUncovered = 2, StageFills = 3, StageSmall = 4;

    private readonly TerrainShape _shape;
    private readonly CanyonDecorSettings _s;
    private readonly RockShape[][] _models;
    private readonly uint _seed;
    private readonly ConcurrentDictionary<(int, int, int), Lazy<object>> _memo = new ConcurrentDictionary<(int, int, int), Lazy<object>>();

    public TerrainShape Shape => _shape;

    public TerrainCanyonDecor(TerrainShape shape, CanyonDecorSettings settings, RockShape[][] models)
    {
        _shape = shape;
        _s = settings;
        _models = models;
        _seed = shape.Seed + 9001u;
    }

    /// <summary>The canyon rocks whose position is in the rectangle (a chunk).</summary>
    public List<DecorRock> ItemsIn(Vector2 origin, float size)
    {
        if (_memo.Count > 20000) _memo.Clear();     // deterministic: recomputed when needed again
        var result = new List<DecorRock>();
        // the pans of a cell can stand up to ~120 m out of it
        int x0 = Mathf.FloorToInt((origin.x - 128f) / Cell), x1 = Mathf.FloorToInt((origin.x + size + 128f) / Cell);
        int z0 = Mathf.FloorToInt((origin.y - 128f) / Cell), z1 = Mathf.FloorToInt((origin.y + size + 128f) / Cell);
        for (int cz = z0; cz <= z1; cz++)
            for (int cx = x0; cx <= x1; cx++)
                foreach (DecorRock rock in Items(cx, cz))
                    if (rock.position.x >= origin.x && rock.position.x < origin.x + size &&
                        rock.position.z >= origin.y && rock.position.z < origin.y + size)
                        result.Add(rock);
        return result;
    }

    // ---------- Types ----------

    private struct Wall
    {
        public Vector3 point;       // on the terrain
        public Vector3 normal;      // horizontal, towards the canyon (downhill)
        public float floor, top, offset, talus;   // floor and top of the level of the point (lower wall or upper step)
        public int gx, gz;          // global sample indices
        public bool onWall;         // on the lower wall or the upper step
        public bool onBench;        // on the bench between the two levels
        public float Height => top - floor;
    }

    private struct Box
    {
        public Vector3 c, ax, ay, az, e;
    }

    private sealed class Cand
    {
        public Box box;
        public DecorRock rock;
    }

    // ---------- Memo ----------

    private T Get<T>(int stage, int cx, int cz, Func<T> make)
    {
        return (T)_memo.GetOrAdd((stage, cx, cz), _ => new Lazy<object>(() => make())).Value;
    }

    // ---------- Stage: samples ----------

    private List<Wall> Walls(int cx, int cz) => Get(StageWalls, cx, cz, () => MakeWalls(cx, cz));

    private List<Wall> MakeWalls(int cx, int cz)
    {
        var walls = new List<Wall>();
        float x0 = cx * Cell, z0 = cz * Cell;

        // most cells have no canyon: a coarse look first
        bool any = false;
        for (float z = z0; z <= z0 + Cell && !any; z += 32f)
            for (float x = x0; x <= x0 + Cell && !any; x += 32f)
                any = _shape.SampleRelief(x, z).canyon > 0.3f;
        if (!any) return walls;

        float step = _s.SampleStep;
        int n = Mathf.RoundToInt(Cell / step);
        int gx0 = Mathf.RoundToInt(x0 / step), gz0 = Mathf.RoundToInt(z0 / step);
        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++)
            {
                int gx = gx0 + i, gz = gz0 + j;
                float x = gx * step, z = gz * step;
                TerrainPoint p = _shape.SampleRelief(x, z);
                if (p.canyon <= 0.05f) continue;
                Vector3 normal = Downhill(x, z);
                // Two levels: up to the bench (lower wall), then from the bench to the top (upper step)
                bool pastTalus = p.canyonOffset >= p.canyonTalus;
                bool upper = pastTalus && p.height > p.canyonBench - LevelTolerance;
                float floor = upper ? p.canyonBench : p.canyonFloor;
                float top = upper ? p.canyonTop : p.canyonBench;
                bool onBench = upper && p.height < p.canyonBench + LevelTolerance && SlopeAt(x, z) < 25f;
                walls.Add(new Wall
                {
                    point = new Vector3(x, p.height, z),
                    normal = normal,
                    floor = floor,
                    top = top,
                    offset = p.canyonOffset,
                    talus = p.canyonTalus,
                    gx = gx,
                    gz = gz,
                    // pans only inside a canyon: where a canyon opens on the plains the outer cliffs of the plateau
                    // keep a weak canyon mask, and they are not dressed yet (biome by biome later)
                    onWall = p.canyon > 0.5f && pastTalus && !onBench && p.height < top - 2f && p.height > floor + (upper ? LevelTolerance : 0f),
                    onBench = onBench,
                });
            }
        }
        return walls;
    }

    // ---------- Stage: pans ----------

    private delegate Cand Builder(in Wall w, ref uint rng);

    // Pans after the rule of Exemple_01: pivot on the wall at mid-height, nearly upright, deep, top at the crest.
    // One per square of a third of a cell along the walls; they may cross each other (choice of the user, 2026-11-30)
    private List<Cand> Pans(int cx, int cz) => Get(StagePans, cx, cz, () =>
    {
        var squares = new Dictionary<(int, int), List<Wall>>();
        foreach (Wall w in Walls(cx, cz))
        {
            if (!w.onWall || w.Height < _s.PanMinWall) continue;
            if (Mathf.Abs(w.point.y - (w.floor + w.Height * 0.5f)) > 0.08f * w.Height) continue;   // mid-height of the wall
            AddToSquare(squares, cx, cz, _s.PanPerCell, w);
        }
        return PickPerSquare(squares, 1u, (in Wall w, ref uint rng) =>
            BuildPan(w, 3 + Mathf.Min(2, (int)(Next(ref rng) * 3f)), _s.PanHeight * Mathf.Lerp(0.95f, 1.05f, Next(ref rng)),
                0f, FreeSpace(w), ref rng));
    });

    private static void AddToSquare(Dictionary<(int, int), List<Wall>> squares, int cx, int cz, int perCell, in Wall w)
    {
        float size = Cell / perCell;
        var key = (Mathf.Clamp(Mathf.FloorToInt((w.point.x - cx * Cell) / size), 0, perCell - 1),
                   Mathf.Clamp(Mathf.FloorToInt((w.point.z - cz * Cell) / size), 0, perCell - 1));
        if (!squares.TryGetValue(key, out List<Wall> list)) squares[key] = list = new List<Wall>();
        list.Add(w);
    }

    // In each square, the candidate of highest priority that can be built (a few tries)
    private List<Cand> PickPerSquare(Dictionary<(int, int), List<Wall>> squares, uint salt, Builder build)
    {
        var result = new List<Cand>();
        var keys = new List<(int, int)>(squares.Keys);
        keys.Sort();
        foreach (var key in keys)
        {
            List<Wall> list = squares[key];
            list.Sort((a, b) => TerrainNoise.Hash01(b.gx, b.gz, _seed + salt).CompareTo(TerrainNoise.Hash01(a.gx, a.gz, _seed + salt)));
            for (int i = 0; i < Mathf.Min(4, list.Count); i++)
            {
                uint rng = Rng(list[i].gx, list[i].gz, salt + 20u);
                Cand c = build(list[i], ref rng);
                if (c == null) continue;
                result.Add(c);
                break;
            }
        }
        return result;
    }

    // A pan on the wall at w (moved by shift metres along the wall), rule of Exemple_01 (note 07): pivot on the wall
    // (0 to 3 m back), leaning 3 to 16 degrees towards it, depth 0.5 to 0.95 of its height scale, its highest point
    // at the crest (-1 to +1.5 m), so its base is buried about a quarter of the wall under the floor. Null if its base
    // is not buried
    private Cand BuildPan(in Wall w, int variant, float heightFactor, float shift, float freeSpace, ref uint rng)
    {
        RockShape m = _models[(int)RockGroup.Eroded][variant];
        float modelHeight = m.extents.y * 2f;
        if (modelHeight <= 0f) return null;
        float sy = heightFactor * w.Height / modelHeight;
        float sx = sy * Mathf.Lerp(_s.PanWidth.x, _s.PanWidth.y, Next(ref rng));
        float sz = sy * Mathf.Lerp(_s.PanDepth.x, _s.PanDepth.y, Next(ref rng));

        Vector3 dir = Quaternion.Euler(0f, (Next(ref rng) * 2f - 1f) * _s.PanYaw, 0f) * w.normal;
        float lean = Mathf.Lerp(_s.PanLean.x, _s.PanLean.y, Next(ref rng));
        Quaternion rotation = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(-lean, 0f, 0f);
        float setback = 3f * Next(ref rng);

        // a pan must not bar a narrow canyon: its front stays within min(40 m, 30 % of the free space) of the wall
        float frontLimit = Mathf.Min(_s.PanFront, _s.PanFrontShare * freeSpace);
        sz = Mathf.Min(sz, (frontLimit + setback) / m.extents.z);
        if (sz < 0.25f * sy) return null;

        float ey = m.extents.y * sy, ez = m.extents.z * sz, rad = lean * Mathf.Deg2Rad;
        Vector3 center = w.point + Vector3.Cross(Vector3.up, w.normal) * shift - dir * setback;
        // its highest point (top front corner, raised by the lean) at the crest
        float top = w.top + Mathf.Lerp(_s.PanTop.x, _s.PanTop.y, Next(ref rng));
        center.y = top - (ey * Mathf.Cos(rad) + ez * Mathf.Sin(rad));

        // In Exemple_01 the rock stands on average 18 m in front of the wall of the heightmap: the pan is moved along
        // the wall normal so that its face, low on the wall (a quarter of its height), is 12 to 24 m in front of the
        // terrain behind it; higher up the wall goes back, the pan stands out more
        Vector3 flat = new Vector3(dir.x, 0f, dir.z).normalized;
        Vector3 Y = rotation * Vector3.up, Z = rotation * Vector3.forward;
        Vector3 face = center + Z * ez;
        face += Y * ((w.floor + 0.25f * w.Height - face.y) / Mathf.Max(0.5f, Y.y));
        float gap = 80f;
        for (float d = 0f; d <= 80f; d += 2f)
        {
            Vector3 q = face - flat * d;
            if (_shape.Sample(q.x, q.z).height >= face.y) { gap = d; break; }
        }
        float target = Mathf.Lerp(_s.PanStandOut.x, _s.PanStandOut.y, Next(ref rng));
        center -= flat * (gap - target);
        return MakeCand(RockGroup.Eroded, variant, center, rotation, new Vector3(sx, sy, sz), 0.9f);
    }

    // A block of Rock_Eroded centred on the wall point (moved along the wall), size in wall heights
    private Cand BuildBlock(in Wall w, int variant, float heightFactor, float shift, ref uint rng)
    {
        RockShape m = _models[(int)RockGroup.Eroded][variant];
        float modelHeight = m.extents.y * 2f;
        if (modelHeight <= 0f) return null;
        float s = heightFactor * w.Height / modelHeight;
        Vector3 dir = Quaternion.Euler(0f, (Next(ref rng) * 2f - 1f) * _s.PanYaw, 0f) * w.normal;
        Quaternion rotation = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(-Mathf.Lerp(_s.PanLean.x, _s.PanLean.y, Next(ref rng)), 0f, 0f);
        Vector3 center = w.point + Vector3.Cross(Vector3.up, w.normal) * shift;
        return MakeCand(RockGroup.Eroded, variant, center, rotation, Vector3.one * s, 0.6f);
    }

    // A candidate whose box centre is at center; null if less than buriedShare of its bottom is under the terrain
    private Cand MakeCand(RockGroup group, int variant, Vector3 center, Quaternion rotation, Vector3 scale, float buriedShare)
    {
        RockShape m = _models[(int)group][variant];
        Vector3 position = center - rotation * Vector3.Scale(m.center, scale);
        Box box = MakeBox(m, position, rotation, scale, 1f);
        if (BuriedShare(box) < buriedShare) return null;
        return new Cand
        {
            box = box,
            rock = new DecorRock { group = group, variant = variant, position = position, rotation = rotation, scale = scale },
        };
    }

    // Part of the bottom face of the box (3 x 3 points) under the terrain
    private float BuriedShare(in Box b)
    {
        int under = 0;
        for (int i = -1; i <= 1; i++)
            for (int k = -1; k <= 1; k++)
            {
                Vector3 p = b.c + b.ax * (i * b.e.x) - b.ay * b.e.y + b.az * (k * b.e.z);
                if (_shape.Sample(p.x, p.z).height > p.y) under++;
            }
        return under / 9f;
    }

    // Distance in front of the wall before the terrain rises again (width of the canyon), metres
    private float FreeSpace(in Wall w)
    {
        bool down = false;
        for (float t = 8f; t <= 400f; t += 8f)
        {
            Vector3 p = w.point + w.normal * t;
            float h = _shape.Sample(p.x, p.z).height;
            if (h <= w.floor + 0.1f * w.Height) down = true;
            else if (down && h > w.floor + 0.5f * w.Height) return t;
        }
        return 400f;
    }

    private List<Box> PanBoxes(int cx, int cz)
    {
        var boxes = new List<Box>();
        for (int dz = -1; dz <= 1; dz++)
            for (int dx = -1; dx <= 1; dx++)
                foreach (Cand c in Pans(cx + dx, cz + dz)) boxes.Add(c.box);
        return boxes;
    }

    // ---------- Holes ----------

    // Wall points of the cell not hidden by a pan
    private List<Wall> Uncovered(int cx, int cz) => Get(StageUncovered, cx, cz, () =>
    {
        var result = new List<Wall>();
        List<Wall> walls = Walls(cx, cz);
        if (walls.Count == 0) return result;
        List<Box> pans = PanBoxes(cx, cz);
        foreach (Wall w in walls)
            if (w.onWall && !Covered(w, pans)) result.Add(w);
        return result;
    });

    // A wall point is hidden when it is well behind the front of a rock (behind the plane a third of the depth back
    // from its front: the eroded rocks do not fill their box), within its width and height
    private bool Covered(in Wall w, List<Box> boxes)
    {
        foreach (Box b in boxes)
        {
            Vector3 d = w.point - b.c;
            if (Mathf.Abs(Vector3.Dot(d, b.ax)) > b.e.x * 0.85f || Mathf.Abs(Vector3.Dot(d, b.ay)) > b.e.y * 0.85f) continue;
            float z = Vector3.Dot(d, b.az);
            if (z <= b.e.z * 0.33f && z >= b.e.z - _s.CoverDistance) return true;
        }
        return false;
    }

    private int UncoveredAround(int cx, int cz, Vector3 point)
    {
        int count = 0;
        for (int dz = -1; dz <= 1; dz++)
            for (int dx = -1; dx <= 1; dx++)
                foreach (Wall w in Uncovered(cx + dx, cz + dz))
                {
                    float ddx = w.point.x - point.x, ddz = w.point.z - point.z;
                    if (ddx * ddx + ddz * ddz <= HoleRadius * HoleRadius) count++;
                }
        return count;
    }

    // The large holes left: one piece per square of a sixth of a cell, the largest that can be built (pans, then blocks)
    private List<Cand> Fills(int cx, int cz) => Get(StageFills, cx, cz, () =>
    {
        var squares = new Dictionary<(int, int), List<Wall>>();
        foreach (Wall w in Uncovered(cx, cz))
            if (w.Height >= _s.PanMinWall && UncoveredAround(cx, cz, w.point) >= _s.HoleMinPoints)
                AddToSquare(squares, cx, cz, _s.FillPerCell, w);
        float[] panSizes = { 1.25f, 1f, 0.8f };
        float[] blockSizes = { 0.7f, 0.5f, 0.35f };
        return PickPerSquare(squares, 4u, (in Wall w, ref uint rng) =>
        {
            float free = FreeSpace(w);
            foreach (float size in panSizes)
            {
                Cand c = BuildPan(w, 3 + (int)(Next(ref rng) * 2.99f), size, 0f, free, ref rng);
                if (c != null) return c;
            }
            foreach (float size in blockSizes)
            {
                Cand c = BuildBlock(w, (int)(Next(ref rng) * 5.99f), size, 0f, ref rng);
                if (c != null) return c;
            }
            return null;
        });
    });

    private List<Box> BigBoxes(int cx, int cz)
    {
        List<Box> boxes = PanBoxes(cx, cz);
        for (int dz = -1; dz <= 1; dz++)
            for (int dx = -1; dx <= 1; dx++)
                foreach (Cand c in Fills(cx + dx, cz + dz)) boxes.Add(c.box);
        return boxes;
    }

    // ---------- Items of a cell ----------

    private List<DecorRock> Items(int cx, int cz) => Get(StageSmall, cx, cz, () =>
    {
        var items = new List<DecorRock>();
        if (Walls(cx, cz).Count == 0) return items;
        foreach (Cand c in Pans(cx, cz)) items.Add(c.rock);
        foreach (Cand c in Fills(cx, cz)) items.Add(c.rock);

        // The small pieces stay inside the cell (they never meet those of another cell) and out of the big rocks
        // (they would be hidden inside)
        List<Box> big = BigBoxes(cx, cz);
        var placed = new List<(Vector3 c, float r)>();
        var bounds = new Rect(cx * Cell, cz * Cell, Cell, Cell);
        AddCones(cx, cz, big, placed, bounds, items);
        AddRockfall(cx, cz, big, placed, bounds, items);
        AddBoulders(cx, cz, big, placed, bounds, items);
        AddRimBlocks(cx, cz, big, placed, bounds, items);
        AddFormations(cx, cz, big, placed, bounds, items);
        return items;
    });

    private void AddCones(int cx, int cz, List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items)
    {
        // gaps between the pans, low on the wall: a cone of scree at their exit
        var sources = new List<(Wall w, float priority)>();
        foreach (Wall w in Walls(cx, cz))
        {
            if (!w.onWall || w.point.y > w.floor + 0.5f * w.Height || Covered(w, big)) continue;
            sources.Add((w, TerrainNoise.Hash01(w.gx, w.gz, _seed + 5)));
        }
        sources.Sort((a, b) => b.priority.CompareTo(a.priority));
        var apexes = new List<Vector3>();
        foreach (var (w, _) in sources)
        {
            if (CountUncovered(cx, cz, w.point, big) < 2) continue;
            // the apex: down the slope until it flattens
            Vector3 apex = w.point;
            for (float t = 2f; t <= 80f; t += 2f)
            {
                apex = w.point + w.normal * t;
                if (SlopeAt(apex.x, apex.z) < 30f) break;
            }
            bool far = true;
            foreach (Vector3 a in apexes)
                if ((a - apex).sqrMagnitude < _s.ConeSpacing * _s.ConeSpacing) { far = false; break; }
            if (!far) continue;
            apexes.Add(apex);

            uint rng = Rng(w.gx, w.gz, 6);
            int count = Mathf.RoundToInt(Mathf.Lerp(_s.ConeRocks.x, _s.ConeRocks.y, Next(ref rng)));
            float length = Mathf.Lerp(_s.ConeLength.x, _s.ConeLength.y, Next(ref rng));
            float baseYaw = Mathf.Atan2(w.normal.x, w.normal.z) * Mathf.Rad2Deg;
            for (int k = 0; k < count; k++)
            {
                float t = Mathf.Pow(Next(ref rng), 0.7f);            // denser at the apex
                float angle = baseYaw + (Next(ref rng) * 2f - 1f) * _s.ConeSpread;
                Vector3 d = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                Vector3 at = apex + d * (t * length);
                RockGroup g = t < 0.35f ? RockGroup.Medium : (t < 0.8f || Next(ref rng) < 0.6f ? RockGroup.Large : RockGroup.Giant);
                TryRock(g, at.x, at.z, Mathf.Lerp(0.8f, 1.3f, Next(ref rng)), baseYaw + (Next(ref rng) * 2f - 1f) * 15f,
                    0.5f, Mathf.Lerp(0.2f, 0.4f, Next(ref rng)), ref rng, big, placed, bounds, items);
            }
        }
    }

    private int CountUncovered(int cx, int cz, Vector3 point, List<Box> big)
    {
        int count = 0;
        foreach (Wall w in Walls(cx, cz))
        {
            if (!w.onWall) continue;
            float dx = w.point.x - point.x, dz = w.point.z - point.z;
            if (dx * dx + dz * dz > HoleRadius * HoleRadius) continue;
            if (!Covered(w, big)) count++;
        }
        return count;
    }

    // Fallen rocks in the corridors: groups of all sizes in front of the walls, larger near them
    private void AddRockfall(int cx, int cz, List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items)
    {
        foreach (Wall w in Walls(cx, cz))
        {
            bool corridor = w.offset <= -8f && w.offset >= -45f;
            if (((w.gx + w.gz) & 1) != 0 || !(corridor || w.onBench)) continue;
            if (TerrainNoise.Hash01(w.gx, w.gz, _seed + 7) >= _s.FootChance) continue;
            uint rng = Rng(w.gx, w.gz, 8);
            // 0 near the wall, 1 far (the bench is narrow: near the upper step everywhere)
            float far = corridor ? Mathf.InverseLerp(-8f, -45f, w.offset) : 0.3f * Next(ref rng);
            RockGroup main = PickGroup(Next(ref rng), Mathf.Lerp(0.05f, 0.35f, far), Mathf.Lerp(0.25f, 0.45f, far),
                Mathf.Lerp(0.45f, 0.2f, far), Mathf.Lerp(0.25f, 0f, far));
            AddGroup(main, w.point, 2 + (int)(Next(ref rng) * 6f), ref rng, big, placed, bounds, items, 0.5f);
        }
    }

    // A few lone boulders of 1 to 2 m anywhere on the floor and the bench
    private void AddBoulders(int cx, int cz, List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items)
    {
        foreach (Wall w in Walls(cx, cz))
        {
            if (!(w.offset <= -8f || w.onBench)) continue;
            if (TerrainNoise.Hash01(w.gx, w.gz, _seed + 14) >= _s.BoulderChance) continue;
            uint rng = Rng(w.gx, w.gz, 15);
            bool medium = Next(ref rng) < 0.6f;
            float x = w.point.x + (Next(ref rng) - 0.5f) * _s.SampleStep, z = w.point.z + (Next(ref rng) - 0.5f) * _s.SampleStep;
            TryRock(medium ? RockGroup.Medium : RockGroup.Small, x, z,
                medium ? Mathf.Lerp(0.6f, 1.1f, Next(ref rng)) : Mathf.Lerp(2.2f, 3.2f, Next(ref rng)), Next(ref rng) * 360f,
                0.5f, Mathf.Lerp(0.15f, 0.3f, Next(ref rng)), ref rng, big, placed, bounds, items);
        }
    }

    // Loose blocks on the top of the cliffs, up to 25 m behind the crest
    private void AddRimBlocks(int cx, int cz, List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items)
    {
        foreach (Wall w in Walls(cx, cz))
        {
            if (((w.gx + w.gz) & 1) != 0 || w.point.y < w.top - 3f || w.offset < w.talus) continue;
            if (TerrainNoise.Hash01(w.gx, w.gz, _seed + 12) >= _s.RimChance) continue;
            uint rng = Rng(w.gx, w.gz, 13);
            RockGroup main = PickGroup(Next(ref rng), 0.1f, 0.4f, 0.4f, 0.1f);
            AddGroup(main, w.point, (int)(Next(ref rng) * 4f), ref rng, big, placed, bounds, items, 0.02f);
        }
    }

    private static RockGroup PickGroup(float r, float small, float medium, float large, float giant)
    {
        r *= small + medium + large + giant;
        if ((r -= small) < 0f) return RockGroup.Small;
        if ((r -= medium) < 0f) return RockGroup.Medium;
        if ((r -= large) < 0f) return RockGroup.Large;
        return RockGroup.Giant;
    }

    // A main rock and smaller ones around it (one or two sizes below)
    private void AddGroup(RockGroup main, Vector3 at, int satellites, ref uint rng, List<Box> big, List<(Vector3 c, float r)> placed,
        Rect bounds, List<DecorRock> items, float minCanyon)
    {
        int before = items.Count;
        TryRock(main, at.x, at.z, Mathf.Lerp(0.8f, 1.4f, Next(ref rng)), Next(ref rng) * 360f, 0.5f,
            Mathf.Lerp(0.2f, 0.4f, Next(ref rng)), ref rng, big, placed, bounds, items, -1, minCanyon);
        if (items.Count == before) return;
        float radius = placed[placed.Count - 1].r;
        for (int k = 0; k < satellites; k++)
        {
            var size = (RockGroup)Mathf.Max(0, (int)main - 1 - (Next(ref rng) < 0.4f ? 1 : 0));
            float angle = Next(ref rng) * Mathf.PI * 2f, dist = radius * (1.3f + 1.7f * Next(ref rng)) + 0.5f;
            TryRock(size, at.x + Mathf.Cos(angle) * dist, at.z + Mathf.Sin(angle) * dist, Mathf.Lerp(0.7f, 1.3f, Next(ref rng)),
                Next(ref rng) * 360f, 0.5f, Mathf.Lerp(0.15f, 0.35f, Next(ref rng)), ref rng, big, placed, bounds, items, -1, minCanyon);
        }
    }

    private void AddFormations(int cx, int cz, List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items)
    {
        var sources = new List<(Wall w, float priority)>();
        foreach (Wall w in Walls(cx, cz))
        {
            if ((w.gx % 5) != 0 || (w.gz % 5) != 0 || w.offset > -10f) continue;
            if (TerrainNoise.Hash01(w.gx, w.gz, _seed + 9) >= _s.FormationChance) continue;
            sources.Add((w, TerrainNoise.Hash01(w.gx, w.gz, _seed + 10)));
        }
        sources.Sort((a, b) => b.priority.CompareTo(a.priority));
        var centres = new List<Vector3>();
        foreach (var (w, _) in sources)
        {
            if (SlopeAt(w.point.x, w.point.z) > 25f) continue;
            bool far = true;
            foreach (Vector3 c in centres)
                if ((c - w.point).sqrMagnitude < _s.FormationSpacing * _s.FormationSpacing) { far = false; break; }
            if (!far) continue;

            uint rng = Rng(w.gx, w.gz, 11);
            float fromFoot = -w.offset;
            int before = items.Count;
            float pick = Next(ref rng);
            if (fromFoot > 38f && pick < 0.3f)
            {
                // butte, far from the walls
                TryRock(RockGroup.Butte, w.point.x, w.point.z, Mathf.Lerp(0.8f, 1.1f, Next(ref rng)), Next(ref rng) * 360f,
                    0f, Mathf.Lerp(0.06f, 0.1f, Next(ref rng)), ref rng, big, placed, bounds, items);
            }
            else if (fromFoot >= 15f && fromFoot <= 40f && pick < 0.55f)
            {
                // a lone spire or column
                bool spire = Next(ref rng) < 0.5f;
                TryRock(spire ? RockGroup.Spire : RockGroup.Column, w.point.x, w.point.z,
                    spire ? Mathf.Lerp(2f, 4f, Next(ref rng)) : Mathf.Lerp(1f, 1.8f, Next(ref rng)), Next(ref rng) * 360f,
                    0f, Mathf.Lerp(0.06f, 0.1f, Next(ref rng)), ref rng, big, placed, bounds, items, spire ? -1 : 2);
            }
            else if (fromFoot >= 10f && fromFoot <= 35f)
            {
                // a field of hoodoos, sometimes with a balanced rock
                int count = 5 + (int)(Next(ref rng) * 8f);
                for (int k = 0; k < count; k++)
                {
                    float x = w.point.x + (Next(ref rng) * 2f - 1f) * 18f, z = w.point.z + (Next(ref rng) * 2f - 1f) * 18f;
                    TryRock(RockGroup.Hoodoo, x, z, Mathf.Lerp(2f, 3.5f, Next(ref rng)), Next(ref rng) * 360f,
                        0f, Mathf.Lerp(0.06f, 0.1f, Next(ref rng)), ref rng, big, placed, bounds, items);
                }
                if (Next(ref rng) < 0.5f)
                {
                    float x = w.point.x + (Next(ref rng) * 2f - 1f) * 18f, z = w.point.z + (Next(ref rng) * 2f - 1f) * 18f;
                    TryRock(RockGroup.Balanced, x, z, Mathf.Lerp(2f, 3.5f, Next(ref rng)), Next(ref rng) * 360f,
                        0f, 0.06f, ref rng, big, placed, bounds, items);
                }
            }
            if (items.Count > before) centres.Add(w.point);
        }
    }

    // Places one rock on the canyon floor or talus if it stays in the cell, in a canyon, and touches nothing.
    // align: part of the terrain normal followed (0 = upright); buried: part of its height under the ground
    private void TryRock(RockGroup group, float x, float z, float scale, float yaw, float align, float buried, ref uint rng,
        List<Box> big, List<(Vector3 c, float r)> placed, Rect bounds, List<DecorRock> items, int forcedVariant = -1, float minCanyon = 0.5f)
    {
        RockShape[] variants = _models[(int)group];
        if (variants == null || variants.Length == 0) return;
        int variant = forcedVariant >= 0 ? Mathf.Min(forcedVariant, variants.Length - 1)
            : Mathf.Min(variants.Length - 1, (int)(Next(ref rng) * variants.Length));
        RockShape m = variants[variant];
        float radius = new Vector2(m.extents.x, m.extents.z).magnitude * scale;
        if (x - radius < bounds.xMin || x + radius > bounds.xMax || z - radius < bounds.yMin || z + radius > bounds.yMax) return;
        TerrainPoint p = _shape.SampleRelief(x, z);
        if (p.canyon <= minCanyon) return;

        Vector3 normal = TerrainNormal(x, z);
        Quaternion rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, normal), align)
                              * Quaternion.Euler(0f, yaw, 0f);
        float height = m.extents.y * 2f * scale;
        float bottom = (m.center.y - m.extents.y) * scale;
        var position = new Vector3(x, p.height - buried * height - bottom, z);
        Vector3 centre = position + rotation * (m.center * scale);
        float r = radius * 0.85f;
        foreach (var other in placed)
            if ((other.c - centre).sqrMagnitude < (other.r + r) * (other.r + r)) return;
        foreach (Box b in big)
            if (SphereHits(Shrunk(b), centre, r)) return;

        placed.Add((centre, r));
        items.Add(new DecorRock { group = group, variant = variant, position = position, rotation = rotation, scale = Vector3.one * scale });
    }

    // ---------- Terrain helpers ----------

    private Vector3 Downhill(float x, float z)
    {
        float gx = (_shape.Sample(x + 3f, z).height - _shape.Sample(x - 3f, z).height) / 6f;
        float gz = (_shape.Sample(x, z + 3f).height - _shape.Sample(x, z - 3f).height) / 6f;
        var d = new Vector3(-gx, 0f, -gz);
        return d.sqrMagnitude > 1e-8f ? d.normalized : Vector3.forward;
    }

    private Vector3 TerrainNormal(float x, float z)
    {
        float gx = (_shape.Sample(x + 1f, z).height - _shape.Sample(x - 1f, z).height) * 0.5f;
        float gz = (_shape.Sample(x, z + 1f).height - _shape.Sample(x, z - 1f).height) * 0.5f;
        return new Vector3(-gx, 1f, -gz).normalized;
    }

    private float SlopeAt(float x, float z)
    {
        Vector3 n = TerrainNormal(x, z);
        return Mathf.Acos(Mathf.Clamp01(n.y)) * Mathf.Rad2Deg;
    }

    // ---------- Geometry ----------

    private static Box MakeBox(in RockShape m, Vector3 position, Quaternion rotation, Vector3 scale, float shrink)
    {
        return new Box
        {
            c = position + rotation * Vector3.Scale(m.center, scale),
            ax = rotation * Vector3.right,
            ay = rotation * Vector3.up,
            az = rotation * Vector3.forward,
            e = Vector3.Scale(m.extents, scale) * shrink,
        };
    }

    private Box Shrunk(Box b)
    {
        b.e *= _s.BoxShrink;
        return b;
    }

    private static bool SphereHits(in Box b, Vector3 p, float r)
    {
        Vector3 d = p - b.c;
        float x = Mathf.Clamp(Vector3.Dot(d, b.ax), -b.e.x, b.e.x);
        float y = Mathf.Clamp(Vector3.Dot(d, b.ay), -b.e.y, b.e.y);
        float z = Mathf.Clamp(Vector3.Dot(d, b.az), -b.e.z, b.e.z);
        Vector3 closest = b.c + b.ax * x + b.ay * y + b.az * z;
        return (closest - p).sqrMagnitude < r * r;
    }

    // ---------- Random ----------

    private uint Rng(int gx, int gz, uint salt) => TerrainNoise.Hash(gx, gz, _seed + salt * 7919u) | 1u;

    private static float Next(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state & 0xFFFFFF) / 16777216f;
    }
}
