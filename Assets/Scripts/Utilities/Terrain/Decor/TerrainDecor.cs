using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Group of rock models (Rock_Small, Rock_Medium... Rock_Butte): the first four are the sizes of the scattered rocks.</summary>
public enum RockGroup { Small = 0, Medium = 1, Large = 2, Giant = 3, Eroded = 4, Hoodoo = 5, Balanced = 6, Spire = 7, Column = 8, Butte = 9 }

/// <summary>A rock to place: model, transform. Planned in the background, instantiated by DecorSpawner.</summary>
public struct DecorRock
{
    public RockGroup group;
    public int variant;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
}

/// <summary>Bounds of a rock model in its root space (read on the main thread, used by the planner).</summary>
public struct RockShape
{
    public Vector3 center;
    public Vector3 extents;
}

/// <summary>Where a group of rocks comes from: its probability per cell, its rocks and how many.</summary>
[Serializable]
public class RockSource
{
    [Tooltip("Probability of a group in a cell where this source is (0..1)")]
    public float chance = 0.1f;
    [Tooltip("Weights of the size of the main rock: Small, Medium, Large, Giant")]
    public Vector4 mainSize = new Vector4(0.3f, 0.5f, 0.2f, 0f);
    [Tooltip("Number of smaller rocks around the main one: min, max")]
    public Vector2Int satellites = new Vector2Int(0, 3);

    public RockSource() { }

    public RockSource(float chance, Vector4 mainSize, Vector2Int satellites)
    {
        this.chance = chance;
        this.mainSize = mainSize;
        this.satellites = satellites;
    }
}

[Serializable]
public class DecorSettings
{
    [Tooltip("Size of a cell (m, a divisor of the chunk size): at most one group of rocks per cell, which stays inside it, so two groups never overlap")]
    [SerializeField] private float _cellSize = 32f;

    [Header("Sources (biomes with little relief)")]
    [Tooltip("Plains: a few isolated rocks, in areas set by a large noise")]
    [SerializeField] private RockSource _plains = new RockSource(0.12f, new Vector4(0.35f, 0.5f, 0.15f, 0f), new Vector2Int(0, 2));
    [Tooltip("Size of the areas of the plains with rocks (m)")]
    [SerializeField] private float _plainsPatchSize = 350f;
    [Tooltip("Crater rims: the blocks thrown out by the impact (no giant: they are out of scale on the small craters)")]
    [SerializeField] private RockSource _craterRim = new RockSource(0.7f, new Vector4(0f, 0.4f, 0.6f, 0f), new Vector2Int(2, 6));
    [Tooltip("Crater floors and near ejecta")]
    [SerializeField] private RockSource _crater = new RockSource(0.25f, new Vector4(0.3f, 0.5f, 0.2f, 0f), new Vector2Int(0, 3));
    [Tooltip("Foot of the hills: the blocks rolled down the slope")]
    [SerializeField] private RockSource _hillFoot = new RockSource(0.4f, new Vector4(0f, 0.4f, 0.45f, 0.15f), new Vector2Int(1, 4));
    [Tooltip("Slopes of the hills")]
    [SerializeField] private RockSource _hillSlope = new RockSource(0.12f, new Vector4(0.4f, 0.5f, 0.1f, 0f), new Vector2Int(0, 2));
    [Tooltip("Foothills: more rocks towards the highlands")]
    [SerializeField] private RockSource _foothills = new RockSource(0.3f, new Vector4(0.2f, 0.45f, 0.3f, 0.05f), new Vector2Int(1, 4));
    [Tooltip("Edges of the dry beds: the stones left by the old water")]
    [SerializeField] private RockSource _dryBedEdge = new RockSource(0.35f, new Vector4(0.6f, 0.4f, 0f, 0f), new Vector2Int(0, 3));

    [Header("Rocks")]
    [Tooltip("Scale of the rocks: min, max")]
    [SerializeField] private Vector2 _scale = new Vector2(0.7f, 1.4f);
    [Tooltip("Part of the height of a rock buried in the ground: min, max")]
    [SerializeField] private Vector2 _buried = new Vector2(0.15f, 0.35f);
    [Tooltip("Slope above which no rock is placed (degrees)")]
    [SerializeField] private float _maxSlope = 30f;

    public float CellSize => _cellSize;
    public RockSource Plains => _plains;
    public float PlainsPatchSize => _plainsPatchSize;
    public RockSource CraterRim => _craterRim;
    public RockSource Crater => _crater;
    public RockSource HillFoot => _hillFoot;
    public RockSource HillSlope => _hillSlope;
    public RockSource Foothills => _foothills;
    public RockSource DryBedEdge => _dryBedEdge;
    public Vector2 Scale => _scale;
    public Vector2 Buried => _buried;
    public float MaxSlope => _maxSlope;
}

/// <summary>
/// Plans the decor rocks of a chunk, in the biomes with little relief (plains, foothills, hills, craters, dry beds).
/// Every group of rocks comes from a source read on the relief (crater rim, foot of a hill, edge of a dry bed...);
/// a noise only varies the density. Pure and thread-safe: everything comes from the seed and the position.
/// The world is cut in cells; a cell holds at most one group, kept inside the cell, so groups never overlap
/// and a chunk never needs its neighbours.
/// </summary>
public static class TerrainDecor
{
    private const float FootDistance = 12f;    // distance where a hill foot looks for the slope above it
    private const float FootSlope = 14f;       // slope of the hill above a foot (degrees)
    private const float FootFlat = 10f;        // the foot itself is flatter than this
    private const float FootRise = 2f;         // the hill above a foot is higher than it by this, metres
    private const int Candidates = 4;          // points tried per cell for the source of its group

    public static List<DecorRock> Plan(TerrainShape shape, DecorSettings s, RockShape[][] models, Vector2 origin,
        float chunkSize, IReadOnlyList<TerrainEditSaveData> edits)
    {
        var rocks = new List<DecorRock>();
        float cell = s.CellSize;
        int cells = Mathf.Max(1, Mathf.RoundToInt(chunkSize / cell));
        int cx0 = Mathf.RoundToInt(origin.x / cell), cz0 = Mathf.RoundToInt(origin.y / cell);
        var group = new List<(Vector2 xz, float radius)>();

        for (int j = 0; j < cells; j++)
        {
            for (int i = 0; i < cells; i++)
            {
                int ci = cx0 + i, cj = cz0 + j;
                uint seed = shape.Seed + 7001u;
                float minX = ci * cell, minZ = cj * cell;

                // The group's main rock: among a few random points of the cell, the one with the strongest source
                // (a crater rim is a thin ring, a single point would seldom fall on it)
                float x = 0f, z = 0f, best = 0f;
                RockSource source = null;
                for (int c = 0; c < Candidates; c++)
                {
                    float cx = minX + cell * (0.15f + 0.7f * TerrainNoise.Hash01(ci, cj, seed + 10u * (uint)c));
                    float cz = minZ + cell * (0.15f + 0.7f * TerrainNoise.Hash01(ci, cj, seed + 10u * (uint)c + 1u));
                    RockSource candidate = SourceAt(shape, s, cx, cz, out float density);
                    if (candidate == null || candidate.chance * density <= best) continue;
                    best = candidate.chance * density;
                    source = candidate;
                    x = cx;
                    z = cz;
                }
                if (source == null || TerrainNoise.Hash01(ci, cj, seed + 2) >= best) continue;

                group.Clear();
                uint rng = TerrainNoise.Hash(ci, cj, seed + 3) | 1u;
                RockGroup main = PickSize(source.mainSize, Next(ref rng));
                // a main rock too large for its place in the cell is tried one size smaller
                while (true)
                {
                    TryPlace(shape, s, models, main, x, z, minX, minZ, cell, edits, group, rocks, ref rng);
                    if (group.Count > 0 || main == RockGroup.Small) break;
                    main--;
                }
                if (group.Count == 0) continue;

                int count = Mathf.RoundToInt(Mathf.Lerp(source.satellites.x, source.satellites.y + 0.49f, Next(ref rng)));
                for (int k = 0; k < count; k++)
                {
                    // smaller rocks around the main one, one or two sizes below
                    RockGroup size = (RockGroup)Mathf.Max(0, (int)main - 1 - (Next(ref rng) < 0.4f ? 1 : 0));
                    float angle = Next(ref rng) * Mathf.PI * 2f;
                    float dist = group[0].radius * (1.2f + 1.6f * Next(ref rng)) + 0.5f;
                    float sx = x + Mathf.Cos(angle) * dist, sz = z + Mathf.Sin(angle) * dist;
                    TryPlace(shape, s, models, size, sx, sz, minX, minZ, cell, edits, group, rocks, ref rng);
                }
            }
        }
        return rocks;
    }

    // The source of rocks at a point, null if none (density 0..1 varies its chance)
    private static RockSource SourceAt(TerrainShape shape, DecorSettings s, float x, float z, out float density)
    {
        density = 1f;
        TerrainPoint p = shape.SampleRelief(x, z);
        float slope = SlopeAt(shape, x, z);
        if (slope > s.MaxSlope) return null;
        TerrainBiome biome = shape.Biomes.Classify(p, slope);

        switch (biome)
        {
            case TerrainBiome.Plains:
            case TerrainBiome.Hills:
            case TerrainBiome.Foothills:
            case TerrainBiome.CraterRim:
                break;
            default:
                return null;    // dunes, dry beds, plateaus, taluses, cliffs, canyons: later, biome by biome
        }

        if (biome == TerrainBiome.CraterRim) { density = Mathf.Clamp01(p.rock * 1.5f); return s.CraterRim; }
        if (p.crater > 0.3f) { density = p.crater; return s.Crater; }
        if (p.sediment > 0.12f) return s.DryBedEdge;

        if (biome == TerrainBiome.Hills) return s.HillSlope;
        if (slope < FootFlat && MaxSlopeAround(shape, x, z) > FootSlope) return s.HillFoot;
        if (biome == TerrainBiome.Foothills)
        {
            density = 0.3f + 0.7f * shape.Biomes.FoothillsDepth(p);
            return s.Foothills;
        }

        // plains: only in some areas
        float n = 0.5f + 0.5f * TerrainNoise.Fbm(x / s.PlainsPatchSize, z / s.PlainsPatchSize, shape.Seed + 7101u, 2);
        density = TerrainNoise.SmoothStep01(0.45f, 0.7f, n);
        return density > 0f ? s.Plains : null;
    }

    // Places one rock if it stays inside its cell, does not overlap the rocks of its group, and is away from the constructions
    private static void TryPlace(TerrainShape shape, DecorSettings s, RockShape[][] models, RockGroup size, float x, float z,
        float minX, float minZ, float cell, IReadOnlyList<TerrainEditSaveData> edits,
        List<(Vector2 xz, float radius)> group, List<DecorRock> rocks, ref uint rng)
    {
        RockShape[] variants = models[(int)size];
        if (variants == null || variants.Length == 0) return;
        int variant = Mathf.Min(variants.Length - 1, (int)(Next(ref rng) * variants.Length));
        RockShape model = variants[variant];
        float scale = Mathf.Lerp(s.Scale.x, s.Scale.y, Next(ref rng));
        // horizontal radius, whatever the yaw
        float radius = new Vector2(model.extents.x, model.extents.z).magnitude * scale;
        var xz = new Vector2(x, z);

        if (x - radius < minX || x + radius > minX + cell || z - radius < minZ || z + radius > minZ + cell) return;
        foreach (var other in group)
            if (Vector2.Distance(xz, other.xz) < (radius + other.radius) * 0.85f) return;
        if (edits != null)
            foreach (TerrainEditSaveData edit in edits)
                if (edit.shape != TerrainEditSaveData.Legacy &&
                    Vector2.Distance(xz, new Vector2(edit.position.x, edit.position.z)) < TerrainFlattening.Reach(edit) + radius) return;

        float slope = SlopeAt(shape, x, z);
        if (slope > s.MaxSlope) return;

        // Half aligned on the terrain normal, free yaw, slightly tilted
        float gx = (shape.Sample(x + 1f, z).height - shape.Sample(x - 1f, z).height) * 0.5f;
        float gz = (shape.Sample(x, z + 1f).height - shape.Sample(x, z - 1f).height) * 0.5f;
        Vector3 normal = new Vector3(-gx, 1f, -gz).normalized;
        Quaternion align = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, normal), 0.5f);
        Quaternion rotation = align * Quaternion.Euler((Next(ref rng) - 0.5f) * 10f, Next(ref rng) * 360f, (Next(ref rng) - 0.5f) * 10f);

        // Buried part of its height, more on a slope so that its upper side does not float
        float height = model.extents.y * 2f * scale;
        float bury = height * Mathf.Lerp(s.Buried.x, s.Buried.y, Next(ref rng)) + radius * Mathf.Tan(slope * Mathf.Deg2Rad) * 0.5f;
        float bottom = (model.center.y - model.extents.y) * scale;
        float ground = shape.Sample(x, z).height;

        group.Add((xz, radius));
        rocks.Add(new DecorRock
        {
            group = size,
            variant = variant,
            position = new Vector3(x, ground - bury - bottom, z),
            rotation = rotation,
            scale = Vector3.one * scale,
        });
    }

    /// <summary>Is the rock within reach of a construction (a saved terrain flattening)?</summary>
    public static bool NearEdit(in DecorRock rock, RockShape[][] models, IReadOnlyList<TerrainEditSaveData> edits)
    {
        if (edits == null || edits.Count == 0) return false;
        RockShape m = models[(int)rock.group][rock.variant];
        float radius = new Vector2(m.extents.x * rock.scale.x, m.extents.z * rock.scale.z).magnitude;
        var xz = new Vector2(rock.position.x, rock.position.z);
        foreach (TerrainEditSaveData edit in edits)
            if (edit.shape != TerrainEditSaveData.Legacy &&
                Vector2.Distance(xz, new Vector2(edit.position.x, edit.position.z)) < TerrainFlattening.Reach(edit) + radius) return true;
        return false;
    }

    private static RockGroup PickSize(Vector4 weights, float r)
    {
        float total = weights.x + weights.y + weights.z + weights.w;
        r *= total;
        if ((r -= weights.x) < 0f) return RockGroup.Small;
        if ((r -= weights.y) < 0f) return RockGroup.Medium;
        if ((r -= weights.z) < 0f) return RockGroup.Large;
        return RockGroup.Giant;
    }

    private static float SlopeAt(TerrainShape shape, float x, float z)
    {
        float gx = (shape.Sample(x + 1f, z).height - shape.Sample(x - 1f, z).height) * 0.5f;
        float gz = (shape.Sample(x, z + 1f).height - shape.Sample(x, z - 1f).height) * 0.5f;
        return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
    }

    // Steepest slope around that rises above the point (a foot is below its hill, not above a basin)
    private static float MaxSlopeAround(TerrainShape shape, float x, float z)
    {
        float max = 0f;
        float here = shape.Sample(x, z).height;
        for (int k = 0; k < 6; k++)
        {
            float a = k * Mathf.PI / 3f;
            float sx = x + Mathf.Cos(a) * FootDistance, sz = z + Mathf.Sin(a) * FootDistance;
            if (shape.Sample(sx, sz).height < here + FootRise) continue;
            max = Mathf.Max(max, SlopeAt(shape, sx, sz));
        }
        return max;
    }

    // xorshift, 0..1
    private static float Next(ref uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return (state & 0xFFFFFF) / 16777216f;
    }
}
