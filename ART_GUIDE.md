# Art guide

Made from the ten images in `references/`. Hex values are measured from the images. The images are targets for real 3D work, never flat backdrops.

## Images

| File | Shows | Used for |
|---|---|---|
| 01_hero_burning-base-from-ridge | Soldier on a ridge, burning base, helicopter | Ending shot, loading screen, store picture |
| 02_yard_squad-advance-first-person | Yard with three teammates ahead | Squad staging, sky, building skyline |
| 03_yard_enemies-and-watchtower | Yard with four enemies, truck, watchtower | Enemy readability at distance |
| 04_mood_base-from-above | Whole base from above | Mood only. Section 10 decides all sizes |
| 05_enemies_rifleman-rusher-sniper-heavy | Four soldiers, left to right in that order | Enemy models |
| 06_escape_run-to-helicopter | Run to the helicopter, base exploding | Final run |
| 07_roof_radar-dome-helicopter | Roof, dome, approaching helicopter | Roof fight |
| 08_interior_radar-control-room | Desks, radar screens, broken window | Command building |
| 09_yard_main-gameplay-target | Yard, clear view of hands, gun, light, cover | **Main gameplay target** |
| 10_base_overview-from-hill | Whole base from the hill | Skyline, menu background |
| 11_vehicle_attack-helicopter | Attack helicopter | Mood and level of detail only. It is close to a real product, so ours has its own outline |
| 12, 13, 14_ridge_soldier-* | Soldier on the ridge above the base | Opening shot, menu, loading screen. Camera "11_ridge" |
| 15_enemies_squad-advance | **Enemy squad** (told by the user) | Enemy models and group staging |
| 16_allied_squad-advance | **Allied squad** (told by the user) | Player team models, two transport helicopters |

## Colours

| Use | Hex |
|---|---|
| Sun disc and brightest glow | `#FDF0BC` |
| Snow in light haze | `#8C94AB` |
| Snow in blue shadow | `#6D768F` |
| Sky, upper cloud | `#858091` |
| Concrete in shade | `#4B4C54` |
| Smoke and soot | `#332B2A` |
| Interior dark base | `#151413` |
| Interior warm bounce | `#6A574D` |
| Black gun metal and gloves | `#2D2B2E` |

Chosen by eye, not measured: enemy red `#B3392F`, safety yellow `#C99A2E`, window amber `#F0B45A`, radar green `#4FA36A`. Red belongs to enemies, warning lights and the title sweep, so the player can trust it.

## Light

- Sun about 7 degrees above the horizon, ahead and to the left when the player faces north: azimuth 290 degrees. This also puts it ahead-right in the final run if the camera looks south-west, close to image 06.
- That is a western sky, although the story is at dawn. The images need it, and no compass is shown. Do not add one.
- Sun colour near 3000 K, sky fill near 9000 K. Shadows stay blue, never grey or black.
- Fog in two layers: thin on the ground, thick in the valley so the mountains float above it.
- Interior: cold tube lights (about 6000 K) against one warm window beam with dust.

## Materials

- Concrete: poured panels, rust streaks under metal, snow on every top edge.
- Containers: ribbed steel in dull red, olive and blue-grey, chipped paint, snow on the roof.
- Ground: snow over dark wet asphalt, tyre tracks, a few puddles that catch the sun.
- Metal rails and stairs: worn yellow. Crates: olive, metal corners.
- Snow lies on up-facing surfaces in one shared shader, so every asset matches.

## Shapes

Heavy stepped concrete blocks with one white geodesic dome above them. The dome must be visible from almost everywhere outdoors: it is the player's landmark. Section 10 puts it on the west side of the roof (-10, 112), although most images show it on the right. Section 10 wins.

## Characters

| Type | Readable shape |
|---|---|
| Rifleman | Helmet, goggles, chest rig, red arm bands |
| Rusher | Hood, scarf, rolled sleeves, light vest |
| Sniper | Ragged white cape, long rifle |
| Heavy | Wide armour plates, full face mask, box-fed gun |
| Allied squad | Light grey-green camouflage, helmet, amber goggles, grey half mask, green chest rig, backpack with radio antenna, **no red** |
| Enemy squad | Near-black clothes and gear, red bands on both arms, hood and scarf or dark helmet |

## Change, do not copy

- Arm patches in image 16: use our own plain shape.
- The rifle, holographic sight and helicopter in the images look close to real products. Ours need their own outlines.
- The dark red banner in image 03: use a plain cloth without a symbol.

## Mood by area

Forest: quiet, blue, lonely. Yard: open and tense, warm light between cold containers. Interior: dark, wet, one warm beam. Roof: wide, windy, exposed. Escape: orange fire against blue snow.
