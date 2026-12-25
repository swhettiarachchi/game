---
name: weapon-feel
description: Rifle feel in Silent Radar - recoil, spread, aiming, reload, muzzle flash, tracers, impacts, hit marker, gun sounds and vibration. Use when changing how a gun shoots, looks or sounds, or when adding a weapon.
---

# Weapon feel

Rules
- Balance values live in `WeaponSettings` (`Settings/Rifle.asset`). Never put a number for balance in code.
- Bullets leave from the middle of the screen, the tracer leaves from the muzzle.
- `Ammo` is plain C# and tested in Edit Mode. A reload with a round in the chamber gives one extra round and is faster.
- Recoil is an offset on the camera (`PlayerView.Kick`). Pulling down uses it up first, then it recovers.
- `RifleView` moves the gun only by code: place for each direction, aim, sprint, sway, bob, kick, reload, wall. Aiming puts the sight window in the middle in both directions.
- Effects are emitted from the shared particle systems of `ShotEffects`. Never create objects while playing.
- Sounds are made by `SoundMaker` (our own, no licence needed). They run again with `Map`.

Steps
1. Change the settings asset or the code, run `Map`, then `PlayTest` and `Test`.
2. Open the fight pictures in `Screenshots/rotation` in both directions: does the gun hide the target?
3. Feel, sound and vibration can only be judged on a phone. Say so.

## Common mistakes

- One shot per frame: at 30 FPS the gun becomes slower. Count time and fire as many as are due.
- `collider.name` or a new string each frame makes garbage.

## Final check

Fire, aim and reload tests pass in both directions and zero bytes are allocated while firing.
