# Realism review, 2026-12-25

Rule: `docs/REALISM_BRIEF.md`. How it was measured: `tools/unity.ps1 -Action Realism` paints every material in one colour and counts pixels, from 8 places, upright and sideways, at the Low level our test phone uses. Numbers in `Logs/realism-audit.csv`. The pictures are rendered on the PC at Low; they are not photographs of the phone.

## The cause in one line
Almost nothing on screen is a real object. About 43% is plain Unity cubes and planes, most of the rest is shapes made by our own code, and all of these share one shader with textures drawn by code.

## What fills the screen, largest first

| Share | What | Made from | Why it looks fake | Replace with |
|---|---|---|---|---|
| 20.5% | Sky | painted by code | painted clouds, a white disc as sun | real HDRI sky |
| 17.8% | Building concrete | Unity cubes | flat, even speckle, no joints or stains with a reason | scanned stained concrete, real wall modules |
| 10.7% | Snow ground | Unity shape | flat, repeats, hard blotchy edges | scanned snow, snow piles, tracks |
| 9.3% | Inside walls | Unity cubes | one flat paint colour | scanned plaster and concrete |
| 7.6% | Rifle | code | blocky, no small wear, wrong metal | real game-ready model |
| 5.9% | Hands and sleeves | licensed model, changed by us | low detail, sleeve like clay | real first-person arms |
| 4.8% | Inside floor | Unity cube | flat | scanned floor |
| 3.4% | Mountains | code | sharp simple triangles | in the sky picture, or scanned cliffs |
| 3.2% | Sun beams | code | hard edged cards | softer, or none |
| 6.6% | Training room ground and walls | code | drawn texture | scanned surfaces |
| 1.6% | Containers | code | flat sides, painted spots as rust | real container |
| 1.6% | Rocks | code | few faces | scanned snowy rock |
| 1.0% | Pines | code | cartoon stars on a stick, seen on every skyline | real trees |
| 0.9% | Crates | code | clean boxes | scanned military crate |
| under 1% each | dome, barriers, lamps, truck, forklift, helicopters, pipes, fence | code | simple shapes | real models |

## Missing maps
- Our shader has colour, normal and one mask from code. No scanned roughness, metal or ambient shadow for any building, ground or prop.
- The soldiers have colour and normal only: cloth, metal and skin shine the same way.

## Default or missing light
- No reflection probes, no Adaptive Probe Volumes, no real sky light. Shade is one flat blue.
- Contact shadows are weak, so objects seem to float.

## Known fault in our picture tool
`Feel` pictures at Low can come out striped in black and blue (the first render after a level change). They must not be used to judge anything until this is fixed.

## Order of work
1. Free scans for the corner. 2. Sky, sun and baked light. 3. Hands and rifle. 4. Soldier. 5. Five rounds against a real photograph.
