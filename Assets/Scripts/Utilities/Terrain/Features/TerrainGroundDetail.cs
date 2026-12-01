using System;
using UnityEngine;

[Serializable]
public class GroundDetailSettings
{
    [Tooltip("Height of the small ground variations in the plains, metres (about their largest bumps); the other grounds multiply it")]
    [SerializeField] private float _amplitude = 4f;
    [Tooltip("Size of the largest variations, metres (the smaller ones are halves of it)")]
    [SerializeField] private float _size = 18f;
    [Tooltip("Number of sizes (each half the previous one)")]
    [SerializeField] private int _octaves = 2;
    [Tooltip("Part of the variations kept on the sand and the dry beds (smooth grounds)")]
    [SerializeField] private float _smoothGrounds = 0.25f;
    [Tooltip("Multiplier in the canyons (floors, benches): a bit rougher than the plains (3.5 until 2026-12-01: too strong in game)")]
    [SerializeField] private float _canyonFactor = 2f;
    [Tooltip("Multiplier on the top of the plateaus")]
    [SerializeField] private float _plateauFactor = 2f;

    public float Amplitude => _amplitude;
    public float Size => Mathf.Max(1f, _size);
    public int Octaves => Mathf.Clamp(_octaves, 1, 5);
    public float SmoothGrounds => _smoothGrounds;
    public float CanyonFactor => _canyonFactor;
    public float PlateauFactor => _plateauFactor;
}

/// <summary>
/// Last feature of the terrain: small variations of the ground, by ground (2026-12-01: plains, plateau tops, canyons) (bumps of 9 and 18 m, about a metre high: the roughness of the floors of Exemple_01 at 10 and 20 m), so that the
/// floors of the canyons and the plains are not perfectly smooth, as in the reference scene Exemple_01 (asked by the
/// user, 2026-11-30). Kept low on the sand and the dry beds. Does not change the masks.
/// </summary>
public class TerrainGroundDetail : ITerrainFeature
{
    private readonly GroundDetailSettings _s;
    private readonly uint _seed;

    public TerrainGroundDetail(GroundDetailSettings settings, uint seed)
    {
        _s = settings;
        _seed = seed;
    }

    public void Apply(ref TerrainPoint p)
    {
        if (_s.Amplitude <= 0f) return;
        // by ground (the biomes are read from the same masks): plains, plateau tops, canyons, then the smooth grounds
        float amount = Mathf.Lerp(1f, _s.PlateauFactor, Mathf.Clamp01(p.plateau));
        amount = Mathf.Lerp(amount, _s.CanyonFactor, Mathf.Clamp01(p.canyon));
        float smooth = Mathf.Clamp01(Mathf.Max(p.sand, p.sediment) * 2f);
        amount *= Mathf.Lerp(1f, _s.SmoothGrounds, smooth);
        p.height += _s.Amplitude * amount * TerrainNoise.Fbm(p.x / _s.Size, p.z / _s.Size, _seed + 31, _s.Octaves);
    }
}
