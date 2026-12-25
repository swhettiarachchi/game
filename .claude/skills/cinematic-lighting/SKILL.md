---
name: cinematic-lighting
description: Change the look of Silent Radar - sun, sky, haze, lamps, snow, materials and film grade. Use for any art, lighting, colour or weather change in the outdoor or indoor areas.
---

# Cinematic lighting

| To change | Edit |
|---|---|
| Sun direction and height | `Scenery.SunAzimuth`, `Scenery.SunHeight` |
| Sun colour, ambient, bloom, grade | `Scenery.Light` |
| Clouds and sky colours | `Art/Shaders/SkyBake.shader` (painted once into `DawnSky.png`) |
| Haze and horizon colour | `Art/Shaders/Atmosphere.hlsl` (shared by sky and surfaces) |
| Colour, rust, dirt, snow per material | the table in `ArtMaterials.cs` |
| Props | `Props.cs` (base), `Gear.cs` (rifle, arms, helicopter) |

Everything is written by the `Map` action. Run `Setup` first only when pipeline settings change, then `Map`.

## Rules
- One low warm sun, cold blue shade. Lamps are warm outside, cold inside.
- Colliders belong to `MapBuilder`. `Scenery` only draws, except small `Solid` boxes.
- Moving objects need `Local = 1` in their material, or the texture swims over them.

## Mistakes already made
- `Vector3.normalized` returns zero for very small vectors. Millimetre-sized faces then glow white. Normalise the edges first (`MeshKit.Facing`).
- A 7 degree sun makes every bump look huge on the ground. Keep ground bump under 0.3.
- Squared ridge noise makes needle peaks. Use a wide first layer.
- Snow particles follow the player, so the particle shader hides them inside the building box.

## Final check
`Shots`, then the `visual-review` skill, then both test sets.
