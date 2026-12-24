---
name: asset-licence-check
description: Check the licence of any model, texture, sound, font, music or animation before it enters the project, and record it in ASSETS.md. Use before every asset download or import.
---

# Asset licence check

1. Open the asset's own page, not a search result or a re-upload. Read the licence shown there.
2. Accept: CC0, or a licence that clearly allows commercial use inside a game. CC BY is allowed only if the credit goes in ASSETS.md and the credits screen.
3. Reject: NC (non-commercial), ND (no changes), "editorial use only", "personal use", unclear or missing licence, and anything ripped from a game.
4. Look at the content. Reject or clean real gun brands, logos, military insignia, and shapes copied from a known game.
5. If the page needs a login, stop and give the user the link and the exact target folder.
6. Add a row to ASSETS.md in the same commit: file, source link, author, licence, date checked, changes made.

## Common mistakes

- A site being "free" is not a licence. Sketchfab licences differ per model.
- Mixamo and the Unity Asset Store allow use inside a game, but not sharing the raw files. Keep the Git repository private if they are committed.
- A CC0 upload can still contain a brand the uploader did not own.

## Final check

Every file under `unity/Assets` that we did not make has a row in ASSETS.md.
