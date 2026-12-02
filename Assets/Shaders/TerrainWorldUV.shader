// Unity's built-in "Nature/Terrain/Standard" terrain shader, with the texture layers positioned from the world position
// (see TerrainWorldUVSplatmapCommon.cginc): the textures stay fixed in the world, so they match between the chunks.
Shader "Terrain/World UV Standard"
{
    Properties
    {
        // used in fallback on old cards & base map
        [HideInInspector] _MainTex ("BaseMap (RGB)", 2D) = "white" {}
        [HideInInspector] _Color ("Main Color", Color) = (1,1,1,1)
        [HideInInspector] _TerrainHolesTexture("Holes Map (RGB)", 2D) = "white" {}

        // Wind ripples on the sand (TerrainWorldUVSplatmapCommon.cginc, SandRipples); 0 = off
        _RippleStrength ("Ripple slope (0 = off)", Range(0, 1)) = 0
        _RippleWavelength ("Ripple wavelength (m)", Float) = 0.35
        _RippleAlbedo ("Ripple shading", Range(0, 0.3)) = 0.06
        _RippleHeight ("Ripple height, trough to crest (m)", Range(0, 0.3)) = 0.05
        _RippleShadow ("Ripple self-shadow darkening", Range(0, 1)) = 0.5
        _RippleSoftness ("Ripple softness (0 sharp streaks, 1 soft waves)", Range(0, 1)) = 0
        _RippleWind ("Wind direction (x, z)", Vector) = (1, 0.3, 0, 0)
        _RippleLayers ("Ripples per layer (also grain, glints, patches)", Vector) = (1, 1, 0, 0)
        [HideInInspector] _RippleMask ("Ripple mask by biome (set by code on the generated chunks)", 2D) = "white" {}
        [HideInInspector] _RippleMaskRect ("Ripple mask rectangle (set by code)", Vector) = (0, 0, 0, 0)

        // Details of the sand (SandDetails); 0 = off
        _SandGrain ("Sand grain", Range(0, 2)) = 0
        _SandDetail ("Sand grain texture (grey 0.5 = neutral)", 2D) = "grey" {}
        [Normal] _SandDetailNormal ("Sand grain normal", 2D) = "bump" {}
        _SandDetailTile ("Sand grain tile size (m)", Float) = 0.25
        _SandSparkle ("Sand glints", Range(0, 2)) = 0
        _SandMacro ("Sand colour patches", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Geometry-100"
            "RenderType" = "Opaque"
            "TerrainCompatible" = "True"
        }

        CGPROGRAM
        #pragma surface surf Standard vertex:SplatmapVert finalcolor:SplatmapFinalColor finalgbuffer:SplatmapFinalGBuffer addshadow fullforwardshadows
        #pragma instancing_options assumeuniformscaling nomatrices nolightprobe nolightmap forwardadd
        #pragma multi_compile_fog // needed because finalcolor oppresses fog code generation.
        #pragma target 3.0
        #include "UnityPBSLighting.cginc"

        #pragma multi_compile_local_fragment __ _ALPHATEST_ON
        #pragma multi_compile_local __ _NORMALMAP

        #define TERRAIN_STANDARD_SHADER
        #define TERRAIN_INSTANCED_PERPIXEL_NORMAL
        #define TERRAIN_SURFACE_OUTPUT SurfaceOutputStandard
        #include "TerrainWorldUVSplatmapCommon.cginc"

        half _Metallic0;
        half _Metallic1;
        half _Metallic2;
        half _Metallic3;

        half _Smoothness0;
        half _Smoothness1;
        half _Smoothness2;
        half _Smoothness3;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            half4 splat_control;
            half weight;
            fixed4 mixedDiffuse;
            half4 defaultSmoothness = half4(_Smoothness0, _Smoothness1, _Smoothness2, _Smoothness3);
            SplatmapMix(IN, defaultSmoothness, splat_control, weight, mixedDiffuse, o.Normal);
            o.Albedo = mixedDiffuse.rgb;
            o.Alpha = weight;
            o.Smoothness = mixedDiffuse.a;
            o.Metallic = dot(splat_control, half4(_Metallic0, _Metallic1, _Metallic2, _Metallic3));
        }
        ENDCG
    }

    // Layers 5 and more, and distant terrain (base map, beyond the terrain's Base Map Distance)
    Dependency "AddPassShader"    = "Hidden/Terrain/World UV Standard AddPass"
    Dependency "BaseMapShader"    = "Hidden/TerrainEngine/Splatmap/Standard-Base"
    Dependency "BaseMapGenShader" = "Hidden/TerrainEngine/Splatmap/Standard-BaseGen"

    Fallback "Nature/Terrain/Diffuse"
}
