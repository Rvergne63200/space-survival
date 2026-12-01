/// <summary>
/// A terrain point while the landscape features are applied to it in turn (TerrainShape): its position, the height
/// being built, and the masks that the earlier features leave for the later ones (a dune is not on a plateau…).
/// </summary>
public struct TerrainPoint
{
    // World position (metres)
    public float x, z;
    // Position distorted at the large scales (TerrainRegions), so that the big shapes are never straight
    public float warpedX, warpedZ;
    // Large scale region value, about -1..1 : low = sand basins, high = plateaus
    public float region;
    // Height being built (metres)
    public float height;

    // Masks 0..1 left by the features
    public float plateau;   // on a plateau (0 in the canyons)
    public float basin;     // in a sand basin
    public float sand;      // ground of sand (dunes)
    public float sediment;  // ground of sediment (dry lake floors, river beds)
    public float rock;      // bare rock (cliffs, canyon walls, crater rims)
    public float crater;    // inside a crater or on its near ejecta (floor, walls, rim)
    public float canyon;    // in a canyon cut in a plateau (floor, talus, walls)

    // Geometry of the canyon at the point (where canyon > 0), for its dressing
    public float canyonFloor;   // height of the canyon floor (metres)
    public float canyonTop;     // height of the plateau above it (metres)
    public float canyonOffset;  // distance from the foot of the talus: negative on the floor, then talus, then wall (metres)
    public float canyonTalus;   // length of the talus (metres): the wall starts at this offset
    public float canyonBench;   // height of the bench between the lower wall and the upper step (metres)

    public TerrainSample ToSample() => new TerrainSample { height = height, sand = sand, sediment = sediment, rock = rock };
}
