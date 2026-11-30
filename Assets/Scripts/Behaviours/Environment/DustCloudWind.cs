using UnityEngine;

// Clouds of dust carried by the wind: drives the particle systems under this object from the wind of WeatherSystem.
// The emitters turn to face the wind (their local -Z goes downwind), the clouds move with the air (world space
// velocity, so the clouds already in the air follow a change of wind), and they are only raised above a wind speed,
// more of them during a sand storm.
// Without WeatherSystem (test scene), the fallback wind below is used.
public class DustCloudWind : MonoBehaviour
{
    [Tooltip("Wind speed (m/s) below which no dust is raised")]
    [SerializeField] private float minWind = 3f;

    [Tooltip("Wind speed (m/s) at which the emission reaches its full rate")]
    [SerializeField] private float fullWind = 12f;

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

    [Tooltip("Wind used without WeatherSystem: direction it blows toward (world, horizontal) and speed (m/s)")]
    [SerializeField] private Vector3 fallbackDirection = new Vector3(0f, 0f, -1f);
    [SerializeField] private float fallbackSpeed = 8f;

    private ParticleSystem[] systems;

    private void OnEnable()
    {
        systems = GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem system in systems)
        {
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            // Out of the view: not drawn (frustum culling) and not simulated either
            main.cullingMode = ParticleSystemCullingMode.Pause;
        }

        // Soft particles need the depth texture
        Camera camera = Camera.main;
        if (camera != null) camera.depthTextureMode |= DepthTextureMode.Depth;

        Apply();
    }

    private void Update()
    {
        Apply();
    }

    private Vector3 CurrentWind()
    {
        WeatherSystem weather = WeatherSystem.Instance;
        if (weather != null) return weather.WindVelocity;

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

        float strength = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(minWind, Mathf.Max(fullWind, minWind + 0.01f), speed));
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
