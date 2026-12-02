using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Places the decor rocks of a chunk (on the Chunk prefab), once its terrain is generated: planned in the background
/// from the relief (TerrainDecor for the biomes with little relief, TerrainCanyonDecor for the canyons), then
/// instantiated as children of the chunk. Nothing is saved: the same rocks come
/// back at every generation. Rocks under a construction are not placed, and are removed when one is built.
/// </summary>
public class DecorSpawner : MonoBehaviour
{
    [SerializeField] private DecorSettings settings = new DecorSettings();
    [SerializeField] private CanyonDecorSettings canyonSettings = new CanyonDecorSettings();

    [Header("Models")]
    [SerializeField] private GameObject[] smallRocks;
    [SerializeField] private GameObject[] mediumRocks;
    [SerializeField] private GameObject[] largeRocks;
    [SerializeField] private GameObject[] giantRocks;
    [Tooltip("Rock_Eroded_01-06, in order: pans (04-06) and blocks of the canyon walls")]
    [SerializeField] private GameObject[] erodedRocks;
    [SerializeField] private GameObject[] hoodooRocks;
    [SerializeField] private GameObject[] balancedRocks;
    [SerializeField] private GameObject[] spireRocks;
    [Tooltip("Rock_Column_01-03, in order (the canyons use Rock_Column_03)")]
    [SerializeField] private GameObject[] columnRocks;
    [SerializeField] private GameObject[] butteRocks;
    [Header("Dust clouds (sources of the sand storms)")]
    [Tooltip("Dust cloud raised by the wind (DustCloudWind), as in the scene Exemple_01")]
    [SerializeField] private GameObject dustCloud;
    [Tooltip("One dust cloud per square of this size, metres (24 per km2 in Exemple_01)")]
    [SerializeField] private float dustCellSize = 200f;
    [Tooltip("Height of the dust clouds above the ground, metres")]
    [SerializeField] private float dustHeight = 5f;
    [Tooltip("No dust cloud on a slope steeper than this, degrees")]
    [SerializeField] private float dustMaxSlope = 25f;
    [Tooltip("Part of the squares that get a dust cloud, by biome of its point (a biome missing from the list: 1, every square)")]
    [SerializeField] private BiomeDust[] dustByBiome;

    [System.Serializable]
    private struct BiomeDust
    {
        public TerrainBiome biome;
        [Range(0f, 1f)] public float chance;
    }

    [Tooltip("Main thread time given to placing rocks per frame, shared by every chunk (ms): a canyon chunk placed all its rocks in one frame, ~35 ms")]
    [SerializeField] private float spawnBudget = 2f;
    private static int budgetFrame = -1;
    private static double budgetUsed;

    [Tooltip("Keep the colliders of the small rocks (off: the player walks through them, cheaper)")]
    [SerializeField] private bool smallRockColliders = false;

    // Name of the invisible collider child of an imported model
    private const string ColliderChild = "Collider";

    private readonly List<GameObject> spawned = new List<GameObject>();
    private readonly List<Renderer> rockRenderers = new List<Renderer>();

    // The canyon dressing of the world, shared by the chunks (it memoizes the cells it computed)
    private static TerrainCanyonDecor canyonDecor;
    private static readonly object canyonLock = new object();

    public DecorSettings Settings => settings;

    /// <summary>The rocks of an area (world X, Z) changed: placed on a chunk, or removed under a construction (minimap).</summary>
    public static event System.Action<Rect> RocksChanged;

    // Called by TerrainGenerator.ev_OnTerminateGeneration (wired in the Chunk prefab), once the heights are generated
    public async void Spawn(TerrainData data)
    {
        TerrainGenerator generator = GetComponent<TerrainGenerator>();
        if (generator == null || generator.Shape == null) return;

        GameObject[][] models = Models();
        RockShape[][] shapes = Shapes(models);
        TerrainShape shape = generator.Shape;
        Vector2 origin = generator.Origin;
        float size = generator.size;
        var edits = ChunkManager.Instance != null
            ? new List<TerrainEditSaveData>(ChunkManager.Instance.TerrainEdits)
            : new List<TerrainEditSaveData>();

        TerrainCanyonDecor canyon = CanyonDecor(shape, shapes);

        List<DecorRock> rocks = await Task.Run(() =>
        {
            List<DecorRock> list = TerrainDecor.Plan(shape, settings, shapes, origin, size, edits);
            foreach (DecorRock rock in canyon.ItemsIn(origin, size))
                if (!TerrainDecor.NearEdit(rock, shapes, edits)) list.Add(rock);
            return list;
        });
        if (this == null) return;

        var watch = new System.Diagnostics.Stopwatch();
        foreach (DecorRock rock in rocks)
        {
            // Spread over the frames: once the budget of this frame is spent, go on at the next one
            while (true)
            {
                if (Time.frameCount != budgetFrame) { budgetFrame = Time.frameCount; budgetUsed = 0; }
                if (budgetUsed < spawnBudget) break;
                await Task.Yield();
                if (this == null) return;
            }
            watch.Restart();

            GameObject rockObject = Instantiate(models[(int)rock.group][rock.variant], rock.position, rock.rotation, transform);
            rockObject.transform.localScale = rock.scale;
            if (rock.group == RockGroup.Small && !smallRockColliders)
            {
                // the collider child is under the rotated child of the imported model, not under its root
                foreach (Transform child in rockObject.GetComponentsInChildren<Transform>())
                    if (child.name == ColliderChild) Destroy(child.gameObject);
            }
            spawned.Add(rockObject);
            rockRenderers.AddRange(rockObject.GetComponentsInChildren<Renderer>());
            budgetUsed += watch.Elapsed.TotalMilliseconds;
        }

        // Ground blend of the rocks (Nature/Rock World Blend): the terrain of this chunk under them
        Terrain terrain = GetComponent<Terrain>();
        if (terrain != null)
        {
            RockGroundBlend.SetLayers(terrain.terrainData.terrainLayers);     // the same for every chunk (cheap)
            RockGroundBlend.ApplyTo(terrain, rockRenderers);
        }
        rockRenderers.Clear();

        SpawnDustClouds(shape, origin, size);
        RocksChanged?.Invoke(new Rect(origin, new Vector2(size, size)));
    }

    // One dust cloud per square, at a point drawn from the seed; the chunk that holds the point places it
    private float DustChance(TerrainBiome biome)
    {
        if (dustByBiome != null)
            foreach (BiomeDust d in dustByBiome)
                if (d.biome == biome) return d.chance;
        return 1f;
    }

    private void SpawnDustClouds(TerrainShape shape, Vector2 origin, float size)
    {
        if (dustCloud == null || dustCellSize <= 0f) return;
        int x0 = Mathf.FloorToInt(origin.x / dustCellSize), x1 = Mathf.FloorToInt((origin.x + size) / dustCellSize);
        int z0 = Mathf.FloorToInt(origin.y / dustCellSize), z1 = Mathf.FloorToInt((origin.y + size) / dustCellSize);
        uint seed = shape.Seed + 5003u;
        for (int j = z0; j <= z1; j++)
        {
            for (int i = x0; i <= x1; i++)
            {
                float x = (i + 0.1f + 0.8f * TerrainNoise.Hash01(i, j, seed)) * dustCellSize;
                float z = (j + 0.1f + 0.8f * TerrainNoise.Hash01(i, j, seed + 1)) * dustCellSize;
                if (x < origin.x || x >= origin.x + size || z < origin.y || z >= origin.y + size) continue;
                float h = shape.Sample(x, z).height;
                float gx = (shape.Sample(x + 2f, z).height - shape.Sample(x - 2f, z).height) / 4f;
                float gz = (shape.Sample(x, z + 2f).height - shape.Sample(x, z - 2f).height) / 4f;
                if (Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg > dustMaxSlope) continue;
                TerrainBiome biome = shape.BiomeAt(x, z);
                if (TerrainNoise.Hash01(i, j, seed + 2) >= DustChance(biome)) continue;
                GameObject cloud = Instantiate(dustCloud, new Vector3(x, h + dustHeight, z), Quaternion.identity, transform);
                // Sand of the biome (WeatherSystem.SandDensity): fewer clouds raised in the plains than in the canyons
                DustCloudWind wind = cloud.GetComponent<DustCloudWind>();
                if (wind != null && WeatherSystem.Instance != null) wind.Density = WeatherSystem.Instance.SandDensity(biome);
                spawned.Add(cloud);
            }
        }
    }

    /// <summary>Removes the rocks within reach of a point (a construction is built there).</summary>
    public void RemoveAround(Vector3 center, float reach)
    {
        var xz = new Vector2(center.x, center.z);
        bool removed = false;
        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            GameObject rock = spawned[i];
            if (rock == null) { spawned.RemoveAt(i); continue; }
            Vector3 p = rock.transform.position;
            if (Vector2.Distance(xz, new Vector2(p.x, p.z)) > reach + RadiusOf(rock)) continue;
            // Destroy happens at the end of the frame: the collider leaves the physics now, before the minimap reads it
            foreach (Collider collider in rock.GetComponentsInChildren<Collider>()) collider.enabled = false;
            Destroy(rock);
            spawned.RemoveAt(i);
            removed = true;
        }
        if (removed) RocksChanged?.Invoke(new Rect(xz - Vector2.one * reach, Vector2.one * reach * 2f));
    }

    private static float RadiusOf(GameObject rock)
    {
        Renderer renderer = rock.GetComponentInChildren<Renderer>();
        if (renderer == null) return 0f;
        Vector3 e = renderer.bounds.extents;
        return new Vector2(e.x, e.z).magnitude;
    }

    // One array per RockGroup, in its order
    private GameObject[][] Models() => new[]
    {
        smallRocks, mediumRocks, largeRocks, giantRocks, erodedRocks, hoodooRocks, balancedRocks, spireRocks, columnRocks, butteRocks,
    };

    private TerrainCanyonDecor CanyonDecor(TerrainShape shape, RockShape[][] shapes)
    {
        lock (canyonLock)
        {
            if (canyonDecor == null || canyonDecor.Shape != shape)
                canyonDecor = new TerrainCanyonDecor(shape, canyonSettings, shapes);
            return canyonDecor;
        }
    }

    // Bounds of each model in its root space, from its visible meshes (not its collider)
    private static RockShape[][] Shapes(GameObject[][] models)
    {
        var shapes = new RockShape[models.Length][];
        for (int k = 0; k < models.Length; k++)
        {
            GameObject[] list = models[k] ?? new GameObject[0];
            shapes[k] = new RockShape[list.Length];
            for (int v = 0; v < list.Length; v++)
                shapes[k][v] = ShapeOf(list[v]);
        }
        return shapes;
    }

    private static RockShape ShapeOf(GameObject model)
    {
        if (model == null) return default;
        Matrix4x4 toRoot = model.transform.worldToLocalMatrix;
        bool any = false;
        Bounds bounds = default;
        foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>(true))
        {
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) continue;
            Matrix4x4 m = toRoot * renderer.transform.localToWorldMatrix;
            Bounds b = filter.sharedMesh.bounds;
            for (int c = 0; c < 8; c++)
            {
                Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1));
                Vector3 p = m.MultiplyPoint3x4(corner);
                if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; }
                else bounds.Encapsulate(p);
            }
        }
        return new RockShape { center = bounds.center, extents = bounds.extents };
    }
}
