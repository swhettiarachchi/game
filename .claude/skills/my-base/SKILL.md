---
name: my-base
description: My Base and My Log in Silent Radar - the 3D barrack room, daily steps, updates with photos, Claire's answers and the photo wall. Use when changing the base room, its furniture or light, the log, the answers, the photo picker, or the screens of the first scene.
---

# My Base and My Log

| To change | Edit |
|---|---|
| Room, furniture, places, all screens | `Editor/BaseBuilder.cs`, then `tools/unity.ps1 -Action Base` |
| What a button does | `Home/HomeScreen.cs` |
| Saving, deleting, photos | `Home/PlayerLog.cs` |
| Daily steps | `Home/DayPlan.cs` |
| Answers and danger words | `Home/LogReplies.cs` |
| Phone photo picker | `Plugins/Android/PhotoPickerActivity.java`, `Editor/PhotoPickerManifest.cs`, `Home/PhotoPicker.cs` |

## Rules
- Everything stays on the phone. Nothing in the log is ever sent or written to the console.
- Missing a day costs nothing. No calories, weight or scores. Food is never good or bad.
- Hard day, low, or danger words: no task, no score. Danger words also drop the game tone and point to real help.
- At least 40 answers per type, none repeated within 14 days. Never pretend to have seen a photo.
- Android's automatic backup is off (`PhotoPickerManifest.cs`). Check `allowBackup` in the finished APK with aapt2.
- Delete and Delete all need two taps. After deleting, no file may still hold the words.
- The room must stay inside x -18..18, z 90..120, or the materials put snow on the furniture.

## Steps
1. Look at new scans first: `-Action Furniture` writes `Screenshots/furniture.jpg` (backs) and `furniture_front.jpg`. Fronts face +z.
2. Paint names out of textures with `tools/clean-logos.ps1`.
3. `-Action Base`, then `-Action Test` and `-Action PlayTest -Filter Game.Tests.HomeTests`.
4. Open the pictures in `Screenshots/base`: four pages at six sizes, and the four places.

## Common mistakes
- Joining a model takes only its first material group. Glass is better left out, but a laptop screen must be kept (`Scans.Panes`).
- `HomeLight` follows the phone's clock. Pictures need `Hold = true`, or they change with the hour.
- The enum is `UpdateType`: `LogType` belongs to Unity.

## Final check
All `LogTests` and `HomeTests` pass, pictures were opened, and the photo picker was tried on a real phone or named as not tested.
