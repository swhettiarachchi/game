// A photographed sky. The lowest part of the photograph shows someone's field and trees, so the clear sky above it is drawn down to the horizon.
Shader "SilentRadar/PhotoSky"
{
    Properties { [NoScaleOffset] _MainTex ("Photograph", 2D) = "grey" {} _Rotation ("Turn", Float) = 0 _Exposure ("Exposure", Float) = 0.62 _Clear ("Clear above, degrees", Float) = 38 _Sun ("To the sun", Vector) = (0,0,1,0) }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Rotation, _Exposure, _Clear; float4 _Sun;
            struct O { float4 pos : SV_POSITION; float3 d : TEXCOORD0; };
            O V(float4 v : POSITION) { O o; o.pos = UnityObjectToClipPos(v); o.d = v.xyz; return o; }
            half4 F(O i) : SV_Target
            {
                float3 d = normalize(i.d);
                float up = asin(clamp(d.y, -1, 1)) * 57.29578;
                float shown = up > _Clear * 2 ? up : _Clear + max(up, 0) * 0.5; // bends smoothly into the true height
                // the same direction as Unity's Skybox/Panoramic: turned round the upright, then read as longitude
                float around = atan2(d.z, d.x) - _Rotation * 0.01745329;
                float2 uv = float2(0.5 - around * 0.15915494, 0.5 + shown / 180);
                float3 c = tex2Dlod(_MainTex, float4(frac(uv.x), uv.y, 0, 0)).rgb * _Exposure;
                float low = 1 - saturate(up / _Clear);
                float s = saturate(dot(d, normalize(_Sun.xyz)));
                c = lerp(c, float3(0.50, 0.60, 0.74), low * low * 0.55);
                c += float3(1.0, 0.62, 0.34) * (pow(s, 9) * 0.13 + pow(s, 180) * 0.35);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
