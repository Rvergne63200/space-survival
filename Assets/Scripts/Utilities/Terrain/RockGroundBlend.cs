using System.Collections.Generic;
using UnityEngine;


// Sends the terrain it sits on to the rock shader (Nature/Rock World Blend) as global values: heightmap, splatmap and the
// 4 first layers. The rocks then blend into the colour of the ground under them. One terrain at a time: the last enabled
// one wins; disabling it turns the ground blend off.
[ExecuteAlways]
[RequireComponent(typeof(Terrain))]
public class RockGroundBlend : MonoBehaviour
{
    private static readonly int ID_HEIGHT = Shader.PropertyToID("_RockGroundHeight");
    private static readonly int ID_CONTROL = Shader.PropertyToID("_RockGroundControl");
    private static readonly int ID_RECT = Shader.PropertyToID("_RockGroundRect");
    private static readonly int ID_PARAMS = Shader.PropertyToID("_RockGroundParams");
    private static readonly int[] ID_SPLATS =
    {
        Shader.PropertyToID("_RockGroundSplat0"), Shader.PropertyToID("_RockGroundSplat1"),
        Shader.PropertyToID("_RockGroundSplat2"), Shader.PropertyToID("_RockGroundSplat3"),
    };
    private static readonly int[] ID_SPLAT_ST =
    {
        Shader.PropertyToID("_RockGroundST0"), Shader.PropertyToID("_RockGroundST1"),
        Shader.PropertyToID("_RockGroundST2"), Shader.PropertyToID("_RockGroundST3"),
    };

    // The terrain heightmap stores heights in [0, 32766 / 65535]
    private const float HEIGHTMAP_MAX = 32766f / 65535f;

    private Terrain _terrain;

    private void OnEnable()
    {
        _terrain = GetComponent<Terrain>();
        TerrainCallbacks.heightmapChanged += OnHeightmapChanged;
        TerrainCallbacks.textureChanged += OnTextureChanged;
        Apply();
    }

    private void OnDisable()
    {
        TerrainCallbacks.heightmapChanged -= OnHeightmapChanged;
        TerrainCallbacks.textureChanged -= OnTextureChanged;
        Shader.SetGlobalVector(ID_PARAMS, Vector4.zero);
    }

    // The heightmap render texture can be recreated (domain reload, terrain settings): send it again when it changed
    private void Update()
    {
        if (_terrain != null && _terrain.terrainData != null && Shader.GetGlobalTexture(ID_HEIGHT) != _terrain.terrainData.heightmapTexture) Apply();
    }

    private void OnValidate()
    {
        if (isActiveAndEnabled) Apply();
    }

    private void OnHeightmapChanged(Terrain terrain, RectInt region, bool synched)
    {
        if (terrain == _terrain) Apply();
    }

    private void OnTextureChanged(Terrain terrain, string textureName, RectInt region, bool synched)
    {
        if (terrain == _terrain) Apply();
    }

    // Sends the current state of the terrain to the shader
    public void Apply()
    {
        if (_terrain == null || _terrain.terrainData == null)
        {
            Debug.LogWarning($"RockGroundBlend on {name}: no terrain data, the rocks are not blended into the ground.");
            Shader.SetGlobalVector(ID_PARAMS, Vector4.zero);
            return;
        }

        TerrainData data = _terrain.terrainData;
        Vector3 corner = _terrain.transform.position;
        Shader.SetGlobalTexture(ID_HEIGHT, data.heightmapTexture);
        Shader.SetGlobalTexture(ID_CONTROL, data.alphamapTextureCount > 0 ? data.GetAlphamapTexture(0) : Texture2D.blackTexture);
        Shader.SetGlobalVector(ID_RECT, new Vector4(corner.x, corner.z, data.size.x, data.size.z));
        Shader.SetGlobalVector(ID_PARAMS, new Vector4(corner.y, data.size.y / HEIGHTMAP_MAX, 1f, 0f));

        SetLayers(data.terrainLayers);
    }

    // The 4 first ground layers, as global values (the same for every chunk of the generated world)
    public static void SetLayers(TerrainLayer[] layers)
    {
        for (int i = 0; i < ID_SPLATS.Length; i++)
        {
            TerrainLayer layer = i < layers.Length ? layers[i] : null;
            Texture texture = layer != null && layer.diffuseTexture != null ? layer.diffuseTexture : Texture2D.grayTexture;
            Vector2 tile = layer != null ? layer.tileSize : Vector2.one;
            Vector2 offset = layer != null ? layer.tileOffset : Vector2.zero;
            Shader.SetGlobalTexture(ID_SPLATS[i], texture);
            // Same placement as the terrain shader (World UV): uv = world position / tile size + offset / tile size
            Shader.SetGlobalVector(ID_SPLAT_ST[i], new Vector4(1f / tile.x, 1f / tile.y, offset.x / tile.x, offset.y / tile.y));
        }
    }

    /// <summary>
    /// Generated world (chunks): gives the terrain of a chunk to the rocks placed on it, in a property block of each
    /// renderer (heightmap, splatmap, rectangle), instead of the global values of a single terrain. A rock that crosses
    /// the edge of the chunk takes the heights of the edge on the other side (the shader clamps).
    /// </summary>
    public static void ApplyTo(Terrain terrain, IEnumerable<Renderer> renderers)
    {
        TerrainData data = terrain.terrainData;
        Vector3 corner = terrain.transform.position;
        var block = new MaterialPropertyBlock();
        foreach (Renderer renderer in renderers)
        {
            renderer.GetPropertyBlock(block);
            block.SetTexture(ID_HEIGHT, data.heightmapTexture);
            block.SetTexture(ID_CONTROL, data.alphamapTextureCount > 0 ? data.GetAlphamapTexture(0) : Texture2D.blackTexture);
            block.SetVector(ID_RECT, new Vector4(corner.x, corner.z, data.size.x, data.size.z));
            block.SetVector(ID_PARAMS, new Vector4(corner.y, data.size.y / HEIGHTMAP_MAX, 1f, 0f));
            renderer.SetPropertyBlock(block);
        }
    }
}
