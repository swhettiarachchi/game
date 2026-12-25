#ifndef SILENT_RADAR_ATMOSPHERE
#define SILENT_RADAR_ATMOSPHERE
// Shared by the sky and every surface, so distant objects melt into the same air as the horizon.

float3 HorizonColour(float3 dir, float3 sun)
{
    return float3(0.448, 0.571, 0.748); // RenderSettings.fogColor of Scenery.Light, linear
}

// The same air as Unity's fog, so scanned and older surfaces melt away together.
float3 ApplyAir(float3 colour, float3 positionWS, float3 cameraWS, float3 sun)
{
    float d = distance(positionWS, cameraWS);
    return lerp(HorizonColour(positionWS - cameraWS, sun), colour, exp(-d * 0.0055));
}
#endif
