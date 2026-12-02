using System;
using UnityEngine;

/// <summary>The ground layers that the biomes paint, found by name in the TerrainData of a chunk (-1 = missing).</summary>
public struct GroundLayers
{
    public int rust, dust, ochre, sediment, rockWall;

    public static GroundLayers Find(TerrainLayer[] layers)
    {
        return new GroundLayers
        {
            rust = IndexOf(layers, "Ground_Rust"),
            dust = IndexOf(layers, "Ground_Dust"),
            ochre = IndexOf(layers, "Ground_Ochre"),
            sediment = IndexOf(layers, "Ground_Sediment"),
            rockWall = IndexOf(layers, "Ground_RockWall"),
        };
    }

    private static int IndexOf(TerrainLayer[] layers, string name)
    {
        for (int i = 0; i < layers.Length; i++)
            if (layers[i] != null && layers[i].name == name) return i;
        return -1;
    }
}

[Serializable]
public class GroundsSettings
{
    [Tooltip("Radius of the blur between the biomes, texels (about metres): width of the soft transitions")]
    [SerializeField] private int _blendRadius = 4;
    [Tooltip("Slope where the bare rock layer starts, degrees (36 until 2026-12-02: a clean line at the top of the taluses)")]
    [SerializeField] private float _rockWallFrom = 34f;
    [Tooltip("Slope where the ground is only bare rock, degrees (46 until 2026-12-02)")]
    [SerializeField] private float _rockWallTo = 54f;
    [Tooltip("Noise added to the slope before the bare rock threshold, degrees: the edge of the rock wanders, with patches of rock on the talus and of sand on the wall")]
    [SerializeField] private float _rockWallNoise = 7f;
    [Tooltip("Radius of the blur of the bare rock layer, texels (about metres; at most the blend radius)")]
    [SerializeField] private int _rockWallBlur = 2;
    [Tooltip("Share of dust in the foothills and hills: min and max, varied by a noise")]
    [SerializeField] private Vector2 _hillDust = new Vector2(0.1f, 0.45f);
    [Tooltip("Size of the patches of the dust nuance, metres")]
    [SerializeField] private float _nuanceSize = 90f;

    public int BlendRadius => _blendRadius;
    public float RockWallFrom => _rockWallFrom;
    public float RockWallTo => _rockWallTo;
    public float RockWallNoise => _rockWallNoise;
    public int RockWallBlur => Mathf.Clamp(_rockWallBlur, 0, _blendRadius);
    public Vector2 HillDust => _hillDust;
    public float NuanceSize => _nuanceSize;
}

/// <summary>
/// Paints the ground layers of a chunk from the biomes of the generated relief: one ground per biome, soft
/// transitions (blur computed with a margin around the chunk, so two neighbour chunks agree on their edges), dust
/// in the craters, and bare rock on the steep slopes. Pure and thread-safe.
/// </summary>
public static class TerrainGrounds
{
    private const int Layers = 5;
    private const int Rust = 0, Dust = 1, Ochre = 2, Sediment = 3, RockWall = 4;

    /// <summary>Alphamap (res × res × layerCount) of the chunk whose south-west corner is at origin.</summary>
    public static float[,,] Generate(TerrainShape shape, GroundsSettings s, GroundLayers layers, int layerCount,
        Vector2 origin, float size, int res)
    {
        // Texel (x, y) is at x / (res - 1) of the chunk, like the alphamap of Unity
        float step = size / (res - 1);
        int margin = s.BlendRadius * 2;
        int n = res + 2 * margin;
        // one more texel on each side for the slope
        int nh = n + 2;

        var points = new TerrainPoint[nh, nh];
        for (int y = 0; y < nh; y++)
            for (int x = 0; x < nh; x++)
                points[y, x] = shape.SampleRelief(origin.x + (x - margin - 1) * step, origin.y + (y - margin - 1) * step);

        // Ground of each biome, before the blur
        var w = new float[Layers][,];
        for (int k = 0; k < Layers; k++) w[k] = new float[n, n];
        var rocks = new float[n, n];     // weight of the bare rock, before its blur

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                ref TerrainPoint p = ref points[y + 1, x + 1];
                float gx = (points[y + 1, x + 2].height - points[y + 1, x].height) / (2f * step);
                float gz = (points[y + 2, x + 1].height - points[y, x + 1].height) / (2f * step);
                float slope = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                // Bare rock of the slopes (2026-12-02): the threshold wanders with a noise (patches of 30 m, then of
                // 8 m), so the edge of the rock is not a clean line along the top of the talus
                float wander = TerrainNoise.Fbm(p.x / 30f, p.z / 30f, shape.Seed + 903u, 2)
                    + 0.5f * TerrainNoise.Gradient(p.x / 8f, p.z / 8f, shape.Seed + 904u);
                rocks[y, x] = TerrainNoise.SmoothStep01(s.RockWallFrom, s.RockWallTo, slope + s.RockWallNoise * wander);

                TerrainBiome biome = shape.Biomes.Classify(p, slope);
                float dust;
                switch (biome)
                {
                    case TerrainBiome.Dunes: w[Ochre][y, x] = 1f; continue;
                    case TerrainBiome.DryBed: w[Sediment][y, x] = 1f; continue;
                    case TerrainBiome.CraterRim: dust = 1f; break;
                    case TerrainBiome.Foothills:
                    case TerrainBiome.Hills:
                        float nuance = 0.5f + 0.5f * TerrainNoise.Fbm(p.x / s.NuanceSize, p.z / s.NuanceSize, shape.Seed + 901u, 2);
                        dust = Mathf.Lerp(s.HillDust.x, s.HillDust.y, nuance);
                        // the foothills darken towards the highlands, so their edge on the plains side does not show
                        if (biome == TerrainBiome.Foothills) dust *= shape.Biomes.FoothillsDepth(p);
                        break;
                    default: dust = 0f; break;     // plains, plateaus, taluses, cliffs, canyons
                }
                // the dust of the ejecta fills the craters
                dust = Mathf.Max(dust, Mathf.Clamp01(p.crater * 1.4f));
                w[Dust][y, x] = dust;
                w[Rust][y, x] = 1f - dust;
            }
        }

        for (int k = 0; k < Layers; k++)
            w[k] = Blur(w[k], n, s.BlendRadius);
        // a narrower blur for the rock: its edge stays irregular, but soft
        rocks = Blur(rocks, n, s.RockWallBlur);

        // Crop the margin, add the bare rock of the slopes, and give each weight to its terrain layer
        int[] target = { layers.rust, layers.dust, layers.ochre, layers.sediment, layers.rockWall };
        int fallback = layers.rust >= 0 ? layers.rust : 0;
        var map = new float[res, res, layerCount];
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int gx = x + margin, gy = y + margin;
                float rock = rocks[gy, gx];
                float total = 0f;
                for (int k = 0; k < Layers; k++)
                {
                    float v = k == RockWall ? rock : w[k][gy, gx] * (1f - rock);
                    int layer = target[k] >= 0 ? target[k] : fallback;
                    map[y, x, layer] += v;
                    total += v;
                }
                if (total <= 0f)
                {
                    map[y, x, fallback] = 1f;
                    continue;
                }
                for (int l = 0; l < layerCount; l++)
                    map[y, x, l] /= total;
            }
        }
        return map;
    }

    // Two passes of a separable box blur (close to a gaussian)
    private static float[,] Blur(float[,] src, int n, int radius)
    {
        if (radius <= 0) return src;
        // the margin around the chunk (2 × radius) is what these two passes read beyond its edges
        float[,] a = (float[,])src.Clone(), b = new float[n, n];
        for (int pass = 0; pass < 2; pass++)
        {
            BoxBlur(a, b, n, radius, true);
            BoxBlur(b, a, n, radius, false);
        }
        return a;
    }

    private static void BoxBlur(float[,] src, float[,] dst, int n, int r, bool horizontal)
    {
        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++)
            {
                float sum = 0f;
                int count = 0;
                for (int o = -r; o <= r; o++)
                {
                    int k = i + o;
                    if (k < 0 || k >= n) continue;
                    sum += horizontal ? src[j, k] : src[k, j];
                    count++;
                }
                if (horizontal) dst[j, i] = sum / count;
                else dst[i, j] = sum / count;
            }
        }
    }
}
