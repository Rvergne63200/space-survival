using System;
using UnityEngine;

[Serializable]
public class PlateausSettings
{
    [Tooltip("Region value above which the ground rises into plateaus (-1..1, lower = more plateaus)")]
    [SerializeField] private float _threshold = 0.1f;
    [Tooltip("Height of the plateaus above the plains, metres (the canyons are this deep)")]
    [SerializeField] private float _height = 100f;
    [Tooltip("Number of rock layers (terraces) in the outer cliffs of the plateaus")]
    [SerializeField] private int _strata = 4;
    [Tooltip("Steepness of the outer cliffs (region width of the edge, smaller = steeper)")]
    [SerializeField] private float _edgeWidth = 0.15f;

    [Header("Canyons (reference: scene Exemple_01)")]
    [Tooltip("Size of the canyon network cut in the plateaus, metres")]
    [SerializeField] private float _canyonSize = 1200f;
    [Tooltip("Half width of the flat floor of a canyon, metres: min, max (varied along the canyon)")]
    [SerializeField] private Vector2 _canyonFloor = new Vector2(45f, 110f);
    [Tooltip("Slope of the canyon walls in the heightmap, degrees (the rock kit covers them). The distance to the canyon line is an estimate: some walls come out steeper, keep under ~70° there")]
    [SerializeField] private float _canyonWallSlope = 65f;
    [Tooltip("Height of the talus at the foot of the walls, metres: min, max")]
    [SerializeField] private Vector2 _talusHeight = new Vector2(8f, 14f);

    public float Threshold => _threshold;
    public float Height => _height;
    public int Strata => Mathf.Max(1, _strata);
    public float EdgeWidth => Mathf.Max(0.001f, _edgeWidth);
    public float CanyonSize => _canyonSize;
    public Vector2 CanyonFloor => _canyonFloor;
    public float CanyonWallSlope => Mathf.Clamp(_canyonWallSlope, 20f, 70f);
    public Vector2 TalusHeight => _talusHeight;
}

/// <summary>
/// Plateaus in the high regions, cut by canyons down to the plains. The outer cliffs are stratified in terraces;
/// the canyons follow the profile of the reference scene Exemple_01: a flat floor, a talus at the foot of the walls
/// (steep at the top, flat at the foot), then a single wall up to the top of the plateau. Leaves the plateau and
/// canyon masks, and marks the cliffs and walls as rock.
/// </summary>
public class TerrainPlateaus : ITerrainFeature
{
    private const float DistanceStep = 4f;     // step of the finite differences of the canyon distance, metres
    private const float TopRounding = 6f;      // the top edge of the walls is rounded over this height, metres

    private readonly PlateausSettings _s;
    private readonly uint _seed;

    public TerrainPlateaus(PlateausSettings settings, uint seed)
    {
        _s = settings;
        _seed = seed;
    }

    public void Apply(ref TerrainPoint p)
    {
        // Jagged outline : the edge noise moves the cliff back and forth
        float edgeNoise = 0.05f * TerrainNoise.Fbm(p.x / 220f, p.z / 220f, _seed + 4, 3);
        float outer = TerrainNoise.SmoothStep01(_s.Threshold, _s.Threshold + _s.EdgeWidth, p.region + edgeNoise);

        // Terraces of the outer cliffs : the rise is split in steps, each step a flat-ish ledge then a steep wall
        float strata = _s.Strata;
        float t = outer * strata;
        float step = Mathf.Floor(t);
        float terrace = (step + TerrainNoise.SmoothStep01(0.35f, 1f, t - step)) / strata;
        terrace = Mathf.Lerp(terrace, outer, 0.3f);                         // ledges not perfectly flat

        float height = _s.Height * (1f + 0.15f * TerrainNoise.Fbm(p.x / 400f, p.z / 400f, _seed + 12, 2));
        // the canyons only exist in the plateaus (their distance is the costly part of the relief)
        float cut = 1f, inCanyon = 0f, wall = 0f, offset = 0f, talus = 0f;
        if (outer > 0f) cut = CanyonCut(p, height, out inCanyon, out wall, out offset, out talus);
        float floorHeight = p.height;
        p.height += height * terrace * cut;

        float canyon = outer * inCanyon;
        float plateau = outer * cut;
        float cliff = plateau * (1f - plateau) * 4f;                        // 1 in the middle of the edge
        // the canyon walls are rock only inside a canyon (elsewhere the rock mask would read as a crater rim)
        float canyonWall = canyon > 0.5f ? wall : 0f;
        p.rock = Mathf.Max(p.rock, Mathf.Clamp01(Mathf.Max(cliff * 1.5f, canyonWall)));
        p.plateau = plateau;
        if (canyon > p.canyon)
        {
            // geometry of the canyon, for its dressing (TerrainCanyonDecor)
            p.canyonFloor = floorHeight;
            p.canyonTop = floorHeight + height * terrace;
            p.canyonOffset = offset;
            p.canyonTalus = talus;
        }
        p.canyon = Mathf.Max(p.canyon, canyon);
    }

    // Fraction of the plateau height left by the canyons (0 on their floor, 1 outside), from the distance to the
    // nearest canyon line. inCanyon: 1 on the floor, the talus and the walls; wall: 1 on the walls; offset: distance
    // from the foot of the talus (negative on the floor, metres); talus: length of the talus (metres)
    private float CanyonCut(in TerrainPoint p, float height, out float inCanyon, out float wall, out float offset, out float talus)
    {
        float d = CanyonDistance(p);

        float floor = Mathf.Lerp(_s.CanyonFloor.x, _s.CanyonFloor.y,
            0.5f + 0.5f * TerrainNoise.Fbm(p.x / 700f, p.z / 700f, _seed + 21, 2));
        // Talus (method of the scene Exemple_01): ~37° at the top, flat at the foot
        float talusHeight = Mathf.Lerp(_s.TalusHeight.x, _s.TalusHeight.y,
            0.5f + 0.5f * TerrainNoise.Gradient(p.x / 150f, p.z / 150f, _seed + 22));   // 40 m in Exemple_01: too fast here, it moves the foot of the wall and steepens it
        float talusLength = talusHeight / 0.62f * 1.3f;
        float wallRise = Mathf.Tan(_s.CanyonWallSlope * Mathf.Deg2Rad);
        float wallLength = Mathf.Max(0f, height - talusHeight) / wallRise;

        float s = d - floor;
        offset = s;
        talus = talusLength;
        float h;
        if (s <= 0f) h = 0f;
        else if (s < talusLength) h = talusHeight * Mathf.Pow(s / talusLength, 1.6f);
        else h = SmoothMin(talusHeight + (s - talusLength) * wallRise, height, TopRounding);

        float end = floor + talusLength + wallLength;
        inCanyon = 1f - TerrainNoise.SmoothStep01(end, end + 20f, d);
        wall = s > talusLength && h < height - 1f ? 1f : 0f;
        return Mathf.Clamp01(h / Mathf.Max(1f, height));
    }

    // Distance (metres) to the nearest canyon line: the zero lines of a distorted noise, as value / gradient in the
    // distorted space. A first order estimate, continuous and cheap; the walls come out steeper than set in places
    // (some above 70°: the rock pans cover them; Exemple_01 has walls of ~65°). Tried and dropped (2026-11-30): the gradient
    // in world space (steeper), and a projection on the line by Newton steps (it jumps between two lines near the
    // branches, steps in the walls)
    private float CanyonDistance(in TerrainPoint p)
    {
        float cx = p.warpedX + 120f * TerrainNoise.Fbm(p.x / 250f, p.z / 250f, _seed + 11, 2);
        float cz = p.warpedZ;
        float n = Network(cx, cz);
        float gx = (Network(cx + DistanceStep, cz) - Network(cx - DistanceStep, cz)) / (2f * DistanceStep);
        float gz = (Network(cx, cz + DistanceStep) - Network(cx, cz - DistanceStep)) / (2f * DistanceStep);
        return Mathf.Abs(n) / Mathf.Max(Mathf.Sqrt(gx * gx + gz * gz), 1e-6f);
    }

    private float Network(float x, float z) => TerrainNoise.Fbm(x / _s.CanyonSize, z / _s.CanyonSize, _seed + 7, 2);

    // Smooth minimum of a and b, rounded over k
    private static float SmoothMin(float a, float b, float k)
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }
}
