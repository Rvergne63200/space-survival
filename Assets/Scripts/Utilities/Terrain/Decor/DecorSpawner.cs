using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Places the decor rocks of a chunk (on the Chunk prefab), once its terrain is generated: planned in the background
/// by TerrainDecor from the relief, then instantiated as children of the chunk. Nothing is saved: the same rocks come
/// back at every generation. Rocks under a construction are not placed, and are removed when one is built.
/// </summary>
public class DecorSpawner : MonoBehaviour
{
    [SerializeField] private DecorSettings settings = new DecorSettings();

    [Header("Models")]
    [SerializeField] private GameObject[] smallRocks;
    [SerializeField] private GameObject[] mediumRocks;
    [SerializeField] private GameObject[] largeRocks;
    [SerializeField] private GameObject[] giantRocks;
    [Tooltip("Keep the colliders of the small rocks (off: the player walks through them, cheaper)")]
    [SerializeField] private bool smallRockColliders = false;

    // Name of the invisible collider child of an imported model
    private const string ColliderChild = "Collider";

    private readonly List<GameObject> spawned = new List<GameObject>();

    public DecorSettings Settings => settings;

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

        List<DecorRock> rocks = await Task.Run(() => TerrainDecor.Plan(shape, settings, shapes, origin, size, edits));
        if (this == null) return;

        foreach (DecorRock rock in rocks)
        {
            GameObject rockObject = Instantiate(models[(int)rock.size][rock.variant], rock.position, rock.rotation, transform);
            rockObject.transform.localScale = Vector3.one * rock.scale;
            if (rock.size == RockSize.Small && !smallRockColliders)
            {
                Transform collider = rockObject.transform.Find(ColliderChild);
                if (collider != null) Destroy(collider.gameObject);
            }
            spawned.Add(rockObject);
        }
    }

    /// <summary>Removes the rocks within reach of a point (a construction is built there).</summary>
    public void RemoveAround(Vector3 center, float reach)
    {
        var xz = new Vector2(center.x, center.z);
        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            GameObject rock = spawned[i];
            if (rock == null) { spawned.RemoveAt(i); continue; }
            Vector3 p = rock.transform.position;
            if (Vector2.Distance(xz, new Vector2(p.x, p.z)) > reach + RadiusOf(rock)) continue;
            Destroy(rock);
            spawned.RemoveAt(i);
        }
    }

    private static float RadiusOf(GameObject rock)
    {
        Renderer renderer = rock.GetComponentInChildren<Renderer>();
        if (renderer == null) return 0f;
        Vector3 e = renderer.bounds.extents;
        return new Vector2(e.x, e.z).magnitude;
    }

    private GameObject[][] Models() => new[] { smallRocks, mediumRocks, largeRocks, giantRocks };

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
