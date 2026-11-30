using System;
using UnityEngine;

[Serializable]
public class BiomesSettings
{
    [Tooltip("Slope above which the ground is a cliff, degrees")]
    [SerializeField] private float _cliffSlope = 35f;
    [Tooltip("Slope above which the plains are hills, degrees")]
    [SerializeField] private float _hillSlope = 9f;
    [Tooltip("Plateau mask above which the ground is the top of a plateau (0..1)")]
    [SerializeField] private float _plateauTop = 0.85f;
    [Tooltip("Plateau mask above which the ground is on the edge of a plateau, its ledges and taluses (0..1)")]
    [SerializeField] private float _plateauEdge = 0.05f;
    [Tooltip("Band of the region map below the plateau line where the plains are foothills (region units, -1..1)")]
    [SerializeField] private float _foothillsBand = 0.06f;
    [Tooltip("Rock mask above which the ground out of the plateaus is a crater rim (0..1)")]
    [SerializeField] private float _craterRim = 0.35f;
    [Tooltip("Sand mask above which the ground is dunes (0..1)")]
    [SerializeField] private float _sand = 0.5f;
    [Tooltip("Sediment mask above which the ground is a dry lake or river bed (0..1)")]
    [SerializeField] private float _sediment = 0.5f;

    public float CliffSlope => _cliffSlope;
    public float HillSlope => _hillSlope;
    public float PlateauTop => _plateauTop;
    public float PlateauEdge => _plateauEdge;
    public float FoothillsBand => _foothillsBand;
    public float CraterRim => _craterRim;
    public float Sand => _sand;
    public float Sediment => _sediment;
}

/// <summary>
/// Classifies a terrain point into a biome from the topology of the generated relief: the masks left by the landscape
/// features (TerrainPoint), the region map and the slope. Pure and thread-safe.
/// </summary>
public class TerrainBiomes
{
    private readonly BiomesSettings _s;
    private readonly PlateausSettings _plateaus;

    public TerrainBiomes(BiomesSettings settings, PlateausSettings plateaus)
    {
        _s = settings;
        _plateaus = plateaus;
    }

    public BiomesSettings Settings => _s;

    // slope : degrees
    public TerrainBiome Classify(in TerrainPoint p, float slope)
    {
        if (p.sand > _s.Sand) return TerrainBiome.Dunes;
        if (p.sediment > _s.Sediment) return TerrainBiome.DryBed;
        if (p.canyon > 0.5f) return TerrainBiome.Canyon;
        if (slope >= _s.CliffSlope) return TerrainBiome.Cliff;
        if (p.plateau >= _s.PlateauTop) return TerrainBiome.Plateau;
        if (p.plateau > _s.PlateauEdge) return TerrainBiome.Talus;

        // Inside the highlands without plateau: the floor of a canyon
        float line = _plateaus.Threshold;
        if (p.region > line + _plateaus.EdgeWidth) return TerrainBiome.Canyon;
        if (p.rock > _s.CraterRim) return TerrainBiome.CraterRim;
        if (p.region > line - _s.FoothillsBand) return TerrainBiome.Foothills;
        if (slope >= _s.HillSlope) return TerrainBiome.Hills;
        return TerrainBiome.Plains;
    }

    /// <summary>How deep a point is in the foothills band: 0 on its plains side, 1 at the foot of the highlands.</summary>
    public float FoothillsDepth(in TerrainPoint p)
    {
        float line = _plateaus.Threshold;
        return TerrainNoise.SmoothStep01(line - _s.FoothillsBand, line, p.region);
    }
}
