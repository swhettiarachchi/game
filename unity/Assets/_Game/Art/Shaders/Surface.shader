// One shader for the whole base: detail in world space, dirt, rust, paint stripes and snow on every ledge.
Shader "SilentRadar/Surface"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (0.5,0.5,0.5,1)
        _StainColor ("Stain colour", Color) = (0.2,0.2,0.2,1)
        _ChipColor ("Chip colour", Color) = (0.2,0.1,0.06,1)
        [HDR] _Emission ("Emission", Color) = (0,0,0,1)
        _Tiling ("Repeats per metre", Float) = 0.4
        _Stain ("Stains", Range(0,1)) = 0.5
        _Chip ("Chips", Range(0,1)) = 0
        _Bump ("Bumps", Range(0,3)) = 1
        _Smoothness ("Smoothness", Range(0,1)) = 0.2
        _Metallic ("Metallic", Range(0,1)) = 0
        _Snow ("Snow on top", Range(0,1)) = 1
        _Drift ("Snow at the foot", Range(0,1)) = 0
        _Panel ("Panel lines", Range(0,1)) = 0
        _Stripe ("Warning stripes", Range(0,1)) = 0
        _Local ("Detail follows the object", Range(0,1)) = 0
        _MapTiling ("Material picture, repeats per metre", Float) = 0.4
        _Gather ("Snow gathers in corners", Range(0,1)) = 0
        [NoScaleOffset] _Map ("Material: colour, second colour", 2D) = "grey" {}
        [NoScaleOffset] _MapNormal ("Material relief", 2D) = "bump" {}
        _IndoorMin ("Indoor corner", Vector) = (0,0,0,0)
        _IndoorMax ("Indoor corner", Vector) = (0,0,0,0)
        _MaskArea ("Ground mask area", Vector) = (-60,-20,120,205)
        [NoScaleOffset] _Detail ("Detail masks", 2D) = "grey" {}
        [NoScaleOffset] _DetailNormal ("Detail normals", 2D) = "bump" {}
        [NoScaleOffset] _GroundMask ("Ground mask", 2D) = "black" {}
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        _AlphaToMask ("Alpha to mask", Float) = 0
        [Toggle(_BLEND_AXES)] _BlendAxes ("Blend axes", Float) = 0
        [Toggle(_GROUND)] _Ground ("Ground", Float) = 0
        [Toggle(_CHAINLINK)] _Chainlink ("Chain link", Float) = 0
        [Toggle(_MAPPED)] _Mapped ("Has a material picture", Float) = 0
        [Toggle(_GLOSS)] _Gloss ("In the hands", Float) = 0
        [Toggle(_FACETS)] _Facets ("Dome facets", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Atmosphere.hlsl"
        #include "SurfaceLight.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor, _StainColor, _ChipColor, _Emission;
        float4 _IndoorMin, _IndoorMax, _MaskArea;
        float _Tiling, _MapTiling;
        half _Stain, _Chip, _Bump, _Smoothness, _Metallic, _Snow, _Drift, _Panel, _Stripe, _Local;
        half _Cull, _AlphaToMask, _BlendAxes, _Ground, _Chainlink, _Facets, _Mapped, _Gloss, _Gather;
        CBUFFER_END
        TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
        TEXTURE2D(_DetailNormal); SAMPLER(sampler_DetailNormal);
        TEXTURE2D(_Map); SAMPLER(sampler_Map);
        TEXTURE2D(_MapNormal); SAMPLER(sampler_MapNormal);
        TEXTURE2D(_GroundMask); SAMPLER(sampler_GroundMask);

        struct Attributes { float4 position : POSITION; float3 normal : NORMAL; half4 colour : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; half4 colour : TEXCOORD2; float2 uv : TEXCOORD3; float3 detail : TEXCOORD4; float3 detailNormal : TEXCOORD5; UNITY_VERTEX_INPUT_INSTANCE_ID };

        half ChainAlpha(float2 uv)
        {
            float2 cell = float2(uv.x + uv.y, uv.x - uv.y) * 11.0;
            float2 blur = fwidth(cell);
            float2 wire = abs(frac(cell) - 0.5);
            float2 seen = saturate((0.055 - wire) / max(blur, 0.0001) + 0.5);
            half crisp = max(seen.x, seen.y);
            return lerp(crisp, 0.22, saturate(max(blur.x, blur.y) * 1.6 - 0.4));
        }
        Varyings Vert(Attributes i)
        {
            Varyings o = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(i);
            UNITY_TRANSFER_INSTANCE_ID(i, o);
            o.positionWS = TransformObjectToWorld(i.position.xyz);
            o.normalWS = TransformObjectToWorldNormal(i.normal);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.colour = i.colour;
            o.uv = i.uv;
            o.detail = lerp(o.positionWS, i.position.xyz, _Local);
            o.detailNormal = lerp(o.normalWS, i.normal, _Local);
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            AlphaToMask [_AlphaToMask]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ SR_SIMPLE
            #pragma shader_feature_local_fragment _BLEND_AXES
            #pragma shader_feature_local_fragment _GROUND
            #pragma shader_feature_local_fragment _CHAINLINK
            #pragma shader_feature_local_fragment _FACETS
            #pragma shader_feature_local_fragment _MAPPED
            #pragma shader_feature_local_fragment _GLOSS

            // The low graphics level: one projection, no bumps, half the light maths. Same colours, dirt and snow.
            half4 SimpleDetail(float2 uv, float2 dx, float2 dy) { return SAMPLE_TEXTURE2D_GRAD(_Detail, sampler_Detail, uv, dx, dy); }

            void Detail(float3 p, float3 n, float scale, out half4 mask, out half3 bump)
            {
                float3 q = p * scale;
                float3 a = abs(n);
            #if _BLEND_AXES
                float3 w = pow(a, 4); w /= (w.x + w.y + w.z);
                mask = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, q.zy) * w.x + SAMPLE_TEXTURE2D(_Detail, sampler_Detail, q.xz) * w.y + SAMPLE_TEXTURE2D(_Detail, sampler_Detail, q.xy) * w.z;
                half2 bx = SAMPLE_TEXTURE2D(_DetailNormal, sampler_DetailNormal, q.zy).rg * 2 - 1;
                half2 by = SAMPLE_TEXTURE2D(_DetailNormal, sampler_DetailNormal, q.xz).rg * 2 - 1;
                half2 bz = SAMPLE_TEXTURE2D(_DetailNormal, sampler_DetailNormal, q.xy).rg * 2 - 1;
                bump = half3(0, bx.y, bx.x) * w.x + half3(by.x, 0, by.y) * w.y + half3(bz.x, bz.y, 0) * w.z;
            #else
                bool alongX = a.x > a.y && a.x > a.z, alongY = !alongX && a.y > a.z;
                float2 uv = alongX ? q.zy : alongY ? q.xz : q.xy;
                float2 dx = ddx(uv), dy = ddy(uv);
                mask = SAMPLE_TEXTURE2D_GRAD(_Detail, sampler_Detail, uv, dx, dy);
                half2 b = SAMPLE_TEXTURE2D_GRAD(_DetailNormal, sampler_DetailNormal, uv, dx, dy).rg * 2 - 1;
                bump = alongX ? half3(0, b.y, b.x) : alongY ? half3(b.x, 0, b.y) : half3(b.x, b.y, 0);
            #endif
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 p = i.positionWS;
                float3 n = normalize(i.normalWS) * (front ? 1 : -1);
                half alpha = 1;
            #if _CHAINLINK
                alpha = ChainAlpha(i.uv);
            #endif
                half4 mask, broad; half3 bump, broadBump;
                float3 dn = normalize(i.detailNormal);
            #if SR_SIMPLE
                float3 side = abs(dn);
                float2 flat = side.x > side.y && side.x > side.z ? i.detail.zy : side.y > side.z ? i.detail.xz : i.detail.xy;
                float2 dx = ddx(flat) * _Tiling, dy = ddy(flat) * _Tiling;
                broad = SimpleDetail(flat * _Tiling * 0.17, dx * 0.17, dy * 0.17);
                bump = broadBump = 0;
            #if _MAPPED
                mask = half4(broad.g, 0.5, 0, broad.a); // the material picture brings the fine detail
            #else
                mask = SimpleDetail(flat * _Tiling, dx, dy);
            #endif
            #else
                Detail(i.detail, dn, _Tiling, mask, bump);          // r blotches, g grain, b scratches, a wear
                Detail(i.detail, dn, _Tiling * 0.17, broad, broadBump);
            #endif

                half3 paint = _BaseColor.rgb;
            #if _MAPPED
                float3 mapSide = abs(dn);
                bool mapX = mapSide.x > mapSide.y && mapSide.x > mapSide.z, mapY = !mapX && mapSide.y > mapSide.z;
                float2 mapUV = (mapX ? i.detail.zy : mapY ? i.detail.xz : i.detail.xy) * _MapTiling;
                float2 mapDx = ddx(mapUV), mapDy = ddy(mapUV);
                half4 map = SAMPLE_TEXTURE2D_GRAD(_Map, sampler_Map, mapUV, mapDx, mapDy);
                half2 relief = SAMPLE_TEXTURE2D_GRAD(_MapNormal, sampler_MapNormal, mapUV, mapDx, mapDy).rg * 2 - 1;
                paint = lerp(paint, _ChipColor.rgb, map.a) * map.rgb * 2;
            #endif
                half3 albedo = lerp(paint, _StainColor.rgb, smoothstep(0.42, 0.78, broad.r * 0.65 + mask.r * 0.35) * _Stain);
                albedo *= 0.72 + mask.g * 0.56;
                half smooth = _Smoothness * (0.7 + mask.r * 0.6), metal = _Metallic, shade = i.colour.a;
            #if _MAPPED
                smooth *= 0.55 + map.g * 0.9; metal *= 1 - map.a * 0.7;
            #endif
                half upright = 1 - saturate(abs(n.y) * 3);

                // Water runs down walls and leaves long dark streaks.
                float along = abs(n.x) > abs(n.z) ? p.z : p.x;
            #if !SR_SIMPLE
                half streak = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, float2(along * 0.55, p.y * 0.045)).a;
                albedo *= 1 - smoothstep(0.52, 0.80, streak) * 0.5 * upright * _Stain * (1 - _BlendAxes) * (1 - _Local);
            #endif

                half2 cell = abs(frac(float2(along / 3.0, p.y / 2.0)) - 0.5);
                half2 lines = smoothstep(0.5 - half2(0.006, 0.009), 0.5, cell);
                albedo *= 1 - max(lines.x, lines.y) * 0.55 * _Panel * upright;

                half stripe = step(0.5, frac((along + p.y) * 0.85)) * step(0.32, mask.a + 0.1) * _Stripe * upright;
                albedo = lerp(albedo, half3(0.50, 0.31, 0.05) * (0.6 + mask.g * 0.6), stripe * 0.85);

                half chip = smoothstep(0.02, -0.02, mask.a * 0.6 + broad.a * 0.4 - _Chip * 0.62);
                albedo = lerp(albedo, _ChipColor.rgb * (0.5 + mask.g), chip * step(0.001, _Chip));
                metal *= 1 - chip;

                if (_Local > 0.5) bump = TransformObjectToWorldDir(bump, false);
                half3 shape = bump * _Bump * 0.42;
            #if _MAPPED
                half3 fine = mapX ? half3(0, relief.y, relief.x) : mapY ? half3(relief.x, 0, relief.y) : half3(relief.x, relief.y, 0);
                if (_Local > 0.5) fine = TransformObjectToWorldDir(fine, false);
                shape = shape * 0.5 + fine;
            #endif
            #if _GLOSS
                // Edges rubbed bright by hands and cloth
                half worn = saturate(i.uv.x * (0.35 + broad.r * 1.1));
                albedo = lerp(albedo, half3(0.36, 0.37, 0.39), worn * 0.62);
                metal = max(metal, worn * 0.7); smooth = lerp(smooth, 0.62, worn);
            #endif
            #if _FACETS
                half3 edge = i.colour.rgb;
                float nearEdge = min(edge.r, min(edge.g, edge.b));
                half strut = (1 - smoothstep(0.010, 0.010 + fwidth(nearEdge) * 1.2, nearEdge)) * 0.8;
                albedo = lerp(albedo, half3(0.12, 0.125, 0.14), strut);
            #elif !_GROUND
                albedo *= i.colour.rgb;
            #endif

            #if _GROUND
                float2 maskUV = (p.xz - _MaskArea.xy) / _MaskArea.zw;
                half2 path = SAMPLE_TEXTURE2D(_GroundMask, sampler_GroundMask, maskUV).rg;
                half cleared = smoothstep(0.42, 0.62, path.r * 0.78 + (broad.r - 0.5) * 0.9 + (mask.r - 0.5) * 0.55);
                half pressed = saturate(path.g * (0.5 + mask.g));
                half3 snow = half3(0.60, 0.645, 0.74) * (0.80 + mask.g * 0.32) * (1 - pressed * 0.35);
                half wet = cleared * smoothstep(0.50, 0.60, broad.g * 0.5 + broad.r * 0.5);
                half3 asphalt = half3(0.052, 0.054, 0.062) * (0.6 + mask.g * 0.9);
                albedo = lerp(snow, asphalt, cleared * 0.94);
                smooth = lerp(0.28, lerp(0.52, 0.93, wet), cleared);
                shape = lerp(bump * 0.20 + broadBump * 0.30, bump * 0.22 * (1 - wet), cleared);
                shape *= saturate(1.2 - distance(p, _WorldSpaceCameraPos) / 90.0) * 0.8 + 0.2;
            #else
                half lie = smoothstep(0.50, 0.72, n.y + (mask.r - 0.5) * 0.55 + (broad.r - 0.5) * 0.35) * _Snow;
            #if _MAPPED
                // Far rock faces: snow lies in the cracks and on the ledges of the rock picture, with a sharp edge
                half ledge = n.y + (0.5 - dot(map.rgb, half3(0.7, 0.7, 0.7))) * 0.55 + (broad.r - 0.5) * 0.5 + (mask.r - 0.5) * 0.3;
                lie = lerp(lie, smoothstep(0.60, 0.70, ledge) * _Snow, _BlendAxes);
            #endif
                // On cleared ground snow only stays in corners and in broad patches
                #if _MAPPED
                half grain = (map.g - 0.5) * 0.9;
                #else
                half grain = 0;
                #endif
                lie *= lerp(1, smoothstep(0.50, 0.66, (1 - shade) * 1.45 + (broad.r - 0.5) * 1.25 + (mask.a - 0.5) * 0.35 + grain), _Gather);
                half foot = smoothstep(0.0, 0.12, (0.24 * broad.r + 0.14 * mask.r - 0.06) - p.y) * _Drift;
                half snowed = saturate(max(lie, foot));
                albedo = lerp(albedo, half3(0.62, 0.665, 0.76) * (0.82 + mask.g * 0.3), snowed);
                smooth = lerp(smooth, 0.25, snowed);
                metal *= 1 - snowed;
                shape = lerp(shape, bump * 0.26, snowed);
            #endif
                albedo *= lerp(0.62, 1, shade); // dirt and shade collect where things meet
                n = normalize(n + shape);

                half indoors = all(p > _IndoorMin.xyz) && all(p < _IndoorMax.xyz) ? 1 : 0;

            #if SR_SIMPLE
                half3 colour = SimpleLight(albedo, metal, saturate(smooth), n, GetWorldSpaceNormalizeViewDir(p), p, GetNormalizedScreenSpaceUV(i.positionCS), indoors, shade,
                #if _GLOSS
                    1
                #else
                    0
                #endif
                    ) + _Emission.rgb;
            #else
                InputData lighting = (InputData)0;
                lighting.positionWS = p;
                lighting.positionCS = i.positionCS;
                lighting.normalWS = n;
                lighting.viewDirectionWS = GetWorldSpaceNormalizeViewDir(p);
                lighting.shadowCoord = TransformWorldToShadowCoord(p);
                lighting.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                lighting.bakedGI = SampleSH(n) * lerp(1, 0.34, indoors);
                lighting.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = albedo;
                surface.metallic = metal;
                surface.smoothness = saturate(smooth);
                surface.occlusion = lerp(1, 0.25, indoors) * shade;
                surface.emission = _Emission.rgb;
                surface.alpha = 1;
                half3 colour = UniversalFragmentPBR(lighting, surface).rgb;
            #endif
                colour = ApplyAir(colour, p, _WorldSpaceCameraPos, _MainLightPosition.xyz);
                return half4(colour, alpha);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _CHAINLINK
            float3 _LightDirection;
            Varyings ShadowVert(Attributes i)
            {
                Varyings o = Vert(i);
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, o.normalWS, _LightDirection)));
                return o;
            }
            half4 ShadowFrag(Varyings i) : SV_Target
            {
            #if _CHAINLINK
                clip(ChainAlpha(i.uv) - 0.5);
            #endif
                return 0;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _CHAINLINK
            half4 DepthFrag(Varyings i) : SV_Target
            {
            #if _CHAINLINK
                clip(ChainAlpha(i.uv) - 0.5);
            #endif
                return i.positionCS.z;
            }
            ENDHLSL
        }
    }
}
