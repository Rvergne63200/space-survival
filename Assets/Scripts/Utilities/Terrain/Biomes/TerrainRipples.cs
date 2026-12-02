using System;
using UnityEngine;

[Serializable]
public class RipplesSettings
{
    [Tooltip("Strength of the wind ripples on the flat ground of the canyons (floor, bench), 0 to 1")]
    [SerializeField] private float _canyon = 1f;
    [Tooltip("Strength of the wind ripples on the dunes, 0 to 1 (kept low until the dunes are worked on)")]
    [SerializeField] private float _dunes = 0.2f;
    [Tooltip("Slope where the ripples start to fade, degrees")]
    [SerializeField] private float _fadeFrom = 8f;
    [Tooltip("Slope where there are no ripples any more, degrees")]
    [SerializeField] private float _fadeTo = 18f;
    [Tooltip("Mask texels per side of a chunk")]
    [SerializeField] private int _resolution = 33;

    // Soft waves since 2026-12-02 (thin hard lines before), without their own shadow (computed near the camera only, it moved with the view): wavelength 0.55, height 0.04, albedo 0.04, shadow 0.35, sharp profile (TerrainWorldUV_SandTest)
    [Header("Look (overrides the terrain material on the generated chunks)")]
    [Tooltip("Slope of the ripples (0 = no ripples anywhere)")]
    [SerializeField] private float _strength = 1f;
    [Tooltip("Distance between two crests, metres")]
    [SerializeField] private float _wavelength = 1f;
    [Tooltip("Height of a ripple from trough to crest, metres")]
    [SerializeField] private float _height = 0.06f;
    [Tooltip("Darkening of the troughs and lee sides")]
    [SerializeField] private float _albedo = 0.05f;
    [Tooltip("Shape of a ripple: 0 = sharp streaks (thin crest, steep lee side), 1 = soft waves (rounded, smooth gradients)")]
    [SerializeField] private float _softness = 1f;
    [Tooltip("Darkening of the ripples' own shadows")]
    [SerializeField] private float _shadow = 0f;

    public float Canyon => _canyon;
    public float Dunes => _dunes;
    public float FadeFrom => _fadeFrom;
    public float FadeTo => Mathf.Max(_fadeFrom + 0.1f, _fadeTo);
    public int Resolution => Mathf.Clamp(_resolution, 2, 256);
    public float Strength => _strength;
    public float Wavelength => _wavelength;
    public float Height => _height;
    public float Albedo => _albedo;
    public float Shadow => _shadow;
    public float Softness => _softness;
}

/// <summary>
/// Where the wind ripples of the terrain shader are, by biome (2026-12-01: the flat ground of the canyons, a little on
/// the dunes, nowhere else). The mask is computed from the generated relief (pure, thread-safe), then given to the
/// terrain of the chunk in a property block, with the look of the ripples: the terrain material is not changed.
/// </summary>
public static class TerrainRipples
{
    private static readonly int ID_MASK = Shader.PropertyToID("_RippleMask");
    private static readonly int ID_RECT = Shader.PropertyToID("_RippleMaskRect");
    private static readonly int ID_STRENGTH = Shader.PropertyToID("_RippleStrength");
    private static readonly int ID_WAVELENGTH = Shader.PropertyToID("_RippleWavelength");
    private static readonly int ID_HEIGHT = Shader.PropertyToID("_RippleHeight");
    private static readonly int ID_ALBEDO = Shader.PropertyToID("_RippleAlbedo");
    private static readonly int ID_SHADOW = Shader.PropertyToID("_RippleShadow");
    private static readonly int ID_SOFTNESS = Shader.PropertyToID("_RippleSoftness");
    private static readonly int ID_LAYERS = Shader.PropertyToID("_RippleLayers");
    private static readonly int ID_WIND = Shader.PropertyToID("_RippleWind");

    /// <summary>Mask (res × res, row by row from the south-west corner) of the chunk whose south-west corner is at origin.</summary>
    public static float[] Generate(TerrainShape shape, RipplesSettings s, Vector2 origin, float size)
    {
        int res = s.Resolution;
        float step = size / (res - 1);
        var mask = new float[res * res];
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float wx = origin.x + x * step, wz = origin.y + y * step;
                TerrainPoint p = shape.SampleRelief(wx, wz);
                float gx = (shape.SampleRelief(wx + 1f, wz).height - shape.SampleRelief(wx - 1f, wz).height) * 0.5f;
                float gz = (shape.SampleRelief(wx, wz + 1f).height - shape.SampleRelief(wx, wz - 1f).height) * 0.5f;
                float slope = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;

                float amount;
                switch (shape.Biomes.Classify(p, slope))
                {
                    case TerrainBiome.Canyon: amount = s.Canyon; break;
                    case TerrainBiome.Dunes: amount = s.Dunes; break;
                    default: amount = 0f; break;
                }
                mask[y * res + x] = amount * (1f - Mathf.Clamp01((slope - s.FadeFrom) / (s.FadeTo - s.FadeFrom)));
            }
        }
        return mask;
    }

    /// <summary>Gives the mask and the look of the ripples to the terrain (main thread). Returns the texture (to destroy with the chunk).</summary>
    /// <param name="wind">Direction (world x, z) the prevailing wind of the world blows toward: the crests stand across it. The
    /// same on every chunk (a direction that changes over the ground broke the ripples into patches, 2026-12-02)</param>
    public static Texture2D Apply(Terrain terrain, RipplesSettings s, float[] mask, Vector2 origin, float size, Vector2 wind)
    {
        int res = s.Resolution;
        var texture = new Texture2D(res, res, TextureFormat.R8, false, true)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            name = "RippleMask",
        };
        var pixels = new Color32[res * res];
        for (int i = 0; i < pixels.Length; i++)
        {
            byte v = (byte)Mathf.RoundToInt(Mathf.Clamp01(mask[i]) * 255f);
            pixels[i] = new Color32(v, v, v, 255);
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);

        var block = new MaterialPropertyBlock();
        terrain.GetSplatMaterialPropertyBlock(block);
        block.SetTexture(ID_MASK, texture);
        block.SetVector(ID_RECT, new Vector4(origin.x, origin.y, 1f / size, res));
        block.SetFloat(ID_STRENGTH, s.Strength);
        block.SetFloat(ID_WAVELENGTH, s.Wavelength);
        block.SetFloat(ID_HEIGHT, s.Height);
        block.SetFloat(ID_ALBEDO, s.Albedo);
        block.SetFloat(ID_SHADOW, s.Shadow);
        block.SetFloat(ID_SOFTNESS, s.Softness);
        // every ground layer: the mask decides (the steep rock layer is faded by the slope)
        block.SetVector(ID_LAYERS, Vector4.one);
        block.SetVector(ID_WIND, new Vector4(wind.x, wind.y, 0f, 0f));
        terrain.SetSplatMaterialPropertyBlock(block);
        return texture;
    }
}
