---
name: portrait-shooter-controls
description: Touch controls for a first-person shooter held upright in portrait. Use when changing the movement stick, look drag, fire, aim, crouch or reload buttons, thumb reach, sensitivity, aim assist or HUD positions in Silent Radar.
---

# Portrait shooter controls

Rules
- All input goes through `IPlayerInput`. Movement, camera and weapons never read touches themselves.
- Left half: floating stick, starts where the thumb lands, only in the lower half of the screen. Right half: drag to look.
- Sizes are physical (centimetres, from `Screen.dpi`), so every phone feels the same.
- Every touch keeps its own id from start to end. A look drag may cross the middle of the screen.
- Buttons sit in the lower right, inside the safe area, at least 48 dp wide with 8 dp between them.
- Nothing important in the top corners or under the thumbs. Keep the middle of the screen empty.

Steps
1. Change `TouchControls.cs`, `StickMath.cs` or the HUD in `PlayerBuilder.cs`.
2. Put pure maths in `StickMath` and test it in `StickMathTests`.
3. Test movement with fake input in `MovementTests` (`PlayerMotor.UseInput`). Run `PlayTest`.
4. Rebuild the scene with `Map`, because the HUD is generated.
5. Feel can only be judged on a real phone. Ask the user at most five short questions.

## Common mistakes

- Multiplying touch look by frame time. A drag is already a distance; that makes it change with frame rate.
- Fixed pixel sizes. They are tiny on a dense screen.
- Claiming the controls feel good from an editor test.

## Final check

Stick and movement tests pass, and the PROGRESS file says whether a real phone was used.
