using UnityEngine;

// Relief biome of a whole scene whose terrain is not generated (test and example scenes, made by hand): there is no
// ChunkManager to read the biomes from, so BiomeAtmosphere uses this one everywhere. Ignored when a ChunkManager exists.
public class SceneBiome : MonoBehaviour
{
    public static SceneBiome Instance { get; private set; }

    [SerializeField] private TerrainBiome biome = TerrainBiome.Canyon;

    public TerrainBiome Biome => biome;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("SceneBiome: more than one in the loaded scenes, this one is ignored", this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
