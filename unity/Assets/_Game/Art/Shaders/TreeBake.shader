// Photographs a scanned tree flat: colour and snow only, no light. Used in the editor by TreeBaker.
Shader "Hidden/SilentRadar/TreeBake"
{
    Properties { _BaseMap ("", 2D) = "white" {} _AlphaMap ("", 2D) = "white" {} }
    SubShader
    {
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex V
            #pragma fragment F
            #include "UnityCG.cginc"
            sampler2D _BaseMap, _AlphaMap;
            float _Cut, _Low, _High, _Reach, _Tall;
            float3 _View;
            struct O { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 p : TEXCOORD1; float3 n : TEXCOORD2; };
            O V(appdata_base i) { O o; o.p = mul(unity_ObjectToWorld, i.vertex).xyz; o.pos = mul(UNITY_MATRIX_VP, float4(o.p, 1)); o.uv = i.texcoord; o.n = UnityObjectToWorldNormal(i.normal); return o; }
            float H(float3 p) { return frac(sin(dot(p, float3(127.1, 311.7, 74.7))) * 43758.5453); }
            float N(float3 p) { float3 c = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(H(c), H(c + float3(1,0,0)), f.x), lerp(H(c + float3(0,1,0)), H(c + float3(1,1,0)), f.x), f.y),
                            lerp(lerp(H(c + float3(0,0,1)), H(c + float3(1,0,1)), f.x), lerp(H(c + float3(0,1,1)), H(c + 1), f.x), f.y), f.z); }
            float4 F(O i) : SV_Target
            {
                clip(i.p.y - _Low); clip(_High - i.p.y);
                if (_Cut > 0) clip(tex2D(_AlphaMap, i.uv).r - 0.4);
                float3 n = normalize(i.n); n *= dot(n, _View) > 0 ? -1 : 1; // the side that is seen
                float3 c = tex2D(_BaseMap, i.uv).rgb;
                c = lerp(c, dot(c, float3(0.3, 0.6, 0.1)), 0.3) * float3(0.62, 0.74, 0.68);
                float deep = saturate(length(i.p.xz) / (_Reach * max(0.12, 0.85 - 0.8 * i.p.y / _Tall)));
                c *= lerp(0.38, 1, deep); // little light comes to the inside
                float lie = saturate(n.y * 1.5 - 0.25) * smoothstep(0.52, 0.68, N(i.p * 4.5) * 0.65 + N(i.p * 17) * 0.35) * lerp(0.35, 1, deep);
                c = lerp(c, float3(0.80, 0.84, 0.90) , saturate(lie * 1.15));
                return float4(c, 1);
            }
            ENDHLSL
        }
    }
}
