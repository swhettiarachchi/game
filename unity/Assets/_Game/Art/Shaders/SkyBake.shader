// Editor only: paints the dawn sky into a texture once, so the phone never computes clouds.
Shader "Hidden/SilentRadar/SkyBake"
{
    Properties { _Sun ("Sun direction", Vector) = (0,0.12,1,0) }
    SubShader { Cull Off ZWrite Off ZTest Always Pass {
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        #include "Atmosphere.hlsl"
        float4 _Sun;
        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
        v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }

        float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
        float noise(float2 p)
        {
            float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
            return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
        }
        float fbm(float2 p)
        {
            float v = 0, a = 0.5;
            for (int i = 0; i < 7; i++) { v += a * noise(p); p = mul(float2x2(1.6, 1.2, -1.2, 1.6), p) + 7.3; a *= 0.5; }
            return v;
        }
        float4 frag(v2f i) : SV_Target
        {
            float azimuth = (i.uv.x - 0.5) * 6.2831853, up = i.uv.y * 1.5707963;
            float3 d = float3(sin(azimuth) * cos(up), sin(up), cos(azimuth) * cos(up));
            float3 sun = normalize(_Sun.xyz);
            float toSun = saturate(dot(d, sun));
            float3 sky = lerp(HorizonColour(d, sun), float3(0.080, 0.100, 0.175), smoothstep(0.02, 0.55, d.y));
            sky += float3(1.0, 0.46, 0.18) * (pow(toSun, 14) * 0.30 + pow(toSun, 120) * 0.55);

            // Clouds lie on a flat ceiling, so they stretch into bands near the horizon.
            float2 p = d.xz / (d.y + 0.16) * 1.15;
            float2 bend = float2(fbm(p * 0.9 + 3.1), fbm(p * 0.9 + 11.7));
            float body = fbm(p * float2(1.0, 1.35) + bend * 1.6);
            float shifted = fbm((p + normalize(sun.xz) * 0.16) * float2(1.0, 1.35) + bend * 1.6);
            float cover = smoothstep(0.30, 0.56, body);
            float edge = saturate((body - shifted) * 5.0 + 0.35);
            float glow = pow(toSun, 6.5);
            float3 dark = lerp(float3(0.058, 0.068, 0.118), float3(0.155, 0.095, 0.130), glow);
            float3 lit = lerp(float3(0.20, 0.205, 0.31), float3(1.15, 0.46, 0.24), saturate(glow * 1.25));
            float3 cloud = lerp(dark, lit, edge * (0.45 + 0.55 * (1 - cover * 0.6)));
            sky = lerp(sky, cloud, cover * 0.92 * smoothstep(0.015, 0.16, d.y));
            sky += (hash(i.uv * 4096.0) - 0.5) / 200.0;
            return float4(saturate(sky), 1);
        }
        ENDHLSL
    } }
}
