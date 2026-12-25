Shader "SilentRadar/Sky"
{
    Properties { [NoScaleOffset] _Sky ("Painted sky", 2D) = "grey" {} _Sun ("Sun direction", Vector) = (0,0.12,1,0) }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Atmosphere.hlsl"
            TEXTURE2D(_Sky); SAMPLER(sampler_Sky);
            float4 _Sun;
            struct A { float4 v : POSITION; };
            struct V { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.v.xyz); o.dir = i.v.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.dir), sun = normalize(_Sun.xyz);
                float2 uv = float2(atan2(d.x, d.z) / 6.2831853 + 0.5, asin(saturate(d.y)) / 1.5707963);
                float3 c = SAMPLE_TEXTURE2D_LOD(_Sky, sampler_Sky, float2(uv.x, clamp(uv.y, 0.001, 0.999)), 0).rgb;
                float near = saturate(dot(d, sun));
                c += float3(9.0, 6.0, 3.1) * smoothstep(0.99980, 0.99993, near);
                c += float3(1.1, 0.50, 0.18) * pow(near, 900);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
