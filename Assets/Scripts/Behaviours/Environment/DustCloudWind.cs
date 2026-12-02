using UnityEngine;

// Clouds of dust carried by the wind: drives the particle systems under this object from the local wind of WeatherSystem
// at its position (WindAt: turned and scaled by the relief, rushing along a canyon, calm at the bottom of one across the
// wind), scaled by the sand of its biome (Density, set by DecorSpawner from WeatherSystem.SandDensity).
// The emitters turn to face the wind (their local -Z goes downwind), the clouds move with the air (world space
// velocity, so the clouds already in the air follow a change of wind), and they are only raised above a wind speed,
// more of them during a sand storm.
// Without WeatherSystem (test scene), the fallback wind below is used.
public class DustCloudWind : MonoBehaviour
{
    [Tooltip("Wind speed (m/s) below which no dust is raised")]
    [SerializeField] private float minWind = 5f;

    [Tooltip("Wind speed (m/s) at which the emission reaches its full rate")]
    [SerializeField] private float fullWind = 14f;

    [Tooltip("Shape of the rise between minWind and fullWind (1: S curve; 2: a few wisps in a moderate wind, dense only near fullWind)")]
    [SerializeField] private float windCurve = 2f;

    [Tooltip("Emission (clouds per second, per emitter) at full wind")]
    [SerializeField] private float rate = 10f;

    [Tooltip("Emission multiplier at the height of a sand storm (on top of the full wind rate)")]
    [SerializeField] private float stormRate = 3f;

    [Tooltip("Speed of the clouds as a share of the wind speed (min, max)")]
    [SerializeField] private Vector2 windShare = new Vector2(0.6f, 1.0f);

    [Tooltip("Rise of the clouds (m/s, min and max)")]
    [SerializeField] private Vector2 rise = new Vector2(0.1f, 0.6f);

    [Tooltip("Turn the emitters to face the wind")]
    [SerializeField] private bool faceWind = true;

    [Header("Rocks")]
    [Tooltip("The clouds stop on the rocks and fade out there instead of passing through them (particle collisions)")]
    [SerializeField] private bool collideWithRocks = true;
    [Tooltip("Layers the clouds stop on (the decor rocks are on Default; not the terrain, the clouds would die on every slope)")]
    [SerializeField] private LayerMask rockLayers = 1;
    [Tooltip("Part of the size of a cloud used for its collisions (the puffs are up to 40 m wide: their centre touches the rock)")]
    [SerializeField] private float collisionRadius = 0.08f;
    [Tooltip("Part of its life a cloud loses at each frame against a rock: it ages through the end of its fade (0.03: gone in about 30 frames)")]
    [SerializeField] private float lifetimeLoss = 0.03f;

    [Tooltip("Wind used without WeatherSystem: direction it blows toward (world, horizontal) and speed (m/s)")]
    [SerializeField] private Vector3 fallbackDirection = new Vector3(0f, 0f, -1f);
    [SerializeField] private float fallbackSpeed = 8f;

    private ParticleSystem[] systems;

    /// <summary>Sand of the biome of the cloud (multiplier of the emission, 1 = canyons and dunes).</summary>
    public float Density
    {
        get => density;
        set
        {
            if (Mathf.Approximately(density, value)) return;
            density = value;
            // set by DecorSpawner just after Instantiate: OnEnable already prewarmed with the old value
            if (isActiveAndEnabled) Restart();
        }
    }
    private float density = 1f;

    private void OnEnable()
    {
        systems = GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem system in systems)
        {
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            // Out of the view: not drawn (frustum culling) and not simulated either
            main.cullingMode = ParticleSystemCullingMode.Pause;

            // Against the rocks: stopped, then aged quickly so that they fade out (no pop of a killed puff). Medium
            // quality: the collision queries are cached in voxels, cheaper than a ray per particle per frame
            ParticleSystem.CollisionModule collision = system.collision;
            collision.enabled = collideWithRocks;
            if (!collideWithRocks) continue;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            collision.voxelSize = 2f;
            collision.collidesWith = rockLayers;
            collision.radiusScale = collisionRadius;
            collision.dampen = 1f;
            collision.bounce = 0f;
            collision.lifetimeLoss = lifetimeLoss;
            collision.enableDynamicColliders = false;
            collision.maxCollisionShapes = 64;
        }

        // Soft particles need the depth texture
        Camera camera = Camera.main;
        if (camera != null) camera.depthTextureMode |= DepthTextureMode.Depth;

        Restart();
    }

    // Starts the clouds again from the wind of now: the prefab prewarms its systems (an established cloud at once), and
    // Unity prewarmed them at the rate saved in the prefab, a full cloud even without wind (2026-12-02). Cleared, then
    // played again once the rate follows the wind and the sand of the biome: no wind, no cloud
    private void Restart()
    {
        Apply();
        if (systems == null) return;

        foreach (ParticleSystem system in systems)
        {
            if (system == null) continue;
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.prewarm = true;
            system.Play(true);
        }
    }

    private void Update()
    {
        Apply();
    }

    private Vector3 CurrentWind()
    {
        WeatherSystem weather = WeatherSystem.Instance;
        if (weather != null) return weather.WindAt(transform.position);

        Vector3 direction = new Vector3(fallbackDirection.x, 0f, fallbackDirection.z);
        return direction.sqrMagnitude > 0.0001f ? direction.normalized * fallbackSpeed : Vector3.zero;
    }

    public void Apply()
    {
        if (systems == null) return;

        Vector3 wind = CurrentWind();
        float speed = wind.magnitude;

        if (faceWind && speed > 0.01f)
        {
            // Local -Z downwind: the emitting rectangle stands across the wind
            transform.rotation = Quaternion.LookRotation(-wind / speed, Vector3.up);
        }

        float strength = Mathf.Pow(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(minWind, Mathf.Max(fullWind, minWind + 0.01f), speed)), Mathf.Max(windCurve, 0.01f));
        strength *= Density;
        WeatherSystem weather = WeatherSystem.Instance;
        if (weather != null) strength *= Mathf.Lerp(1f, stormRate, weather.StormIntensity);

        foreach (ParticleSystem system in systems)
        {
            if (system == null) continue;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate * strength;

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(wind.x * windShare.x, wind.x * windShare.y);
            velocity.y = new ParticleSystem.MinMaxCurve(rise.x, rise.y);
            velocity.z = new ParticleSystem.MinMaxCurve(wind.z * windShare.x, wind.z * windShare.y);
        }
    }
}
