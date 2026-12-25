# Realism brief

From the user, 2026-12-25. It comes before every other plan until the user says yes to the corner. No new features before that.

The graphics look like a cartoon and feel cheap. This is now the most important problem. Stop adding new features until it is fixed. Keep all gameplay code. Replace the art.

GOAL: photorealistic, like real life seen through a film camera. The player must feel they are standing there. Nothing may look like a toy, clay, plastic or low-poly art.

1. FIND THE CAUSE
Take screenshots on my phone settings. Write REALISM.md: list every object made from simple shapes or by code, every flat colour material, every missing texture map, and every default Unity look. Sort by how much of the screen each one fills.

2. NEW RULE FOR ALL VISIBLE ART
Never build visible models from cubes, cylinders or code. Use real scanned or professionally made assets only:
- Ground, snow, rock, concrete, metal, wood, plants, props: Quixel Megascans on Fab, Poly Haven, ambientCG.
- People: MetaHuman, reduced for phones, with proper gear and clothes.
- Movement: motion capture only, from Mixamo or a licensed pack.
- Weapons, hands, helicopter, vehicles: high quality game-ready models with full texture maps. Find 3 options for each with price, licence and link, and let me choose.
Check every licence on its official page and record it in ASSETS.md. Give me one shopping list with links and the exact folder for each download. I will download what needs my login.

3. REAL MATERIALS
- Every surface has colour, normal, roughness, metal and ambient shadow maps at real-world scale.
- Add age: dirt, scratches, rust, wet areas, footprints, melted snow, stains under windows. No clean surface, no bright pure colours, no visible texture repeat.
- Skin, cloth, glass, snow and metal must each react to light differently.

4. REAL LIGHT
- Linear colour space, HDR, filmic tonemapping. A real HDRI sky that matches the sun direction.
- Baked bounced light, Adaptive Probe Volumes, reflection probes in every area, contact shadows, ambient occlusion.
- Sky light is cold, sun is warm and low. Indoor areas are darker, and the eye adjusts when the player walks in or out.
- Thin haze with distance. Bloom very light.

5. REAL CAMERA AND BODY
- The player has a body, breathing, weight, footsteps and breath in cold air.
- Slight natural camera movement, exposure change, light grain. No strong blur, no thick vignette.
- Sound from the real place: wind, metal, distant radio, cloth, boots on snow.

6. REMOVE EVERYTHING CHEAP
- No emoji, cartoon icons, thick outlines, glossy buttons, rainbow colours, big rounded cards, bouncing text or default fonts.
- Thin white line icons from one set, one serious condensed font, dark see-through panels, one red accent. Show less.
- Weapon and item pictures are renders of our real 3D models.

7. PROVE IT IN ONE SMALL PLACE FIRST
Build one 15 by 15 metre corner: snow ground, one container, one concrete wall, one crate, the player's hands and rifle, one soldier. Finish it to final quality on my phone.
Then test it: put its screenshot beside a real photograph and beside the reference game. Write what gives it away as fake, fix it, and repeat at least five times.
Show me this corner and wait for my yes. Only then rebuild the rest of the map to the same standard.

8. KEEP IT FAST
Use LODs, texture atlases, ASTC, occlusion culling, baked shadows and dynamic resolution. Keep 30 FPS on Low and 60 FPS on Medium and above. Spend quality on what is close to the camera.

Use the beauty-corner, cinematic-lighting, visual-review, mobile-performance and asset-licence-check skills, and add one named realism-check. Never call it finished because the code works. It is finished when it looks real.
