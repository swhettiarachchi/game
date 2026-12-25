// Soft light with no surface: sun beams, lamp halos and radar screens.
Shader "SilentRadar/Glow"
{
    Properties
    {
        [HDR] _Tint ("Tint", Color) = (1,0.6,0.3,1)
        [KeywordEnum(Beam, Halo, Radar)] _Kind ("Kind", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _To ("Destination blend", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend One [_To] ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _KIND_BEAM _KIND_HALO _KIND_RADAR
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint; half _Kind, _To;
            CBUFFER_END
            struct A { float4 v : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o;
            #if _KIND_HALO
                // Always turned to the camera; the uv gives the corner and, in steps of two, the size in tenths of a metre.
                float3 centre = TransformObjectToWorld(i.v.xyz);
                float code = floor(i.uv.x * 0.5);
                float size = code * 0.1;
                i.uv.x -= code * 2;
                float4 view = mul(UNITY_MATRIX_V, float4(centre, 1));
                view.xy += (i.uv - 0.5) * size;
                view.z += 0.4;
                o.pos = mul(UNITY_MATRIX_P, view);
            #else
                o.pos = TransformObjectToHClip(i.v.xyz);
            #endif
                o.uv = i.uv;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half a;
            #if _KIND_HALO
                half r = saturate(1 - length(i.uv - 0.5) * 2);
                a = r * r * r;
            #elif _KIND_RADAR
                float2 p = i.uv * 2 - 1;
                float r = length(p), blur = fwidth(r) + 0.004;
                half ring = 1 - smoothstep(0, blur * 1.4, abs(frac(r * 4 + 0.5) - 0.5) / 4);
                half cross = 1 - smoothstep(0, blur * 1.2, min(abs(p.x), abs(p.y)));
                float turn = frac(atan2(p.x, p.y) / 6.2831853 - _Time.y * 0.22);
                half inside = step(r, 0.96);
                a = 0.035 + inside * (0.05 + ring * 0.35 + cross * 0.22 + pow(1 - turn, 7) * 0.8);
            #else
                a = smoothstep(0, 0.35, i.uv.x) * smoothstep(1, 0.65, i.uv.x) * (1 - i.uv.y) * (1 - i.uv.y);
            #endif
                return half4(_Tint.rgb * a, 1);
            }
            ENDHLSL
        }
    }
}
