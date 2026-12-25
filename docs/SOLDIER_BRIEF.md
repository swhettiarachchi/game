# The soldier must look real (user, 2026-12-25). No other features until he does.

First find the cause: model, skeleton, textures, shaders and their quality. A weak model is replaced, never repaired with effects.

1. **Hands.** Fitted tactical gloves with seams, padding, worn fingertips. Separate fingers that never pass through each other or the gun. Right palm on the grip, finger beside the trigger, on it only when firing. Left hand wraps the front, thumb on the side. Both locked to grip points with Animation Rigging (Two Bone IK) and a saved finger pose per weapon, while walking, aiming, turning, firing; correct while reloading. In one picture the hands held nothing: find why the gun was missing, fix it in every animation and distance level.
2. **Clothes.** Helmet, goggles, neck cover, winter field jacket with long sleeves, plate carrier, pouches, combat trousers with knee pads, heavy boots. No jeans, no rolled sleeves. White, cold grey, dark grey, one thin red line on the sleeve. Different materials must look different. Real folds, stitching, buckles, straps with thickness, snow and dirt on boots and knees. No stretched or blurred texture.
3. **Skin and face.** Scanned-quality head. Pores, colour changes, stubble, wet eyes, cold red nose and cheeks. Light passing through skin, less shine, no orange plastic. Blinking, breathing, small eye and face movement.
4. **Weapon.** High quality game-ready rifle and magazine, full PBR maps: worn metal edges, matte polymer, clean magazine, real glass. Real size. Stock touches the shoulder, eye in line with the sight.
5. **Stance and ground.** Motion-captured rifle stance, weight on both feet, knees slightly bent, shoulders forward, head behind the sight. Foot IK, contact shadow, pressed snow and footprints.
6. **Light.** Not everything brown: cold sky light, warm low sun, light edge round the body, ambient shade under arms, vest and chin.

Quality: 30,000 to 40,000 triangles for the nearest soldier, 10,000 to 15,000 for the rifle, 2K textures, LODs so 10 soldiers keep the frame rate.

Check: close pictures of face, both hands from two sides, chest, boots, full body front, side, back, and frames of walking, aiming, firing, reloading. List every fault, fix, repeat until none. Then show all pictures.

Free assets first. If no good free soldier or rifle exists: 3 options with picture, price, licence, link, and wait. Save the lessons in the skill `realistic-soldier`.

## Posture (every soldier)
1. Find the cause in this order and say which: avatar T-pose and mapping; model import rotation, scale, up; parent tilt (only Y allowed); animation from another skeleton, wrong root rotation, two layers fighting; aim or IK turning the hips; foot IK pulling the hips.
2. Hips level and above the middle of the feet. Spine straight, chest 5 to 10 degrees forward, never sideways. Feet shoulder width, one slightly in front, knees a little bent, toes forward or slightly out. Head level along the gun. Shoulders level.
3. Aim with upper spine, chest, arms and head only, spread over several bones. Over 60 degrees the feet step round.
4. On slopes and stairs the body stays upright; only feet and knees follow.
5. Motion-captured rifle moves made for the same skeleton: idle, walk, run, crouch, aim, fire, reload, hit. **Do not pose the body by code.**
6. Vertical line through the hips in front, side and back pictures of each move, on flat ground, slope and stairs. Fix every sideways lean over 3 degrees. An automatic test for it. Show the pictures.
