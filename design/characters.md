# Characters: allied squad and enemy squad

Source: Mixamo (Adobe). The user chose it on 2026-12-25 and signs in by hand.
Target folder: `unity/Assets/_Game/Art/Characters/Mixamo/` (not in Git, see below).

## Plan

- One or two Mixamo body models with a face, shared by both squads, so one skeleton and one animation set serve everybody.
- Uniform colours, helmet, goggles, chest rig, backpack and red bands are our own meshes and materials, fixed to the bones.
- Check every body before download: no real insignia, flag, unit name or gun brand. No likeness of a known game character.

| Squad | Reference | Own additions |
|---|---|---|
| Allied | `references/16_allied_squad-advance.webp` | Light grey-green camouflage, helmet, amber goggles, half mask, green chest rig, radio backpack, no red |
| Enemy | `references/15_enemies_squad-advance.webp` | Near-black clothes, red bands on both arms, hood and scarf or dark helmet |

## Animations needed

The names here say what we need. The real Mixamo names must be read on the site; they were not checked yet.

| Need | For |
|---|---|
| Rifle idle, aiming | Standing guard, shooting |
| Rifle walk, run, sprint forward | Patrol, attack, squad advance |
| Rifle strafe left and right, walk back | Flanking, retreat |
| Rifle crouch idle, crouch walk | Cover |
| Fire rifle, reload | Combat |
| Hit reaction, two deaths | Hit feedback |
| Throw grenade, hand signal | Phase 3 |
| Sitting | Helicopter in the opening cutscene |

Download settings: FBX for Unity, 30 frames per second. Body once with skin, animations without skin. Moving clips "in place".

## Licence, checked 2026-12-25

- Adobe's Mixamo FAQ (read through search results; the page itself refused our reader): characters and animations are royalty free for personal, commercial and non-profit projects, video games included.
- Adobe staff answers on the Adobe forum (2017): do not hand out the files in a form that others can easily open and extract. So raw FBX files stay out of Git, and only go into the built game.
- Do not use them to train machine-learning models.
- Not available for Enterprise and Federated IDs, or for accounts with a country code from China. A normal Adobe account is needed.
- Still to do: the user reads any terms Adobe shows at sign-in.

Links: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html and
https://community.adobe.com/questions-696/mixamo-faq-licensing-royalties-ownership-eula-and-tos-589400
