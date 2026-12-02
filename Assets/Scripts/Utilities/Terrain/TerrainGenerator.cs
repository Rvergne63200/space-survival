using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Generates the terrain of a chunk (on the Chunk prefab, created by ChunkManager): computes its heights from the
/// TerrainShape in the background, applies them, replays the saved flattenings, then raises ev_OnTerminateGeneration.
/// </summary>
public class TerrainGenerator : MonoBehaviour
{
    public UnityEvent<TerrainData> ev_OnTerminateGeneration;

    [Tooltip("Size of the chunk (m), set by ChunkManager")]
    public int size = 64;
    [Tooltip("Height range of the terrain (m): the generated heights must stay between 0 and this value")]
    public float maxHeight = 1024;

    // Grounds: the terrain layers of the TerrainData (Ground_Rust, Ground_Dust...) are painted from the biomes of the
    // relief (TerrainGrounds), so they are continuous between the chunks and the same at every generation.
    [Header("Grounds")]
    [SerializeField] private GroundsSettings grounds = new GroundsSettings();
    [Tooltip("Texels per side of the ground map of a chunk (power of two)")]
    [SerializeField] private int groundResolution = 64;

    // Wind ripples of the terrain shader, by biome (TerrainRipples): mostly on the flat ground of the canyons
    [Header("Sand ripples")]
    [SerializeField] private RipplesSettings ripples = new RipplesSettings();

    private Terrain terrain;
    private TerrainShape shape;
    private Texture2D rippleTexture;

    private void OnDestroy()
    {
        if (rippleTexture != null) Destroy(rippleTexture);
    }
    // World position (X, Z) of the south-west corner of the chunk
    private Vector2 origin;

    /// <summary>Shape of the relief the chunk is generated from (null before Initialize), for the later steps (decor).</summary>
    public TerrainShape Shape => shape;
    /// <summary>World position (X, Z) of the south-west corner of the chunk.</summary>
    public Vector2 Origin => origin;

    public void Initialize(Vector2Int coord, TerrainShape shape, int size)
    {
        terrain = GetComponent<Terrain>();
        terrain.terrainData = Instantiate(terrain.terrainData);
        terrain.GetComponent<TerrainCollider>().terrainData = terrain.terrainData;

        // Used by the "Terrain/World UV Standard" shader to position the textures from the world position
        Shader.SetGlobalVector("_WorldUVTerrainSize", new Vector4(size, size, 0f, 0f));

        this.size = size;
        this.shape = shape;
        origin = new Vector2(coord.x * size, coord.y * size);

        Generate();
    }

    async void Generate()
    {
        TerrainData data = terrain.terrainData;

        data.heightmapResolution = size + 1;
        data.size = new Vector3(size, maxHeight, size);

        int layerCount = data.terrainLayers.Length;
        if (layerCount > 1)
        {
            data.alphamapResolution = groundResolution;
        }
        int groundRes = data.alphamapResolution;
        GroundLayers groundLayers = GroundLayers.Find(data.terrainLayers);

        // Heights and grounds in parallel, both read from the TerrainShape only
        Task<float[,]> heightsTask = Task.Run(() => GenerateHeights());
        Task<float[,,]> groundsTask = layerCount > 1
            ? Task.Run(() => TerrainGrounds.Generate(shape, grounds, groundLayers, layerCount, origin, size, groundRes))
            : Task.FromResult<float[,,]>(null);
        Task<float[]> ripplesTask = Task.Run(() => TerrainRipples.Generate(shape, ripples, origin, size));
        float[,] heights = await heightsTask;
        float[,,] groundMap = await groundsTask;
        float[] rippleMask = await ripplesTask;

        if (this == null) return;

        data.SetHeights(0, 0, heights);
        if (groundMap != null)
        {
            data.SetAlphamaps(0, 0, groundMap);
        }
        if (rippleMask != null)
        {
            if (rippleTexture != null) Destroy(rippleTexture);
            // crests across the prevailing wind of the world (TerrainWind), the same on every chunk
            rippleTexture = TerrainRipples.Apply(terrain, ripples, rippleMask, origin, size, shape.Wind.PrevailingDirection);
        }

        // Saved terrain flattenings (constructions), before the objects are placed on the terrain
        if (ChunkManager.Instance != null)
        {
            ChunkManager.Instance.ApplyTerrainEdits(terrain);
        }

        ev_OnTerminateGeneration.Invoke(data);
    }

    private float[,] GenerateHeights()
    {
        float[,] heights = new float[size + 1, size + 1];

        for (int x = 0; x <= size; x++)
        {
            for (int y = 0; y <= size; y++)
            {
                heights[y, x] = Mathf.Clamp01(shape.Sample(origin.x + x, origin.y + y).height / maxHeight);
            }
        }

        return heights;
    }
}
