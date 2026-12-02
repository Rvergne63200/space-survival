using System;
using UnityEngine;

[Serializable]
public class WindSettings
{
    [Header("Prevailing wind")]
    [Tooltip("The weather wind turns at most this far on each side of the prevailing wind, degrees (the prevailing direction is drawn from the seed)")]
    [SerializeField] private float _prevailingSpread = 70f;

    [Header("Canyons (at the bottom, faded up the walls)")]
    [Tooltip("Wind speed at the bottom of a canyon when the wind blows along it (it rushes between the walls)")]
    [SerializeField] private float _canyonAlong = 1.6f;
    [Tooltip("Wind speed at the bottom of a canyon when the wind blows across it (sheltered by the walls)")]
    [SerializeField] private float _canyonAcross = 0.2f;
    [Tooltip("How much the wind at the bottom turns to follow the canyon, 0 to 1")]
    [SerializeField] private float _canyonFollow = 0.9f;
    [Tooltip("Radius over which the axis of a canyon is read from the relief, metres (about its width)")]
    [SerializeField] private float _axisRadius = 45f;

    [Header("Exposure (tops, ridges, plateau edges)")]
    [Tooltip("Radius of the ring the height of a point is compared with, metres")]
    [SerializeField] private float _exposureRadius = 80f;
    [Tooltip("Height above the ring that gives the full exposure, metres")]
    [SerializeField] private float _exposureHeight = 40f;
    [Tooltip("Extra wind at the full exposure (0.25: +25 %)")]
    [SerializeField] private float _exposureGain = 0.25f;
    [Tooltip("Less wind in the hollows (height below the ring), at most (0.2: -20 %)")]
    [SerializeField] private float _hollowLoss = 0.2f;

    [Header("Lee shelter (behind hills, buttes, cliffs)")]
    [Tooltip("Distances upwind where the relief is read, metres")]
    [SerializeField] private float[] _leeDistances = { 12f, 25f, 50f, 90f, 150f };
    [Tooltip("Angle of the relief upwind (seen from the point) where the shelter starts, degrees")]
    [SerializeField] private float _leeFrom = 4f;
    [Tooltip("Angle of the relief upwind where the shelter is full, degrees")]
    [SerializeField] private float _leeTo = 22f;
    [Tooltip("Wind speed kept in a full shelter")]
    [SerializeField] private float _leeKeep = 0.35f;

    [Header("Deflection along the slopes")]
    [Tooltip("Distance of the samples of the slope the wind goes around, metres")]
    [SerializeField] private float _deflectRadius = 30f;
    [Tooltip("Slope where the deflection is full, degrees")]
    [SerializeField] private float _deflectSlope = 25f;
    [Tooltip("Share of the wind across the slope that is turned along it, 0 to 1")]
    [SerializeField] private float _deflect = 0.7f;

    public float PrevailingSpread => _prevailingSpread;
    public float CanyonAlong => _canyonAlong;
    public float CanyonAcross => _canyonAcross;
    public float CanyonFollow => _canyonFollow;
    public float AxisRadius => Mathf.Max(5f, _axisRadius);
    public float ExposureRadius => Mathf.Max(5f, _exposureRadius);
    public float ExposureHeight => Mathf.Max(1f, _exposureHeight);
    public float ExposureGain => _exposureGain;
    public float HollowLoss => _hollowLoss;
    public float[] LeeDistances => _leeDistances ?? new float[0];
    public float LeeFrom => _leeFrom;
    public float LeeTo => Mathf.Max(_leeFrom + 0.1f, _leeTo);
    public float LeeKeep => _leeKeep;
    public float DeflectRadius => Mathf.Max(2f, _deflectRadius);
    public float DeflectSlope => Mathf.Max(1f, _deflectSlope);
    public float Deflect => _deflect;
}

/// <summary>Effect of the relief on the wind at a point: the direction it blows toward there, and its speed factor.</summary>
public struct WindRelief
{
    public Vector2 direction;   // world (x, z), normalized: where the air goes
    public float factor;        // multiplier of the weather wind speed

    public static WindRelief None(Vector2 direction) => new WindRelief { direction = direction, factor = 1f };
}

/// <summary>
/// The wind map of the generated world, from the relief (pure and thread-safe like TerrainShape): for a weather wind
/// blowing toward a direction, the local direction and speed factor at a point.
/// - Canyons: at the bottom, a wind along the canyon rushes between the walls (CanyonAlong) and follows it, a wind
///   across it passes over (CanyonAcross); faded up the walls. The axis is read from the relief (structure tensor of
///   the slopes around the point), so it follows the bends.
/// - Out of the canyons: more wind on the tops and edges (exposure), less in the hollows and behind a relief that
///   stands upwind (lee shelter), and the wind turned along the steep slopes instead of climbing them (deflection).
/// The prevailing wind of the world (where the weather wind comes from most of the time, and the one the sand ripples
/// follow) is drawn from the seed. The weather (WeatherSystem) adds the time and the slow local noise.
/// </summary>
public class TerrainWind
{
    private readonly TerrainShape _shape;
    private readonly WindSettings _s;

    /// <summary>Direction the prevailing wind comes from, degrees (0 = from +Z, clockwise).</summary>
    public float PrevailingFrom { get; }

    public WindSettings Settings => _s;

    public TerrainWind(TerrainShape shape, WindSettings settings, uint seed)
    {
        _shape = shape;
        _s = settings ?? new WindSettings();
        PrevailingFrom = TerrainNoise.Hash01(17, 41, seed + 7919u) * 360f;
    }

    /// <summary>Direction (world x, z, normalized) the prevailing wind blows toward.</summary>
    public Vector2 PrevailingDirection => BlowToward(PrevailingFrom);

    /// <summary>Direction (world x, z) a wind coming from this angle blows toward (0 = from +Z, clockwise).</summary>
    public static Vector2 BlowToward(float fromDegrees)
    {
        float a = fromDegrees * Mathf.Deg2Rad;
        return new Vector2(-Mathf.Sin(a), -Mathf.Cos(a));
    }

    private float H(float x, float z) => _shape.SampleRelief(x, z).height;

    /// <summary>The relief effect at (x, z) on a wind blowing toward "blow" (normalized).</summary>
    public WindRelief At(float x, float z, Vector2 blow)
    {
        if (blow.sqrMagnitude < 1e-6f) return WindRelief.None(blow);
        blow.Normalize();

        TerrainPoint p = _shape.SampleRelief(x, z);
        float factor = 1f;
        Vector2 dir = blow;

        // ---- Canyon: depth below the plateau (0 on top, 1 from half the depth down)
        float depth = 0f;
        if (p.canyon > 0.01f)
        {
            float full = Mathf.Max(1f, p.canyonTop - p.canyonFloor);
            depth = p.canyon * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((p.canyonTop - p.height) / (0.5f * full)));
        }

        if (depth > 0.001f)
        {
            Vector2 axis = Axis(x, z, _s.AxisRadius);
            float along = Vector2.Dot(blow, axis);
            if (along < 0f) { axis = -axis; along = -along; }

            float canyonFactor = Mathf.Lerp(_s.CanyonAcross, _s.CanyonAlong, along * along);
            factor = Mathf.Lerp(1f, canyonFactor, depth);
            dir = Vector2.Lerp(blow, axis, depth * _s.CanyonFollow).normalized;
        }

        float open = 1f - depth;
        if (open <= 0.001f) return new WindRelief { direction = dir, factor = factor };

        // ---- Exposure: height against the ring around
        float r = _s.ExposureRadius, ring = 0f;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            ring += H(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r);
        }
        float relative = (p.height - ring / 8f) / _s.ExposureHeight;
        float exposure = relative >= 0f ? 1f + Mathf.Clamp01(relative) * _s.ExposureGain : 1f - Mathf.Clamp01(-relative) * _s.HollowLoss;

        // ---- Lee shelter: the steepest angle of the relief seen upwind
        float steepest = 0f;
        foreach (float d in _s.LeeDistances)
        {
            if (d <= 0f) continue;
            float rise = H(x - blow.x * d, z - blow.y * d) - p.height;
            steepest = Mathf.Max(steepest, rise / d);
        }
        float angle = Mathf.Atan(steepest) * Mathf.Rad2Deg;
        float lee = Mathf.Lerp(1f, _s.LeeKeep, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(_s.LeeFrom, _s.LeeTo, angle)));

        factor *= Mathf.Lerp(1f, exposure * lee, open);

        // ---- Deflection: the part of the wind across the slope turned along it
        float g = _s.DeflectRadius;
        var slope = new Vector2(H(x + g, z) - H(x - g, z), H(x, z + g) - H(x, z - g)) / (2f * g);
        float steep = Mathf.Clamp01(Mathf.Atan(slope.magnitude) * Mathf.Rad2Deg / _s.DeflectSlope);
        if (steep > 0.001f)
        {
            Vector2 up = slope.normalized;
            Vector2 turned = dir - up * (Vector2.Dot(dir, up) * _s.Deflect * steep * open);
            if (turned.sqrMagnitude > 1e-4f) dir = turned.normalized;
        }

        return new WindRelief { direction = dir, factor = factor };
    }

    /// <summary>
    /// Axis of the valley or ridge around (x, z) (normalized, sign arbitrary): the direction across which the relief
    /// changes least. Structure tensor of the slopes on two rings: the slopes of both walls of a canyon point opposite
    /// ways but give the same orientation, so the axis holds in the middle of the floor too.
    /// </summary>
    public Vector2 Axis(float x, float z, float radius)
    {
        float xx = 0f, xz = 0f, zz = 0f;
        const float e = 4f;
        for (int ringIndex = 1; ringIndex <= 2; ringIndex++)
        {
            float r = radius * ringIndex * 0.5f;
            for (int k = 0; k < 8; k++)
            {
                float a = (k + ringIndex * 0.5f) * Mathf.PI / 4f;
                float px = x + Mathf.Cos(a) * r, pz = z + Mathf.Sin(a) * r;
                float gx = (H(px + e, pz) - H(px - e, pz)) / (2f * e);
                float gz = (H(px, pz + e) - H(px, pz - e)) / (2f * e);
                xx += gx * gx; xz += gx * gz; zz += gz * gz;
            }
        }

        // Main eigenvector of [[xx, xz], [xz, zz]]: across the valley; the axis is perpendicular to it
        float theta = 0.5f * Mathf.Atan2(2f * xz, xx - zz);
        var across = new Vector2(Mathf.Cos(theta), Mathf.Sin(theta));
        return new Vector2(-across.y, across.x);
    }
}
