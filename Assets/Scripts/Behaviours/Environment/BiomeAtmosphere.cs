using System.Collections.Generic;
using UnityEngine;

// Atmosphere of the place where the camera is (on the "Weather" object, next to the WeatherSystem): the dust haze and the
// ambient light of a clear day follow the relief biomes (BiomeAtmosphereSettings).
// - The biomes are read under the camera and on two rings around it ("nearRing", "farRing"), weighted, so that the
//   atmosphere does not jump when walking from a cliff to a talus; the result is then reached in about "blendTime" seconds
// - Biome of a position: ChunkManager.TryGetBiomeAt (generated world), else the SceneBiome of the scene (hand-made test
//   scenes); without either, nothing is changed
// - Fog: given to the WeatherSystem as the clear weather haze (a storm goes over it)
// - Ambient light: gradient (sky / horizon / ground) dimmed by the night (DayNightCycle.LightLevel) and the storms
//   (WeatherSystem.AmbientFactor); the scene ambient light is given back when the world is unloaded
public class BiomeAtmosphere : MonoBehaviour
{
    public static BiomeAtmosphere Instance { get; private set; }

    [SerializeField] private BiomeAtmosphereSettings settings;
    // Seconds between two readings of the biomes around the camera
    [SerializeField] private float sampleInterval = 0.5f;

    // Read only, shown in the Inspector during play: the biome under the camera
    [Header("Now")]
    [SerializeField] private TerrainBiome biomeHere;

    private const int RingPoints = 8;

    private BiomeAtmosphereSettings.Profile current;
    private BiomeAtmosphereSettings.Profile target;
    private bool hasProfile;
    private float nextSample;
    private readonly Dictionary<TerrainBiome, float> weights = new Dictionary<TerrainBiome, float>();

    // Scene values, given back when the world is unloaded
    private UnityEngine.Rendering.AmbientMode sceneAmbientMode;
    private Color sceneAmbientSky;
    private Color sceneAmbientEquator;
    private Color sceneAmbientGround;

    // False when there is no settings asset or no biome to read: the WeatherSystem keeps its own haze
    public bool HasProfile => hasProfile;

    // Haze of a clear day at the camera (exponential squared density, color)
    public float FogDensity => current.fogDensity;
    public Color FogColor => current.fogColor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        sceneAmbientMode = RenderSettings.ambientMode;
        sceneAmbientSky = RenderSettings.ambientSkyColor;
        sceneAmbientEquator = RenderSettings.ambientEquatorColor;
        sceneAmbientGround = RenderSettings.ambientGroundColor;

        if (settings == null)
        {
            Debug.LogWarning("BiomeAtmosphere: no settings, the haze and the ambient light do not follow the biomes", this);
        }
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Instance = null;

        RenderSettings.ambientMode = sceneAmbientMode;
        RenderSettings.ambientSkyColor = sceneAmbientSky;
        RenderSettings.ambientEquatorColor = sceneAmbientEquator;
        RenderSettings.ambientGroundColor = sceneAmbientGround;
    }

    private void Update()
    {
        if (settings == null) return;

        if (Time.time >= nextSample)
        {
            nextSample = Time.time + sampleInterval;

            if (TrySample(out BiomeAtmosphereSettings.Profile sampled))
            {
                // First reading: no blend from nothing
                if (!hasProfile) current = sampled;

                target = sampled;
                hasProfile = true;
            }
        }

        if (!hasProfile) return;

        float t = 1f - Mathf.Exp(-Time.deltaTime * 3f / Mathf.Max(settings.BlendTime, 0.01f));
        current = BiomeAtmosphereSettings.Profile.Lerp(current, target, t);
    }

    // After the DayNightCycle (Update) has set the light level of the frame
    private void LateUpdate()
    {
        if (!hasProfile) return;

        DayNightCycle cycle = DayNightCycle.Instance;
        WeatherSystem weather = WeatherSystem.Instance;
        float light = (cycle != null ? cycle.LightLevel : 1f) * (weather != null ? weather.AmbientFactor : 1f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = current.ambientSky * light;
        RenderSettings.ambientEquatorColor = current.ambientEquator * light;
        RenderSettings.ambientGroundColor = current.ambientGround * light;
    }

    // Relief biome of a world position: the generated world (ChunkManager), else the SceneBiome of a hand-made scene.
    // Shared by the atmosphere and the minimap so that both agree
    public static bool TryGetBiomeAt(float x, float z, out TerrainBiome biome)
    {
        if (ChunkManager.Instance != null) return ChunkManager.Instance.TryGetBiomeAt(x, z, out biome);

        if (SceneBiome.Instance != null)
        {
            biome = SceneBiome.Instance.Biome;
            return true;
        }

        biome = TerrainBiome.Plains;
        return false;
    }

    private static Vector3 ViewPosition()
    {
        CameraManager cameras = CameraManager.Instance;

        if (cameras != null && cameras.Camera != null) return cameras.Camera.transform.position;

        Camera main = Camera.main;
        return main != null ? main.transform.position : Vector3.zero;
    }

    // Weighted mix of the profiles of the biomes under and around the camera
    private bool TrySample(out BiomeAtmosphereSettings.Profile profile)
    {
        profile = settings.DefaultProfile;
        weights.Clear();

        Vector3 view = ViewPosition();

        if (!TryGetBiomeAt(view.x, view.z, out TerrainBiome here)) return false;

        biomeHere = here;
        AddWeight(here, 1f);

        for (int i = 0; i < RingPoints; i++)
        {
            float angle = i * Mathf.PI * 2f / RingPoints;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            if (TryGetBiomeAt(view.x + direction.x * settings.NearRing, view.z + direction.y * settings.NearRing, out TerrainBiome near))
            {
                AddWeight(near, settings.NearWeight / RingPoints);
            }

            if (TryGetBiomeAt(view.x + direction.x * settings.FarRing, view.z + direction.y * settings.FarRing, out TerrainBiome far))
            {
                AddWeight(far, settings.FarWeight / RingPoints);
            }
        }

        float total = 0f;
        foreach (float weight in weights.Values) total += weight;

        if (total <= 0f) return false;

        // Running weighted mean: each biome is blended in with its share of the weight seen so far
        float seen = 0f;
        bool first = true;

        foreach (KeyValuePair<TerrainBiome, float> entry in weights)
        {
            BiomeAtmosphereSettings.Profile biomeProfile = settings.Get(entry.Key);
            seen += entry.Value;

            profile = first ? biomeProfile : BiomeAtmosphereSettings.Profile.Lerp(profile, biomeProfile, entry.Value / seen);
            first = false;
        }

        return true;
    }

    private void AddWeight(TerrainBiome biome, float weight)
    {
        weights.TryGetValue(biome, out float sum);
        weights[biome] = sum + weight;
    }
}
