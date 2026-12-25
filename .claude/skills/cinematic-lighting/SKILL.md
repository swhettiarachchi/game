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

## Scans in the mission (newest, wins over the table above)
- Sky, sun, shade and haze come from the approved corner: `Scenery.Light`, `PhotoSky.shader`. The haze density is written twice: there and in `Atmosphere.hlsl`.
- `ArtMaterials.Scanned` puts a scan under an old material name; `Things` lists scanned models. Shapes without a texture map use `_BOXED`.
- `Scenery.Scan(name, cells, ...)` places a light copy. More cells means more triangles; keep the whole map near 300,000.
- Trees: action `Trees` photographs the scanned fir into one picture; `TreeBaker.Sheets` makes the crossed sheets. Run it again only after changing `TreeBaker.cs` or `TreeBake.shader`.
- Scan files can hold several detail levels (`_LOD1`...) on top of each other: use only LOD0.

## Rules
- One low warm sun, cold blue shade. Lamps are warm outside, cold inside.
- Colliders belong to `MapBuilder`. `Scenery` only draws, except small `Solid` boxes.
- Moving objects need `Local = 1` in their material, or the texture swims over them.

## Mistakes already made
- `Vector3.normalized` returns zero for very small vectors. Millimetre-sized faces then glow white. Normalise the edges first (`MeshKit.Facing`).
- A 7 degree sun makes every bump look huge on the ground. Keep ground bump under 0.3.
- Squared ridge noise makes needle peaks. Use a wide first layer.
- Snow particles follow the player, so the particle shader hides them inside the building box.

- Outside walls are dressed in `Facade.cs`, rooms in `Rooms.cs` (`Furnish`, `Finish`). A scan put on a wall needs its depth checked in a picture: the roller door was sunk in the concrete.
- A scan used both inside and outside must not be in `SceneryCombiner.Indoor`, or the outside one disappears.
- Less snow on far mountains looks like mist. Dark rock with full snow, cut by the rock picture, looks real.
- After adding things run `-Action Triangles`: a small crate copied 85 times was a quarter of the map.

## Final check
`Shots`, then the `visual-review` skill, then both test sets.
