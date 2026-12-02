// Shader of the rocks and cliff pieces: the baked texture of each model is kept as a base, and three world space layers are
// added on top so neighbor rocks read as one landscape whatever their scale and rotation:
// - a high frequency detail texture projected on the 3 world axes (same density in px/m on a small rock and on a x4 cliff),
// - horizontal strata computed from the height of the pixel, shared by every rock, irregular in thickness and tone,
// - a blend with the ground at the base: the colour of the terrain under the rock (sent by RockGroundBlend) and a dust gradient.
// The baked texture is softened on the scaled up models, where its texel density is low and its grooves do not match.
Shader "Nature/Rock World Blend"
{
    Properties
    {
        [Header(Baked texture of the model)]
        _Color ("Color", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo", 2D) = "white" {}
        [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Float) = 1
        _MetallicGlossMap ("Metallic (R) Smoothness (A)", 2D) = "black" {}
        _SmoothnessMin ("Smoothness where the map is 0", Range(0, 1)) = 0.04
        _Smoothness ("Smoothness where the map is 1", Range(0, 1)) = 0.14
        _BakedFadeScale ("Object scale where the baked texture is softened most", Float) = 4
        _BakedFade ("Softening of the baked texture at that scale", Range(0, 1)) = 0.6

        [Header(World detail texture)]
        _DetailAlbedoMap ("Detail Albedo (grey, 0.5 = neutral)", 2D) = "grey" {}
        [Normal] _DetailNormalMap ("Detail Normal", 2D) = "bump" {}
        _DetailTile ("Detail tile size (m)", Float) = 1.5
        _DetailTileLarge ("Second, larger detail tile size (m)", Float) = 5.3
        _DetailStrength ("Detail albedo strength (above 1: contrast boosted)", Range(0, 3)) = 1.5
        _DetailNormalScale ("Detail normal strength", Range(0, 3)) = 1.2

        [Header(Tafoni honeycomb weathering)]
        _TafoniHeight ("Tafoni height (R, 0 = bottom of a pit)", 2D) = "white" {}
        [Normal] _TafoniNormal ("Tafoni normal", 2D) = "bump" {}
        _TafoniTile ("Tafoni tile size (m)", Float) = 4
        _TafoniCoverage ("Share of the steep faces covered", Range(0, 1)) = 0.45
        _TafoniDarkness ("Colour at the bottom of the pits", Color) = (0.45, 0.33, 0.28, 1)
        _TafoniNormalScale ("Tafoni normal strength", Range(0, 3)) = 1.5
        _RimLight ("Lighter rims between the pits", Range(0, 0.5)) = 0.12
        _TafoniDepth ("Depth of the pits for the parallax (m)", Range(0, 1)) = 0.35
        _MicroTile ("Micro pits tile size (m)", Float) = 1.1
        _MicroPits ("Micro pits strength", Range(0, 1)) = 0.5
        _TopDustColor ("Colour of the dust on the faces turned up", Color) = (0.86, 0.62, 0.45, 1)
        _TopDust ("Dust on the faces turned up", Range(0, 1)) = 0.3

        [Header(Strata)]
        _StrataThickness ("Mean layer thickness (m)", Float) = 2.2
        _StrataWarp ("Vertical undulation of the layers (m)", Float) = 1.2
        _StrataStrength ("Brightness variation", Range(0, 0.5)) = 0.1
        _StrataTint ("Tint of some layers", Color) = (0.92, 0.78, 0.66, 1)
        _StrataTintStrength ("Tint strength", Range(0, 1)) = 0.35
        _StrataRelief ("Relief at the layer edges", Range(0, 1)) = 0.15

        [Header(Ground blend)]
        _BlendHeight ("Height of the dust gradient (m)", Float) = 2.5
        _BlendStrength ("Strength of the blend", Range(0, 1)) = 0.9
        _BlendNoise ("Irregularity of the blend edge", Range(0, 1)) = 0.5
        _DustSmoothness ("Smoothness of the dust", Range(0, 1)) = 0.03
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 300

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.5

        sampler2D _MainTex, _BumpMap, _MetallicGlossMap, _DetailAlbedoMap, _DetailNormalMap;
        fixed4 _Color;
        half _BumpScale, _SmoothnessMin, _Smoothness, _BakedFadeScale, _BakedFade;
        float _DetailTile, _DetailTileLarge;
        half _DetailStrength, _DetailNormalScale;
        float _StrataThickness, _StrataWarp;
        half _StrataStrength, _StrataTintStrength, _StrataRelief;
        fixed4 _StrataTint;
        float _BlendHeight;
        half _BlendStrength, _BlendNoise, _DustSmoothness;
        sampler2D _TafoniHeight, _TafoniNormal;
        float _TafoniTile;
        half _TafoniCoverage, _TafoniNormalScale, _RimLight;
        fixed4 _TafoniDarkness, _TopDustColor;
        half _TopDust;
        float _TafoniDepth, _MicroTile;
        half _MicroPits;

        // Terrain under the rocks, set globally by RockGroundBlend (_RockGroundParams.z = 0: no terrain, no ground blend)
        sampler2D _RockGroundHeight;                    // terrain heightmap (normalized)
        sampler2D _RockGroundControl;                   // splatmap of the 4 first layers
        sampler2D _RockGroundSplat0, _RockGroundSplat1, _RockGroundSplat2, _RockGroundSplat3;
        float4 _RockGroundST0, _RockGroundST1, _RockGroundST2, _RockGroundST3;    // xy: tiles per meter, zw: offset
        float4 _RockGroundRect;                         // terrain corner (x, z) and size (x, z)
        float4 _RockGroundParams;                       // terrain corner y, heightmap value to meters, enabled

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float objectScale;
            float3 frameNormal;     // world space frame of the surface (tangent space <-> world space)
            float3 frameTangent;
            float3 frameBitangent;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.frameNormal = UnityObjectToWorldNormal(v.normal);
            o.frameTangent = UnityObjectToWorldDir(v.tangent.xyz);
            o.frameBitangent = cross(o.frameNormal, o.frameTangent) * v.tangent.w * unity_WorldTransformParams.w;
            // Mean scale of the object (1 when statically batched: no softening then)
            float3x3 m = (float3x3)unity_ObjectToWorld;
            o.objectScale = (length(m._m00_m10_m20) + length(m._m01_m11_m21) + length(m._m02_m12_m22)) / 3.0;
        }

        // --- Noise -------------------------------------------------------------------------------------------------------

        float Hash1(float n) { return frac(sin(n * 12.9898) * 43758.5453); }
        float Hash2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

        // Smooth 1D value noise in [0, 1]
        float Noise1(float x)
        {
            float i = floor(x), f = frac(x);
            return lerp(Hash1(i), Hash1(i + 1.0), f * f * (3.0 - 2.0 * f));
        }

        // Smooth 2D value noise in [0, 1]
        float Noise2(float2 p)
        {
            float2 i = floor(p), f = frac(p);
            float2 u = f * f * (3.0 - 2.0 * f);
            return lerp(lerp(Hash2(i), Hash2(i + float2(1, 0)), u.x), lerp(Hash2(i + float2(0, 1)), Hash2(i + float2(1, 1)), u.x), u.y);
        }

        // Smooth 3D value noise in [0, 1]
        float Hash3(float3 p) { return frac(sin(dot(p, float3(127.1, 311.7, 74.7))) * 43758.5453); }
        float Noise3(float3 p)
        {
            float3 i = floor(p), f = frac(p);
            float3 u = f * f * (3.0 - 2.0 * f);
            float a = lerp(Hash3(i), Hash3(i + float3(1, 0, 0)), u.x);
            float b = lerp(Hash3(i + float3(0, 1, 0)), Hash3(i + float3(1, 1, 0)), u.x);
            float c = lerp(Hash3(i + float3(0, 0, 1)), Hash3(i + float3(1, 0, 1)), u.x);
            float d = lerp(Hash3(i + float3(0, 1, 1)), Hash3(i + float3(1, 1, 1)), u.x);
            return lerp(lerp(a, b, u.y), lerp(c, d, u.y), u.z);
        }

        // --- Strata ------------------------------------------------------------------------------------------------------

        // Layers along the warped height t (in mean layer thicknesses): each layer has its own tone (x) and tint amount (y),
        // with soft edges. The layer index is warped by a slow noise, so the thicknesses vary from about 0.3 to 2 times the mean.
        float2 StrataLayer(float t)
        {
            t += Noise1(t * 0.31 + 7.0) * 2.2;
            float i = floor(t), f = frac(t);
            float e = smoothstep(0.3, 0.7, f);
            float tone = lerp(Hash1(i), Hash1(i + 1.0), e);
            float tint = lerp(Hash1(i + 57.0), Hash1(i + 58.0), e);
            tint = smoothstep(0.55, 0.95, tint);    // only some layers are tinted
            return float2(tone, tint);
        }

        // --- Triplanar detail --------------------------------------------------------------------------------------------

        // Weights of the projections on the planes ZY, XZ and XY from the surface normal
        float3 TriplanarWeights(float3 n)
        {
            float3 w = pow(abs(n), 4.0);
            return w / max(w.x + w.y + w.z, 1e-5);
        }

        half3 TriplanarAlbedo(sampler2D tex, float3 p, float3 w, float tile)
        {
            p /= tile;
            return tex2D(tex, p.zy).rgb * w.x + tex2D(tex, p.xz).rgb * w.y + tex2D(tex, p.xy).rgb * w.z;
        }

        // World space perturbation of the normal: each projection bends it along its own uv axes
        float3 TriplanarNormal(sampler2D tex, float3 p, float3 w, float tile)
        {
            p /= tile;
            float3 nx = UnpackNormal(tex2D(tex, p.zy));
            float3 ny = UnpackNormal(tex2D(tex, p.xz));
            float3 nz = UnpackNormal(tex2D(tex, p.xy));
            return w.x * float3(0, nx.y, nx.x) + w.y * float3(ny.x, 0, ny.y) + w.z * float3(nz.x, nz.y, 0);
        }

        // --- Ground ------------------------------------------------------------------------------------------------------

        // Colour of the terrain at (x, z): its 4 first layers mixed by the splatmap. lod: mip bias of the layers (high = their
        // average colour, used higher on the rock where the projection from above would stretch them)
        // coverage: weight of these 4 layers under the point (0 on a ground left out, the bare rock of the steep walls)
        half3 GroundColor(float2 uv, float2 xz, float lod, out half coverage)
        {
            half4 c = tex2Dlod(_RockGroundControl, float4(uv, 0, 0));
            coverage = saturate(dot(c, 1.0));
            // world position, like the terrain shader Terrain/World UV Standard (the layers match between the chunks)
            float2 local = xz;
            half3 col = c.r * tex2Dlod(_RockGroundSplat0, float4(local * _RockGroundST0.xy + _RockGroundST0.zw, 0, lod)).rgb
                      + c.g * tex2Dlod(_RockGroundSplat1, float4(local * _RockGroundST1.xy + _RockGroundST1.zw, 0, lod)).rgb
                      + c.b * tex2Dlod(_RockGroundSplat2, float4(local * _RockGroundST2.xy + _RockGroundST2.zw, 0, lod)).rgb
                      + c.a * tex2Dlod(_RockGroundSplat3, float4(local * _RockGroundST3.xy + _RockGroundST3.zw, 0, lod)).rgb;
            return col / max(dot(c, 1.0), 1e-3);
        }

        float3 SafeNormalize(float3 v) { return v * rsqrt(max(dot(v, v), 1e-8)); }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float3 p = IN.worldPos;
            float3 geomNormal = SafeNormalize(IN.frameNormal);
            float3 tangent = SafeNormalize(IN.frameTangent);
            float3 bitangent = SafeNormalize(IN.frameBitangent);

            // Baked texture, softened toward its local average on the scaled up models
            half fade = _BakedFade * saturate((IN.objectScale - 1.0) / max(_BakedFadeScale - 1.0, 0.01));
            half3 baked = tex2D(_MainTex, IN.uv_MainTex).rgb;
            half3 bakedAverage = tex2Dbias(_MainTex, float4(IN.uv_MainTex, 0, 6)).rgb;
            half3 albedo = lerp(baked, bakedAverage, fade) * _Color.rgb;
            float3 bakedNormal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale * (1.0 - fade));
            float3 normal = bakedNormal.x * tangent + bakedNormal.y * bitangent + bakedNormal.z * geomNormal;
            half4 metallicGloss = tex2D(_MetallicGlossMap, IN.uv_MainTex);

            // World detail at two scales (grey 0.5 = neutral, x2 in gamma space like the Standard detail: unity_ColorSpaceDouble)
            float3 w = TriplanarWeights(geomNormal);
            half3 detail = TriplanarAlbedo(_DetailAlbedoMap, p, w, _DetailTile) * unity_ColorSpaceDouble.rgb;
            half3 detailLarge = TriplanarAlbedo(_DetailAlbedoMap, p + 17.3, w, _DetailTileLarge) * unity_ColorSpaceDouble.rgb;
            albedo *= max(1.0 + (detail * lerp(1.0, detailLarge, 0.5) - 1.0) * _DetailStrength, 0.0);

            // Costly details only where they can be seen (distance to the camera): normals of the detail, parallax and
            // micro pits stop farther than a few tens of metres, where they would cover less than a pixel
            float camDist = distance(_WorldSpaceCameraPos, p);
            float detailNear = 1.0 - smoothstep(60.0, 90.0, camDist);
            float parallaxNear = 1.0 - smoothstep(30.0, 45.0, camDist);
            float microNear = 1.0 - smoothstep(25.0, 40.0, camDist);
            [branch] if (detailNear > 0.01)
                normal += (TriplanarNormal(_DetailNormalMap, p, w, _DetailTile) + 0.5 * TriplanarNormal(_DetailNormalMap, p + 17.3, w, _DetailTileLarge)) * _DetailNormalScale * detailNear;

            // Tafoni: honeycomb pits of wind erosion, in patches (3D noise) on the steep and overhanging faces. The bottom of the
            // pits is darker (cavity), the thin walls between them a bit lighter.
            float faceSteep = saturate(1.35 - geomNormal.y * 1.3);     // full on walls and overhangs, fading out on the tops
            float patches = Noise3(p / 9.0) * 0.7 + Noise3(p / 3.1 + 11.0) * 0.3;
            float tafoniMask = smoothstep(1.0 - _TafoniCoverage - 0.12, 1.0 - _TafoniCoverage + 0.12, patches) * faceSteep;
            [branch] if (tafoniMask > 0.01)
            {
                // Parallax: each projection is shifted along the view ray by the depth of the pit, so the pits look hollow and
                // their far walls hide their bottom at grazing angles
                float3 V = SafeNormalize(_WorldSpaceCameraPos - p);
                float3 tp = p / _TafoniTile;
                float depth = _TafoniDepth / _TafoniTile * tafoniMask * parallaxNear;
                float2 ux = tp.zy, uy = tp.xz, uz = tp.xy;
                [branch] if (parallaxNear > 0.01)
                {
                    ux -= V.zy * (1.0 - tex2D(_TafoniHeight, ux).r) * depth / max(abs(V.x), 0.3);
                    uy -= V.xz * (1.0 - tex2D(_TafoniHeight, uy).r) * depth / max(abs(V.y), 0.3);
                    uz -= V.xy * (1.0 - tex2D(_TafoniHeight, uz).r) * depth / max(abs(V.z), 0.3);
                }
                float height = tex2D(_TafoniHeight, ux).r * w.x + tex2D(_TafoniHeight, uy).r * w.y + tex2D(_TafoniHeight, uz).r * w.z;
                float cavity = (1.0 - height) * tafoniMask;
                albedo *= lerp(1.0, _TafoniDarkness.rgb, cavity);
                albedo *= 1.0 + _RimLight * tafoniMask * smoothstep(0.85, 1.0, height);
                float3 nx = UnpackNormal(tex2D(_TafoniNormal, ux)), ny = UnpackNormal(tex2D(_TafoniNormal, uy)), nz = UnpackNormal(tex2D(_TafoniNormal, uz));
                normal += (w.x * float3(0, nx.y, nx.x) + w.y * float3(ny.x, 0, ny.y) + w.z * float3(nz.x, nz.y, 0)) * _TafoniNormalScale * tafoniMask;
            }

            // Micro pits everywhere on the rock (same texture, much smaller), lighter on the faces turned up; near only
            float microMask = _MicroPits * lerp(0.4, 1.0, faceSteep) * microNear;
            [branch] if (microMask > 0.01)
            {
                float3 mp = p / _MicroTile + 5.7;
                float microHeight = tex2D(_TafoniHeight, mp.zy).r * w.x + tex2D(_TafoniHeight, mp.xz).r * w.y + tex2D(_TafoniHeight, mp.xy).r * w.z;
                albedo *= lerp(1.0, _TafoniDarkness.rgb, (1.0 - microHeight) * microMask * 0.6);
                normal += TriplanarNormal(_TafoniNormal, p + 5.7 * _MicroTile, w, _MicroTile) * microMask;
            }

            // Strata: the height is undulated by a slow noise (layers that dip and bend), their contrast fades in and out along
            // the cliffs, and the edges carry a slight relief (the normal leans where the tone changes with the height)
            float warp = (Noise2(p.xz / 80.0) - 0.5) * 2.0 * _StrataWarp + (Noise2(p.xz / 11.0) - 0.5) * 0.5;
            float t = (p.y + warp) / max(_StrataThickness, 0.1);
            float2 layer = StrataLayer(t);
            float presence = lerp(0.35, 1.0, Noise2(p.xz / 70.0 + 3.1));
            albedo *= 1.0 + (layer.x - 0.5) * 2.0 * _StrataStrength * presence;
            albedo = lerp(albedo, albedo * _StrataTint.rgb, layer.y * _StrataTintStrength * presence);
            float slope = (StrataLayer(t + 0.04).x - StrataLayer(t - 0.04).x) / 0.08;
            float3 up = float3(0, 1, 0) - geomNormal * geomNormal.y;      // up, along the surface
            normal += up * (-slope * _StrataRelief * 0.15 * presence);

            // Fine dust on the ledges and tops (faces turned up, with the relief of the detail): lighter, bleached rock
            float upFacing = smoothstep(0.45, 0.9, SafeNormalize(normal).y);
            albedo = lerp(albedo, _TopDustColor.rgb * lerp(0.8, 1.1, Noise3(p * 0.7)), upFacing * _TopDust);

            half smoothness = lerp(_SmoothnessMin, _Smoothness, metallicGloss.a);

            // Ground blend: from the height above the terrain under the pixel
            [branch] if (_RockGroundParams.z > 0.5)
            {
                float2 uv = (p.xz - _RockGroundRect.xy) / _RockGroundRect.zw;
                // A rock crossing the edge of its chunk (generated world) takes the heights of the edge a few metres
                // beyond it only, faded out: up to half a chunk away, the edge of a plateau could stand far above the real
                // ground, and a whole face of a canyon pan took the colour of the ground, cut by the straight edges of the
                // chunk (2026-12-02)
                float2 outside = max(-uv, uv - 1.0) * _RockGroundRect.zw;       // metres beyond the chunk, per axis
                float edgeFade = 1.0 - saturate(max(outside.x, outside.y) / 4.0);
                if (edgeFade > 0.0)
                {
                    uv = saturate(uv);
                    float groundY = _RockGroundParams.x + tex2Dlod(_RockGroundHeight, float4(uv, 0, 0)).r * _RockGroundParams.y;
                    float h = (p.y - groundY) / max(_BlendHeight, 0.01);
                    float edge = (Noise2(p.xz * 0.9 + p.y * 0.7) - 0.5) * _BlendNoise + (Noise2(p.xz * 0.15) - 0.5) * _BlendNoise;
                    float blend = saturate(1.0 - h + edge);
                    blend = blend * blend * (3.0 - 2.0 * blend);
                    blend *= lerp(0.7, 1.0, saturate(geomNormal.y + 0.5));     // dust holds better on the faces turned up
                    blend *= _BlendStrength * edgeFade;
                    half coverage;
                    half3 ground = GroundColor(uv, p.xz, saturate(h) * 6.0, coverage);
                    // no colour to take where the ground is a layer left out (its normalised mix was near black)
                    blend *= saturate(coverage * 2.0);
                    albedo = lerp(albedo, ground, blend);
                    normal = lerp(normal, geomNormal, blend * 0.6);
                    smoothness = lerp(smoothness, _DustSmoothness, blend);
                }
            }

            o.Albedo = albedo;
            // Back to tangent space for the surface shader
            normal = SafeNormalize(normal);
            o.Normal = SafeNormalize(float3(dot(normal, tangent), dot(normal, bitangent), dot(normal, geomNormal)));
            o.Metallic = metallicGloss.r;
            o.Smoothness = smoothness;
            o.Alpha = 1;
        }
        ENDCG
    }

    Fallback "Standard"
}
