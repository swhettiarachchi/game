// Gloves and sleeves of the player: the soldier's own pictures, sharp cloth close to the eye, baked shade, and the same cheap light on every graphics level.
Shader "SilentRadar/Hands"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("Colour", 2D) = "white" {}
        [NoScaleOffset] _BumpMap ("Relief", 2D) = "bump" {}
        [NoScaleOffset] _Cloth ("Cloth", 2D) = "grey" {}
        [NoScaleOffset] _ClothNormal ("Cloth relief", 2D) = "bump" {}
        _ClothTiling ("Cloth repeats per metre", Float) = 4
        _Tint ("Tint", Color) = (1,1,1,1)
        _Smoothness ("Smoothness", Range(0,1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SurfaceLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            float _ClothTiling;
            half _Smoothness;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_Cloth); SAMPLER(sampler_Cloth);
            TEXTURE2D(_ClothNormal); SAMPLER(sampler_ClothNormal);

            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; half4 colour : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float2 uv : TEXCOORD2; float3 local : TEXCOORD3; float3 localNormal : TEXCOORD4; half shade : TEXCOORD5; };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.position.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normal);
                o.uv = i.uv; o.local = i.position.xyz; o.localNormal = i.normal; o.shade = i.colour.a;
                return o;
            }

            // The tangent frame comes from the picture itself, so the mesh needs no tangents
            half3 Bent(float3 p, float3 n, float2 uv, half3 bump)
            {
                float3 dpx = ddx(p), dpy = ddy(p);
                float2 dux = ddx(uv), duy = ddy(uv);
                float3 a = cross(dpy, n), b = cross(n, dpx);
                float3 t = a * dux.x + b * duy.x, s = a * dux.y + b * duy.y;
                float size = max(dot(t, t), dot(s, s));
                if (size < 1e-20) return n;
                float k = rsqrt(size);
                return normalize(t * k * bump.x + s * k * bump.y + n * bump.z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS), side = abs(normalize(i.localNormal));
                half3 albedo = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, -0.7).rgb * _Tint.rgb;
                half3 bump = UnpackNormal(SAMPLE_TEXTURE2D_BIAS(_BumpMap, sampler_BumpMap, i.uv, -0.7));
                bump.xy *= 1.25;
                bool alongX = side.x > side.y && side.x > side.z, alongY = !alongX && side.y > side.z;
                float2 flat = (alongX ? i.local.zy : alongY ? i.local.xz : i.local.xy) * _ClothTiling;
                float2 dx = ddx(flat), dy = ddy(flat);
                half cloth = SAMPLE_TEXTURE2D_GRAD(_Cloth, sampler_Cloth, flat, dx, dy).g;
                half2 weave = SAMPLE_TEXTURE2D_GRAD(_ClothNormal, sampler_ClothNormal, flat, dx, dy).rg * 2 - 1;
                n = Bent(i.positionWS, n, i.uv, bump);
                half3 fine = alongX ? half3(0, weave.y, weave.x) : alongY ? half3(weave.x, 0, weave.y) : half3(weave.x, weave.y, 0);
                n = normalize(n + TransformObjectToWorldDir(fine, false) * 0.55);
                albedo *= 0.35 + cloth * 1.35;
                albedo *= lerp(0.45, 1, i.shade);
                half3 colour = SimpleLight(albedo, 0, _Smoothness * (0.6 + cloth * 0.8), n, GetWorldSpaceNormalizeViewDir(i.positionWS), i.positionWS, GetNormalizedScreenSpaceUV(i.positionCS), 0, i.shade, 1);
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
