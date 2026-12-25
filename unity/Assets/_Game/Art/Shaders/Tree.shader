// Trees: pictures of a scanned fir on crossed sheets. A sheet seen from its edge fades out in a fine grain.
Shader "SilentRadar/Tree"
{
    Properties { [NoScaleOffset] _BaseMap ("Pictures", 2D) = "white" {} _Tint ("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
        half4 _Tint;
        CBUFFER_END
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; };
        struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; half3 sheet : TEXCOORD2; float2 uv : TEXCOORD3; };
        Varyings Vert(Attributes i)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(i.position.xyz);
            o.normalWS = TransformObjectToWorldNormal(i.normal);
            o.sheet = TransformObjectToWorldDir(i.tangent.xyz); // the way the sheet faces
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = i.uv;
            return o;
        }
        half4 Leaf(Varyings i)
        {
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
            half facing = abs(dot(normalize(i.sheet), GetWorldSpaceNormalizeViewDir(i.positionWS)));
            half grain = InterleavedGradientNoise(i.positionCS.xy, 0);
            clip(c.a - 0.4); clip(saturate(facing * 3.5 - 0.35) - grain * 0.98);
            return c;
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
            #pragma multi_compile_fog
            half4 Frag(Varyings i) : SV_Target
            {
                half4 c = Leaf(i);
                half3 n = normalize(i.normalWS);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                half way = saturate(dot(n, sun.direction) * 0.7 + 0.3); // light passes a little through needles
                half3 lit = c.rgb * _Tint.rgb * (sun.color * way * lerp(0.25, 1, sun.shadowAttenuation) + SampleSH(n));
                return half4(MixFog(lit, ComputeFogFactor(i.positionCS.z * i.positionCS.w)), 1);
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
            #pragma fragment Cut
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            Varyings ShadowVert(Attributes i) { Varyings o = Vert(i); o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, 0, _LightDirection))); return o; }
            half4 Cut(Varyings i) : SV_Target { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - 0.4); return 0; }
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
            half4 Depth(Varyings i) : SV_Target { Leaf(i); return i.positionCS.z; }
            ENDHLSL
        }
    }
}
