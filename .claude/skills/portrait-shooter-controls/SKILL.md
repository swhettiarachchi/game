---
name: portrait-shooter-controls
description: This is the touch-controls skill. Touch controls and HUD layout for a first-person shooter played upright (portrait) and sideways (landscape). Use when changing the movement stick, look drag, fire, aim, crouch, reload or pause buttons, thumb reach, sensitivity, aim assist, screen rotation, safe area or HUD positions in Silent Radar.
---

# Shooter controls, portrait and landscape

Rules
- All input goes through `IPlayerInput`. Movement, camera and weapons never read touches themselves.
- Left half: floating stick, starts where the thumb lands (portrait: lower half of the screen; landscape: lower 80%). Right half: drag to look.
- Sizes are physical (centimetres, from `Screen.dpi`), so every phone feels the same.
- Every touch keeps its own id from start to end. A look drag may cross the middle of the screen.
- Every HUD or menu rect has a `TwoWayRect` with one place for each direction. Portrait: controls in the bottom 35%. Landscape: stick lower left, fire and aim lower right, other buttons in a curve around fire, centre clear.
- Read the screen through `ScreenInfo`, never `Screen.width`, so tests can turn the phone.
- After a turn the finger keeps its id but its coordinates jump: hold the stick push, ignore the first look movement.
- A turn during a fight (`FightState.Active`) shows "Tap to continue".
- Buttons sit in the lower right, inside the safe area, at least 48 dp wide with 8 dp between them.
- A small HUD switch (AUTO) goes in `menuButtons` of `TouchControls`, so a tap on it never turns the camera, and gets a uGUI `Button`. Smallest size is 50 dp, because 48 can be rounded down.
- The pause menu has two pages. A page holds at most seven rows in portrait and three rows in each column in landscape. Put a new setting on the page it belongs to.
- Nothing important in the top corners or under the thumbs. Keep the middle of the screen empty.

Steps
1. Change `TouchControls.cs`, `StickMath.cs` or the HUD in `PlayerBuilder.cs`.
2. Put pure maths in `StickMath` and test it in `StickMathTests`.
3. Test movement with fake input in `MovementTests` (`PlayerMotor.UseInput`). Run `PlayTest`.
4. Rebuild the scene with `Map`, because the HUD is generated.
5. `RotationTests` turns a pretend phone (`Phone.cs`) at six sizes, checks safe area, 48 dp and overlap, and writes pictures. Join them with `tools/rotation-sheet.ps1` and open both sheets. A new action also gets a rotation test.
6. Feel can only be judged on a real phone. Ask the user at most five short questions.

## Common mistakes

- Multiplying touch look by frame time. A drag is already a distance; that makes it change with frame rate.
- Fixed pixel sizes. They are tiny on a dense screen.
- Claiming the controls feel good from an editor test.

## Final check

Stick and movement tests pass, and the PROGRESS file says whether a real phone was used.
