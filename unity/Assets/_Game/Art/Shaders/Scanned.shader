// Real scans: colour, relief, and one mask picture (metal, ambient shade, -, smoothness). Scanned snow lies on what faces up.
Shader "SilentRadar/Scanned"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("Colour", 2D) = "white" {}
        [NoScaleOffset] _BumpMap ("Relief", 2D) = "bump" {}
        [NoScaleOffset] _MaskMap ("Metal, shade, -, smooth", 2D) = "white" {}
        [NoScaleOffset] _SnowMap ("Snow colour", 2D) = "white" {}
        [NoScaleOffset] _SnowBump ("Snow relief", 2D) = "bump" {}
        [NoScaleOffset] _SnowMask ("Snow mask", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Fade ("Colour taken out", Range(0,1)) = 0
        _Dull ("Shine taken out", Range(0,1)) = 0
        _Metal ("How much of the metal map counts", Range(0, 1)) = 1
        _Tile ("Metres per repeat, 0 = the model's own map", Float) = 0
        _Snow ("Snow on top", Range(0,1)) = 0.8
        _Damp ("Damp and dirt above the ground, metres", Float) = 0
        [Toggle(_PAINTED)] _Painted ("Snow amount from the mesh", Float) = 0
        [Toggle(_BOXED)] _Boxed ("Laid on from the sides, for shapes without a map", Float) = 0
        [Toggle(_GROUNDED)] _Grounded ("Snow amount from the road picture", Float) = 0
        [NoScaleOffset] _GroundMask ("Roads", 2D) = "black" {}
        _MaskArea ("Area of the road picture", Vector) = (0,0,1,1)
        _IndoorMin ("No snow from", Vector) = (0,0,0,0)
        _IndoorMax ("No snow to", Vector) = (0,0,0,0)
        [HideInInspector] _Cutoff ("", Float) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _Tint;
        float _Tile, _Damp;
        float4 _MaskArea, _IndoorMin, _IndoorMax;
        half _Boxed, _Grounded;
        half _Snow, _Painted, _Cutoff, _Fade, _Metal, _Dull;
        CBUFFER_END
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_MaskMap); SAMPLER(sampler_MaskMap);
        TEXTURE2D(_GroundMask); SAMPLER(sampler_GroundMask);
        TEXTURE2D(_SnowMap); SAMPLER(sampler_SnowMap);
        TEXTURE2D(_SnowBump); SAMPLER(sampler_SnowBump);
        TEXTURE2D(_SnowMask); SAMPLER(sampler_SnowMask);
        struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; half4 colour : COLOR; };
        struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; half4 tangentWS : TEXCOORD2; float2 uv : TEXCOORD3; half4 colour : TEXCOORD4; };
        Varyings Vert(Attributes i)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(i.position.xyz);
            o.normalWS = TransformObjectToWorldNormal(i.normal);
            o.tangentWS = half4(TransformObjectToWorldDir(i.tangent.xyz), i.tangent.w * GetOddNegativeScale());
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = _Tile > 0 ? i.uv / _Tile : i.uv;
            o.colour = i.colour;
            return o;
        }
        ENDHLSL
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
            #pragma multi_compile_fog
            #pragma multi_compile_fragment _ SR_SIMPLE
            #pragma shader_feature_local _ _PAINTED _GROUNDED
            #pragma shader_feature_local_fragment _BOXED

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p) { float2 c = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(c), Hash(c + float2(1,0)), f.x), lerp(Hash(c + float2(0,1)), Hash(c + 1), f.x), f.y); }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.positionWS;
                half3 n = normalize(i.normalWS), t = normalize(i.tangentWS.xyz), b = cross(n, t) * i.tangentWS.w;
                half broad = Noise(p.xz * 0.45 + p.y * 0.3) * 0.6 + Noise(p.xz * 1.7 + p.y) * 0.4;

                float2 uv = i.uv;
            #if _BOXED
                // The picture is laid on from the side that a face looks to. Slopes change over in a ragged line.
                half3 w = abs(n); w.y += (broad - 0.5) * 0.25 * step(0.05, 1 - max(w.x, max(w.y, w.z)));
                float3 q = p / _Tile, qx = ddx(q), qy = ddy(q);
                float2 dx, dy;
                if (w.y >= w.x && w.y >= w.z) { uv = q.xz; dx = qx.xz; dy = qy.xz; t = half3(1,0,0); b = half3(0,0,1); }
                else if (w.x >= w.z) { uv = q.zy; dx = qx.zy; dy = qy.zy; t = half3(0,0,1); b = half3(0,1,0); }
                else { uv = q.xy; dx = qx.xy; dy = qy.xy; t = half3(1,0,0); b = half3(0,1,0); }
                #define SCAN(map) SAMPLE_TEXTURE2D_GRAD(map, sampler##map, uv, dx, dy)
            #else
                #define SCAN(map) SAMPLE_TEXTURE2D(map, sampler##map, uv)
            #endif
                half3 albedo = SCAN(_BaseMap).rgb;
                albedo = lerp(albedo, dot(albedo, half3(0.3, 0.6, 0.1)), _Fade) * _Tint.rgb;
                half4 mask = SCAN(_MaskMap);
                mask.a *= 1 - _Dull; mask.r *= _Metal;
                half3 r = UnpackNormal(SCAN(_BumpMap));
                half3 shape = normalize(t * r.x + b * r.y + n * r.z);
                if (_Tile > 0) albedo *= 0.80 + broad * 0.38; // large slow change, so the repeat is not seen
                half damp = _Damp > 0 ? smoothstep(1, 0, (p.y + (broad - 0.5) * 0.5) / _Damp) : 0;
                if (_Damp > 0)
                {
                    // Water runs down from the top edge
                    float s = uv.x * _Tile;
                    half run = smoothstep(0.50, 0.90, Noise(float2(s * 2.3, p.y * 0.5)) * 0.45 + Noise(float2(s * 8.7, p.y * 0.4 + 5)) * 0.3 + Noise(float2(s * 31.0, p.y * 0.9 + 7)) * 0.25) * saturate(p.y * 0.55) * step(abs(n.y), 0.5);
                    albedo *= 1 - run * 0.5; mask.a = max(mask.a, run * 0.45);
                }
                albedo *= 1 - damp * 0.55; mask.a = lerp(mask.a, max(mask.a, 0.42), damp);

                // The snow scan is laid down twice, turned and scaled, to hide its repeat
                float2 s1 = p.xz * 0.5, s2 = float2(p.x * 0.81 - p.z * 0.59, p.x * 0.59 + p.z * 0.81) * 0.31;
                half mixed = smoothstep(0.35, 0.65, broad);
            #if SR_SIMPLE
                half3 snow = SAMPLE_TEXTURE2D(_SnowMap, sampler_SnowMap, s1).rgb * 1.45;
                half4 snowMask = half4(0, 1, 0, 0.25);
                half2 sb = 0;
            #else
                half3 snow = lerp(SAMPLE_TEXTURE2D(_SnowMap, sampler_SnowMap, s1).rgb, SAMPLE_TEXTURE2D(_SnowMap, sampler_SnowMap, s2).rgb, mixed);
                half4 snowMask = 0; snow *= 1.45; snowMask = lerp(SAMPLE_TEXTURE2D(_SnowMask, sampler_SnowMask, s1), SAMPLE_TEXTURE2D(_SnowMask, sampler_SnowMask, s2), mixed);
                half2 b1 = UnpackNormal(SAMPLE_TEXTURE2D(_SnowBump, sampler_SnowBump, s1)).xy, b2 = UnpackNormal(SAMPLE_TEXTURE2D(_SnowBump, sampler_SnowBump, s2)).xy;
                b2 = half2(b2.x * 0.81 + b2.y * 0.59, -b2.x * 0.59 + b2.y * 0.81);
                half2 sb = lerp(b1, b2, mixed);
            #endif
            #if _PAINTED
                half lie = saturate(i.colour.r + (Noise(p.xz * 5.0) - 0.5) * 0.5 * (1 - abs(i.colour.r * 2 - 1)) + (Noise(p.xz * 17.0) - 0.5) * 0.35 * (1 - abs(i.colour.r * 2 - 1)));
            #else
                half lie = saturate(n.y * 1.25 - 0.25) * _Snow;
            #endif
            #if _GROUNDED
                // Roads: pressed snow and bare asphalt, with a ragged edge
                half2 road = SAMPLE_TEXTURE2D(_GroundMask, sampler_GroundMask, (p.xz - _MaskArea.xy) / _MaskArea.zw).rg;
                lie = 1.12 - road.r * 0.95 - road.g * 0.22;
                lie = saturate(lie + (Noise(p.xz * 0.9) - 0.5) * 0.5 * saturate(road.r * 3) + (Noise(p.xz * 5.0) - 0.5) * 0.35 * saturate(road.r * 3) + (Noise(p.xz * 17.0) - 0.5) * 0.25 * saturate(road.r * 3));
            #endif
                if (all(p > _IndoorMin.xyz) && all(p < _IndoorMax.xyz)) lie = 0;
                half grain = dot(albedo, 0.333) * 0.5 + (1 - mask.g) * 0.5 + (broad - 0.5) * 0.7;
                half cover = smoothstep(0.32, 0.46, lie + (grain - 0.25) * 0.45 * (1 - abs(lie * 2 - 1)) );
                albedo = lerp(albedo, snow, cover);
                mask = lerp(mask, half4(0, snowMask.g, 0, snowMask.a), cover);
                shape = normalize(lerp(shape, n + half3(sb.x, 0, sb.y), cover));

                InputData l = (InputData)0;
                l.positionWS = p; l.positionCS = i.positionCS; l.normalWS = shape;
                l.viewDirectionWS = GetWorldSpaceNormalizeViewDir(p);
                l.shadowCoord = TransformWorldToShadowCoord(p);
                l.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                l.bakedGI = SampleSH(shape); l.shadowMask = 1;
                SurfaceData s = (SurfaceData)0;
                s.albedo = albedo; s.metallic = mask.r; s.smoothness = mask.a; s.occlusion = mask.g * i.colour.a; s.alpha = 1;
                half4 lit = UniversalFragmentPBR(l, s);
                lit.rgb = MixFog(lit.rgb, ComputeFogFactor(i.positionCS.z * i.positionCS.w));
                return half4(lit.rgb, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVert
            #pragma fragment Nothing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            Varyings ShadowVert(Attributes i) { Varyings o = Vert(i); o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, _LightDirection))); return o; }
            half4 Nothing(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Depth
            half4 Depth(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }
    }
}
