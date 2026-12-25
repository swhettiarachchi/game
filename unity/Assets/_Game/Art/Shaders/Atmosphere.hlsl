#ifndef SILENT_RADAR_ATMOSPHERE
#define SILENT_RADAR_ATMOSPHERE
// Shared by the sky and every surface, so distant objects melt into the same air as the horizon.

float3 HorizonColour(float3 dir, float3 sun)
{
    float facing = dot(normalize(dir.xz + 1e-5), normalize(sun.xz));
    float3 air = lerp(float3(0.17, 0.20, 0.31), float3(0.36, 0.29, 0.36), smoothstep(-0.5, 0.7, facing));
    air = lerp(air, float3(0.86, 0.43, 0.24), pow(saturate(facing), 9.0) * 0.85);
    return air;
}

// Thick in the valley, thin above, so the peaks stand clear of the haze.
float3 ApplyAir(float3 colour, float3 positionWS, float3 cameraWS, float3 sun)
{
    float3 ray = positionWS - cameraWS;
    float distance = length(ray);
    float height = max((positionWS.y + cameraWS.y) * 0.5 - 4.0, 0.0);
    float amount = distance * 0.0042 * exp(-height / 42.0);
    amount = 1.0 - exp(-pow(amount, 1.25));
    return lerp(colour, HorizonColour(ray / max(distance, 0.01), sun), amount);
}
#endif
