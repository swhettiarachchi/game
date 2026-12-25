#ifndef SILENT_RADAR_LIGHT
#define SILENT_RADAR_LIGHT
// The cheap light of the low graphics level: sun with shadow, sky, one highlight, lamps. Also used by the hands.
half3 SimpleLight(half3 albedo, half metal, half smooth, half3 n, half3 view, float3 p, float2 screenUV, half indoors, half shade, half gloss)
{
    half3 f0 = lerp(0.04, albedo, metal), diffuse = albedo * (1 - metal);
    Light sun = GetMainLight(TransformWorldToShadowCoord(p));
    half lit = saturate(dot(n, sun.direction)) * sun.shadowAttenuation;
    half3 h = normalize(sun.direction + view);
    half rough = 1 - smooth, a2 = max(rough * rough * rough * rough, 0.002);
    half nh = saturate(dot(n, h)), d = nh * nh * (a2 - 1) + 1.0001;
    half shine = min(a2 / (d * d * (rough * 2 + 1)) * 0.5, 12);
    half3 colour = (diffuse + f0 * shine) * sun.color * lit;
    shade *= indoors > 0.5 ? 0.085 : 1;
    half edge = 1 - saturate(dot(n, view)); edge *= edge; edge *= edge;
    half3 back = reflect(-view, n);
    half3 air = lerp(half3(0.20, 0.22, 0.32), half3(0.62, 0.42, 0.34), saturate(dot(normalize(back.xz + 1e-3), normalize(sun.direction.xz)) * 0.5 + 0.2));
    // A gun and gloves in the hands mirror the real sky, on every graphics level
    if (gloss > 0.5) air = DecodeHDREnvironment(SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0, samplerunity_SpecCube0, back, rough * 6), unity_SpecCube0_HDR) * 1.3;
    colour += (diffuse * SampleSH(n) + air * (f0 + edge * smooth * 0.5) * smooth) * shade;
#if _CLUSTER_LIGHT_LOOP
    if (indoors > 0.5 || p.y < 7)
    {
        InputData inputData = (InputData)0;
        inputData.positionWS = p;
        inputData.normalizedScreenSpaceUV = screenUV;
        uint pixelLightCount = GetAdditionalLightsCount();
        LIGHT_LOOP_BEGIN(pixelLightCount)
            Light lamp = GetAdditionalPerObjectLight(lightIndex, p);
            colour += diffuse * lamp.color * (saturate(dot(n, lamp.direction)) * lamp.distanceAttenuation);
        LIGHT_LOOP_END
    }
#endif
    return colour;
}

#endif
