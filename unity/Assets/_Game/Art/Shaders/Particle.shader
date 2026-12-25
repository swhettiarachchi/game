Shader "SilentRadar/Particle"
{
    Properties { [HDR] _Tint ("Tint", Color) = (1,1,1,1) _Puff ("Puffy edge", Range(0,1)) = 0 _Hot ("Hot centre", Range(0,1)) = 0 _IndoorMin ("Indoor corner", Vector) = (0,0,0,0) _IndoorMax ("Indoor corner", Vector) = (0,0,0,0) [NoScaleOffset] _Detail ("Detail", 2D) = "grey" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint; float4 _IndoorMin, _IndoorMax; half _Puff, _Hot;
            CBUFFER_END
            TEXTURE2D(_Detail); SAMPLER(sampler_Detail);
            struct A { float4 v : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.v.xyz); o.c = i.c * _Tint; o.uv = i.uv;
                float3 w = TransformObjectToWorld(i.v.xyz);
                if (all(w > _IndoorMin.xyz) && all(w < _IndoorMax.xyz)) o.c.a = 0; // no weather under a roof
                if (_Puff < 0.5) o.c.a *= saturate((o.pos.w - 1.4) * 0.7); // no flake blobs on the lens
                return o; }
            half4 frag(V i) : SV_Target
            {
                half r = 1 - length(i.uv - 0.5) * 2;
                half n = SAMPLE_TEXTURE2D(_Detail, sampler_Detail, i.uv * 0.45 + i.c.a * 0.3).r;
                half a = lerp(smoothstep(0, 0.6, r), smoothstep(0.15, 0.75, r + (n - 0.5) * 1.1) * smoothstep(0, 0.3, r), _Puff);
                half3 c = i.c.rgb * lerp(1, 0.55 + n * 0.9, _Puff) + _Hot * smoothstep(0.35, 0.85, r) * half3(3.0, 2.3, 1.3); // burning gas: orange edge, nearly white centre
                return half4(c, i.c.a * a);
            }
            ENDHLSL
        }
    }
}
