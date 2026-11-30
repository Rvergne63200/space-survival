using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Atmosphere of each relief biome on a clear day: density and color of the dust haze, colors of the ambient light
/// (gradient sky / horizon / ground). Read by BiomeAtmosphere, which blends the profiles of the biomes around the camera;
/// the storms of the WeatherSystem go over it. A biome missing from the list uses the default profile.
/// </summary>
[CreateAssetMenu(menuName = "Environment/Biome Atmosphere")]
public class BiomeAtmosphereSettings : ScriptableObject
{
    [Serializable]
    public struct Profile
    {
        // Exponential squared fog: 0.002 is a light haze far away, 0.004 fades the walls of a canyon at 200 m
        public float fogDensity;
        public Color fogColor;
        // Ambient light of the day (dimmed at night and during the storms)
        public Color ambientSky;
        public Color ambientEquator;
        public Color ambientGround;

        public static Profile Lerp(Profile a, Profile b, float t)
        {
            return new Profile
            {
                fogDensity = Mathf.Lerp(a.fogDensity, b.fogDensity, t),
                fogColor = Color.Lerp(a.fogColor, b.fogColor, t),
                ambientSky = Color.Lerp(a.ambientSky, b.ambientSky, t),
                ambientEquator = Color.Lerp(a.ambientEquator, b.ambientEquator, t),
                ambientGround = Color.Lerp(a.ambientGround, b.ambientGround, t)
            };
        }
    }

    [Serializable]
    public struct BiomeProfile
    {
        public TerrainBiome biome;
        public Profile profile;
    }

    [SerializeField] private Profile _defaultProfile = new Profile
    {
        fogDensity = 0.002f,
        fogColor = new Color(0.79f, 0.6f, 0.45f),
        ambientSky = new Color(0.55f, 0.47f, 0.42f),
        ambientEquator = new Color(0.5f, 0.36f, 0.27f),
        ambientGround = new Color(0.38f, 0.22f, 0.13f)
    };

    [SerializeField] private List<BiomeProfile> _biomes = new List<BiomeProfile>();

    [Header("Blend")]
    // Distances (m) of the two rings of 8 points read around the camera, and the total weight of each ring against the
    // point under the camera (1)
    [SerializeField] private float _nearRing = 40f;
    [SerializeField] private float _farRing = 120f;
    [Range(0f, 3f)] [SerializeField] private float _nearWeight = 1f;
    [Range(0f, 3f)] [SerializeField] private float _farWeight = 0.6f;
    // Seconds to go most of the way to the atmosphere of a new place
    [SerializeField] private float _blendTime = 4f;

    public Profile DefaultProfile => _defaultProfile;
    public float NearRing => _nearRing;
    public float FarRing => _farRing;
    public float NearWeight => _nearWeight;
    public float FarWeight => _farWeight;
    public float BlendTime => _blendTime;

    public Profile Get(TerrainBiome biome)
    {
        foreach (BiomeProfile entry in _biomes)
        {
            if (entry.biome == biome) return entry.profile;
        }

        return _defaultProfile;
    }
}
