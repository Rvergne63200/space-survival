// Clouds of dust carried by the wind (particles). Lit like a volume: each billboard gets a round normal from its
// centre (custom vertex streams Center and Size of the particle renderer), so the side turned to the sun is lighter
// and the other side takes the ambient light (sky / ground) ; a glow when looking toward the sun through the dust
// (forward scattering). Soft against the geometry (depth texture), faded near the camera, fogged. Far away every cloud
// takes the same colour and light, so that the changes of drawing order between overlapping clouds do not flicker.
Shader "Custom/SoftDust"
{
    Properties
    {
        _MainTex ("Texture (alpha = densité, planche 2x2)", 2D) = "white" {}
        _TintColor ("Couleur", Color) = (1,1,1,1)
        _Fade ("Distance de fondu avec le décor (m)", Float) = 3.0
        _NearFadeStart ("Fondu près de la caméra : début (m)", Float) = 1.0
        _NearFadeEnd ("Fondu près de la caméra : fin (m)", Float) = 8.0
        _Wrap ("Éclairage enveloppé (0 = dur, 1 = doux)", Range(0, 1)) = 0.6
        _Ambient ("Part de la lumière ambiante", Range(0, 2)) = 1.0
        _Scatter ("Lueur à contre-jour", Range(0, 2)) = 0.6
        _Roundness ("Volume apparent", Range(0, 1)) = 0.7
        _FarStart ("Uniformisation au loin : début (m)", Float) = 6.0
        _FarEnd ("Uniformisation au loin : fin (m)", Float) = 35.0
        _FarColor ("Couleur des nuages au loin", Color) = (0.72, 0.48, 0.27, 1)
        _HeightRange ("Au loin : force du dégradé selon la hauteur du regard", Float) = 4.0
        _HeightShade ("Au loin : teinte au pied (1 = pas de dégradé)", Range(0.3, 1)) = 0.7
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _TintColor;
            float _Fade, _NearFadeStart, _NearFadeEnd;
            half _Wrap, _Ambient, _Scatter, _Roundness;
            float _FarStart, _FarEnd;
            fixed4 _FarColor;
            float _HeightRange;
            half _HeightShade;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

            // Vertex streams of the particle renderer: Position, Color, UV, Center, SizeX
            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float4 uvCenter : TEXCOORD0;    // xy: uv, zw: centre.xy
                float2 centerSize : TEXCOORD1;  // x: centre.z, y: size
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 projPos : TEXCOORD1;
                fixed4 color : COLOR;
                float3 worldPos : TEXCOORD2;
                float4 centerSize : TEXCOORD3;  // xyz: centre (world), w: size
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uvCenter.xy, _MainTex);
                o.projPos = ComputeScreenPos(o.pos);
                COMPUTE_EYEDEPTH(o.projPos.z);
                o.color = v.color;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.centerSize = float4(mul(unity_ObjectToWorld, float4(v.uvCenter.zw, v.centerSize.x, 1)).xyz, max(v.centerSize.y, 0.001));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);

                // Soft against the decor, faded when the camera is inside or very close
                float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
                float fade = saturate((sceneZ - i.projPos.z) / max(_Fade, 0.0001));
                fade *= saturate((i.projPos.z - _NearFadeStart) / max(_NearFadeEnd - _NearFadeStart, 0.0001));

                // Round normal: from the centre of the particle toward the pixel, bent toward the camera
                float3 toCamera = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 offset = (i.worldPos - i.centerSize.xyz) / (i.centerSize.w * 0.5);
                float3 n = normalize(offset * _Roundness + toCamera * (1.0 - _Roundness * 0.5));

                // Far away the clouds overlap by dozens and their drawing order changes from frame to frame: they all
                // take the same colour and the same light there, so the order no longer shows (no flicker)
                float far = smoothstep(_FarStart, _FarEnd, i.projPos.z);
                n = normalize(lerp(n, float3(0, 1, 0), far));
                // Their relief then comes from the direction of the view (lighter higher up, darker toward the ground):
                // exactly the same for every cloud seen through a pixel, so it does not depend on the order either
                float height = saturate(0.5 - toCamera.y * _HeightRange);
                i.color.rgb = lerp(i.color.rgb, _FarColor.rgb * lerp(_HeightShade, 1.0 + (1.0 - _HeightShade) * 0.5, height), far);

                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float diffuse = saturate((dot(n, L) + _Wrap) / (1.0 + _Wrap));
                float scatter = pow(saturate(dot(-toCamera, L)), 6.0) * _Scatter;
                float3 light = _LightColor0.rgb * (diffuse + scatter) + ShadeSH9(float4(n, 1)) * _Ambient;

                fixed4 col;
                col.rgb = tex.rgb * _TintColor.rgb * i.color.rgb * light;
                col.a = tex.a * _TintColor.a * i.color.a * fade;

                // Fog: far away, every cloud of a pixel gets the fog of the decor behind it (not of its own depth), else
                // clouds at different depths get different colours and the drawing order shows again
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                    float fogDepth = lerp(i.projPos.z, sceneZ, far);
                    UNITY_CALC_FOG_FACTOR_RAW(fogDepth);
                    col.rgb = lerp(unity_FogColor.rgb, col.rgb, saturate(unityFogFactor));
                #endif
                return col;
            }
            ENDCG
        }
    }
}
