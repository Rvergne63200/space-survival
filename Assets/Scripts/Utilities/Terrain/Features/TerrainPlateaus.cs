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
    [Tooltip("The walls are this much gentler in places, degrees (varied along the canyon, never steeper than the wall slope)")]
    [SerializeField] private float _wallSlopeVariation = 9f;
    [Tooltip("Thickness of the rock layers of the lower wall, metres: min, max (each layer = a steep face, then a narrow ledge)")]
    [SerializeField] private Vector2 _wallStrata = new Vector2(11f, 18f);
    [Tooltip("The foot of the walls moves back and forth by this much, metres (spurs and recesses, ~110 m apart)")]
    [SerializeField] private float _wallOutline = 6f;
    [Tooltip("Bumps on the faces of the walls, metres (~18 m wide)")]
    [SerializeField] private float _wallRoughness = 1.2f;
    [Tooltip("Height of the talus at the foot of the walls, metres: min, max")]
    [SerializeField] private Vector2 _talusHeight = new Vector2(8f, 14f);
    [Tooltip("Height of the bench between the lower wall and the upper step, as a part of the plateau height: min, max (~80 m for 100 m in Exemple_01)")]
    [SerializeField] private Vector2 _benchHeight = new Vector2(0.75f, 0.85f);
    [Tooltip("Width of the bench, metres: min, max (varied along the canyon; at or under 0 there is no bench, the upper step follows the wall)")]
    [SerializeField] private Vector2 _benchWidth = new Vector2(-15f, 50f);
    [Tooltip("Slope of the upper step, from the bench to the top of the plateau, degrees (30 to 45 in Exemple_01)")]
    [SerializeField] private float _upperSlope = 40f;

    public float Threshold => _threshold;
    public float Height => _height;
    public int Strata => Mathf.Max(1, _strata);
    public float EdgeWidth => Mathf.Max(0.001f, _edgeWidth);
    public float CanyonSize => _canyonSize;
    public Vector2 CanyonFloor => _canyonFloor;
    public float CanyonWallSlope => Mathf.Clamp(_canyonWallSlope, 20f, 70f);
    public float WallSlopeVariation => Mathf.Clamp(_wallSlopeVariation, 0f, 30f);
    public Vector2 WallStrata => _wallStrata;
    public float WallOutline => Mathf.Max(0f, _wallOutline);
    public float WallRoughness => Mathf.Max(0f, _wallRoughness);
    public Vector2 TalusHeight => _talusHeight;
    public Vector2 BenchHeight => _benchHeight;
    public Vector2 BenchWidth => _benchWidth;
    public float UpperSlope => Mathf.Clamp(_upperSlope, 15f, 70f);
}

/// <summary>
/// Plateaus in the high regions, cut by canyons down to the plains. The outer cliffs are stratified in terraces;
/// the canyons follow the profile of the reference scene Exemple_01: a flat floor, a talus at the foot of the walls
/// (steep at the top, flat at the foot), a steep lower wall up to a bench (~80 % of the height, 0 to 50 m wide), then
/// a gentler upper step up to the top of the plateau. Leaves the plateau and
/// canyon masks, and marks the cliffs and walls as rock.
/// </summary>
public class TerrainPlateaus : ITerrainFeature
{
    private const float DistanceStep = 4f;     // step of the finite differences of the canyon distance, metres
    private const float TopRounding = 6f;      // the top edge of the walls is rounded over this height, metres
    private const float BenchRounding = 3f;    // the edge of the bench is rounded over this height, metres
    private const float BenchRise = 2f;        // the bench rises this much across its width, metres
    private const float TalusRounding = 3f;    // the top of the talus bends into the wall over this height, metres
    private const float StrataFace = 1.15f;    // slope of the faces of the rock layers, times the wall ramp (under ~70°)
    private const float StrataLedge = 0.4f;    // slope of their ledges, times the wall ramp (~40° on a 65° wall)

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
        float cut = 1f, inCanyon = 0f, wall = 0f, offset = 0f, talus = 0f, bench = 0f;
        if (outer > 0f) cut = CanyonCut(p, height, out inCanyon, out wall, out offset, out talus, out bench);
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
            p.canyonBench = floorHeight + bench * terrace;
        }
        p.canyon = Mathf.Max(p.canyon, canyon);
    }

    // Fraction of the plateau height left by the canyons (0 on their floor, 1 outside), from the distance to the
    // nearest canyon line. inCanyon: 1 on the floor, the talus and the walls; wall: 1 on the walls; offset: distance
    // from the foot of the talus (negative on the floor, metres); talus: length of the talus (metres); bench: height of
    // the bench above the floor (metres)
    private float CanyonCut(in TerrainPoint p, float height, out float inCanyon, out float wall, out float offset, out float talus,
        out float bench)
    {
        // Spurs and recesses (2026-12-02): the whole profile moves back and forth along the canyon
        float d = CanyonDistance(p) + _s.WallOutline * TerrainNoise.Fbm(p.x / 110f, p.z / 110f, _seed + 25, 2);

        float floor = Mathf.Lerp(_s.CanyonFloor.x, _s.CanyonFloor.y,
            0.5f + 0.5f * TerrainNoise.Fbm(p.x / 700f, p.z / 700f, _seed + 21, 2));
        // Talus (method of the scene Exemple_01): ~37° at the top, flat at the foot
        float talusHeight = Mathf.Lerp(_s.TalusHeight.x, _s.TalusHeight.y,
            0.5f + 0.5f * TerrainNoise.Gradient(p.x / 150f, p.z / 150f, _seed + 22));   // 40 m in Exemple_01: too fast here, it moves the foot of the wall and steepens it
        float talusLength = talusHeight / 0.62f * 1.3f;
        // the walls are gentler in places, never steeper than set (the distance estimate already steepens some)
        float wallSlope = _s.CanyonWallSlope - _s.WallSlopeVariation *
            (0.5f + 0.5f * TerrainNoise.Fbm(p.x / 260f, p.z / 260f, _seed + 26, 2));
        float wallRise = Mathf.Tan(wallSlope * Mathf.Deg2Rad);
        float upperRise = Mathf.Tan(_s.UpperSlope * Mathf.Deg2Rad);

        // Two levels (Exemple_01): the lower wall up to the bench, the bench, the upper step
        bench = height * Mathf.Lerp(_s.BenchHeight.x, _s.BenchHeight.y,
            0.5f + 0.5f * TerrainNoise.Fbm(p.x / 500f, p.z / 500f, _seed + 23, 2));
        float benchWidth = Mathf.Max(0f, Mathf.Lerp(_s.BenchWidth.x, _s.BenchWidth.y,
            0.5f + 0.5f * TerrainNoise.Fbm(p.x / 400f, p.z / 400f, _seed + 24, 2)));
        float benchStart = talusLength + Mathf.Max(0f, bench - talusHeight) / wallRise;
        float benchEnd = benchStart + benchWidth;
        float upperLength = Mathf.Max(0f, height - bench - BenchRise) / upperRise;

        float s = d - floor;
        offset = s;
        talus = talusLength;
        // Talus: ~37° at the top, flat at the foot; past its top it goes on at 37° under the wall
        float talusCurve = s < talusLength
            ? talusHeight * Mathf.Pow(Mathf.Max(0f, s) / talusLength, 1.6f)
            : talusHeight + (s - talusLength) * 1.6f * talusHeight / talusLength;
        float h;
        if (s <= 0f) h = 0f;
        else if (s < talusLength - TalusRounding * 3f) h = talusCurve;
        else
        {
            float lower = talusHeight + (s - talusLength) * wallRise;
            lower = Strata(lower, p, talusHeight, bench);
            // the top of the talus bends into the wall instead of a sharp angle (2026-12-02)
            lower = SmoothMax(talusCurve, lower, TalusRounding);
            float benchLine = bench + BenchRise * Mathf.Clamp01((s - benchStart) / Mathf.Max(1f, benchWidth));
            float upper = bench + BenchRise + (s - benchEnd) * upperRise;
            h = SmoothMin(lower, Mathf.Max(benchLine, upper), BenchRounding);
            h = SmoothMin(h, height, TopRounding);
        }

        float end = floor + benchEnd + upperLength;
        inCanyon = 1f - TerrainNoise.SmoothStep01(end, end + 20f, d);
        bool onLower = s > talusLength && s < benchStart;
        bool onUpper = s > benchEnd && h < height - 1f;
        wall = onLower || onUpper ? 1f : 0f;

        // Bumps on the rock faces, from the top of the talus to the top edge (not on the floor nor the plateau)
        float faces = TerrainNoise.SmoothStep01(talusHeight, talusHeight + 8f, h) * (1f - TerrainNoise.SmoothStep01(height - 10f, height - 2f, h));
        h += faces * _s.WallRoughness * TerrainNoise.Fbm(p.x / 18f, p.z / 18f, _seed + 27, 2);

        return Mathf.Clamp01(h / Mathf.Max(1f, height));
    }

    // Rock layers of the lower wall (2026-12-02): the straight ramp becomes steep faces (×StrataFace of its slope)
    // separated by narrow ledges (×StrataLedge), at the same world heights on both sides of a canyon, gently dipping.
    // The mean slope is unchanged and the ramp is kept as is near the talus and the bench, so they do not move
    private float Strata(float x, in TerrainPoint p, float talusHeight, float bench)
    {
        float window = TerrainNoise.SmoothStep01(talusHeight, talusHeight + 10f, x) * (1f - TerrainNoise.SmoothStep01(bench - 10f, bench, x));
        if (window <= 0f) return x;
        float thickness = Mathf.Lerp(_s.WallStrata.x, _s.WallStrata.y,
            0.5f + 0.5f * TerrainNoise.Fbm(p.x / 600f, p.z / 600f, _seed + 28, 2));
        if (thickness < 2f) return x;
        // world height of the point, the layers dip by a few metres over a few hundred
        float y = p.height + x + 4f * TerrainNoise.Fbm(p.x / 300f, p.z / 300f, _seed + 29, 2);
        float u = y / thickness;
        u -= Mathf.Floor(u);
        // the face takes (1 - ledge) of the layer, the ledge the rest, so that a whole layer rises by its thickness
        const float ledge = (StrataFace - 1f) / (StrataFace - StrataLedge);
        float offset = u < 1f - ledge
            ? (StrataFace - 1f) * u
            : (StrataFace - 1f) * (1f - ledge) - (1f - StrataLedge) * (u - (1f - ledge));
        return x + window * offset * thickness;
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

    // Smooth maximum of a and b, rounded over k
    private static float SmoothMax(float a, float b, float k) => -SmoothMin(-a, -b, k);
}
