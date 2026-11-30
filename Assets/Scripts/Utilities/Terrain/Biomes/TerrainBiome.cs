/// <summary>
/// Kind of ground of a terrain point, read from the topology of the generated relief (TerrainBiomes): the relief is
/// generated first, the biomes follow it. They will decide the ground layers and what is placed on the ground.
/// </summary>
public enum TerrainBiome
{
    Plains,     // flat open ground
    Hills,      // gentle slopes of the plains (rounded hills)
    Talus,      // edge of a plateau below its top: ledges and slopes between the cliffs
    Foothills,  // plains at the foot of the plateaus
    Cliff,      // steep walls: plateau edges, terraces, canyon walls
    Plateau,    // flat top of the plateaus
    Canyon,     // floor of a canyon cut in a plateau
    Dunes,      // sand basins
    DryBed,     // floors of the dry lakes and rivers
    CraterRim,  // rims and ejecta of the craters
}

public static class TerrainBiomeExtensions
{
    /// <summary>Name of the biome shown to the player.</summary>
    public static string DisplayName(this TerrainBiome biome)
    {
        switch (biome)
        {
            case TerrainBiome.Plains: return "Plaines";
            case TerrainBiome.Hills: return "Collines";
            case TerrainBiome.Talus: return "Talus";
            case TerrainBiome.Foothills: return "Piémont";
            case TerrainBiome.Cliff: return "Falaises";
            case TerrainBiome.Plateau: return "Plateau";
            case TerrainBiome.Canyon: return "Canyon";
            case TerrainBiome.Dunes: return "Dunes";
            case TerrainBiome.DryBed: return "Lit sec";
            case TerrainBiome.CraterRim: return "Rebord de cratère";
            default: return biome.ToString();
        }
    }
}
