using UnityEngine;

/// <summary>
/// Shape of the planet surface: the landscape features applied in turn to a point. A pure function of the world
/// position, the seed and the settings (thread-safe, deterministic), so every chunk, the map and the areas that are
/// not loaded agree without saving anything.
/// </summary>
public class TerrainShape
{
    private readonly ITerrainFeature[] _features;

    /// <summary>Seed of the world, for the later steps of the generation (grounds, decor).</summary>
    public uint Seed { get; }

    /// <summary>The biomes, read from the relief.</summary>
    public TerrainBiomes Biomes { get; }

    public TerrainShape(TerrainShapeSettings settings, uint seed)
    {
        Seed = seed;
        // The order matters : each feature reads the masks left by the previous ones
        _features = new ITerrainFeature[]
        {
            new TerrainRegions(settings.Regions, seed),
            new TerrainPlains(settings.Plains, seed),
            new TerrainPlateaus(settings.Plateaus, seed),
            new TerrainDunes(settings.Dunes, seed),
            new TerrainDryLakes(settings.DryLakes, settings.Plains.BaseHeight, seed),
            new TerrainDryRivers(settings.DryRivers, seed),
            new TerrainCraters(settings.Craters, seed),
            new TerrainGroundDetail(settings.GroundDetail, seed),
        };
        Biomes = new TerrainBiomes(settings.Biomes, settings.Plateaus);
        Wind = new TerrainWind(this, settings.Wind, seed);
    }

    /// <summary>The wind map: prevailing wind and effect of the relief on the wind.</summary>
    public TerrainWind Wind { get; }

    public TerrainSample Sample(float x, float z) => SampleRelief(x, z).ToSample();

    /// <summary>The relief at a point, with the masks left by the features.</summary>
    public TerrainPoint SampleRelief(float x, float z)
    {
        var p = new TerrainPoint { x = x, z = z };
        foreach (ITerrainFeature feature in _features)
            feature.Apply(ref p);
        return p;
    }

    /// <summary>Biome of a point, from the relief and its slope.</summary>
    public TerrainBiome BiomeAt(float x, float z)
    {
        TerrainPoint p = SampleRelief(x, z);
        float gx = (SampleRelief(x + 1f, z).height - SampleRelief(x - 1f, z).height) * 0.5f;
        float gz = (SampleRelief(x, z + 1f).height - SampleRelief(x, z - 1f).height) * 0.5f;
        return Biomes.Classify(p, Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg);
    }
}
