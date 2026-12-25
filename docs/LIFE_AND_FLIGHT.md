# Silent Radar: one connected game

**Improve my existing game. Do not start a new one.** Keep all working code, maps, weapons, missions, settings and saves. This file adds to the main prompt and the studio upgrade. Where they disagree, this file wins.

Add three things and connect them to what we have:

1. **Ground war to air war and back:** in the middle of a battle, the player runs to a parked helicopter, plane or jet, takes off, aims and shoots from the air, lands, gets out and continues the fight on foot.
2. **My Base:** a real 3D home that the player lives in, where the morning routine and daily habits happen.
3. **Character:** choices and conversations that show courage, humanity, discipline and respect.

**The loop that joins everything:** My Base, mission board, ground war, aircraft, land, ground war, back to My Base.

**The idea behind it:** the player is a new member of a fictional rescue and special operations team. What they do in real life builds their home. What they choose in missions shows who they are.

## 0. Connect to the existing game first

1. Commit to Git and tag it `before-connect`. Run the game and all tests. Fix what is broken.
2. Write `CONNECT.md`: what exists, what works, what is weak, and exactly where each new part joins.
3. Use one player character, one save file, one weapon system, one health system, one map system and one menu style for everything.
4. Old saves must still load. A player can still reach a fight in two taps.
5. Improve the current game before adding to it. Compare new screenshots with my reference images and fix the ten weakest points: hands and weapon, surfaces, light, enemy movement, buttons, menus, sound, hit feedback, explosions, loading time.

## 1. Think and research first

You have web access. Research these before building, and add findings with source links to `DESIGN.md`:

- What makes habits last, and which game rewards harm motivation
- Mental skills taught in military and sport psychology: small goals, mental rehearsal, self-talk, calm breathing, recovery
- Google Play rules for health features, photos, AI chat, alarms and notifications
- Touch flight controls that beginners like, and large world streaming on phones

Known findings to design around:

| Finding | What we do |
|---|---|
| Gamified activity programmes show a small to medium effect | Promise a helpful tool, never a new personality |
| Simple point systems can backfire | Reward meaning and progress. No punishment, no lost streaks |
| A clear plan works better than a wish | "After I wake up, I will drink water in the kitchen" |
| Games about helping others are linked with more helping, but researchers disagree on how strong this is | Build real kindness choices, and make no scientific claims |

## 2. Names and legal limits

- The team is fictional: **Aurora Unit**. Do not use "Navy SEAL", "SEAL", the trident, real military emblems, real units or real training names anywhere in the game, store page or images. They are protected marks and need a licence.
- In text, say "special operations style discipline".
- This is a global game. The team is international with a mainly American cast: different backgrounds, ages and body types. No single country's look, food or customs should dominate.
- Do not copy missions, maps, vehicles, names or music from any other game.

## 3. My Base and daily life

My Base is the home of the game, a real 3D place the player walks through. The quick menu stays, so a player who only wants missions never has to do the daily part.

| Room | What happens there |
|---|---|
| Bedroom | Wake-up, water, make the bed, evening check |
| Kitchen | Food, photos, simple meal ideas |
| Training yard | Movement and stretching |
| Armoury | The existing workbench and shooting range |
| Radar room | Calm breathing, plan of the day, mission board |
| Hangar | Aircraft, paint, flight lessons |
| Team room | Text conversations, the player's photo wall |

**It should feel alive**
- The base follows the player's real time, with changing weather. Morning in real life is morning in the game.
- Teammates have their own day. They eat, train, repair aircraft, joke, and remember what the player did.
- After the player adds a photo or finishes a step, the guide answers at once with one kind sentence and the next step.
- After about 45 minutes of play, a teammate suggests a break.

### Setup, under two minutes
1. Choose a wake-up time and the days.
2. Choose one goal: more energy, calmer mind, better focus, stronger body, kinder person.
3. Choose three small habits. Start small. Add more only after a good week.
4. For each habit, choose when, where and what comes before it.
5. Meet the guide, **Captain Claire Bennett**, the American commander of Aurora Unit. She is calm, warm and direct, and never shames the player.

### The morning mission, 5 to 15 minutes
A real morning plays like a mission. One step on screen at a time, spoken by the guide, with a short 3D scene in the base.

| Step | Real action | In the base |
|---|---|---|
| Wake up | Sit up, open the curtains or turn on a light | The base lights come on and the sun rises |
| Water | Drink a glass of water | The water system starts |
| Make the bed | Make the bed | The bunk room is tidy |
| Move | 3 to 10 minutes, at one of three levels, with a seated choice | The training yard opens |
| Calm | One minute of slow, comfortable breathing | The radar room goes quiet |
| Plan | Write today's one important job | It appears on the mission board |
| Kindness | Choose one small act for someone | The team wall lights up |

- **"What should I do now?"** One large button. The game gives one clear action, using the time, the player's plan, what is already done, and how they say they feel. It never gives a long list.
- Evening check, one minute: what went well, what was hard, what to try tomorrow.
- A weekly review with one gentle suggestion.

### Food
- The player can add a meal photo or tap simple tags: vegetables, fruit, protein, grains, water, home-cooked, treat.
- The guide replies with something kind and practical, such as "Good, there is protein and colour here. Water next."
- **Never show or ask for calories, weight, body size, fasting times or food scores. Never call food good, bad or cheating.** Never tell a player to skip or replace a meal.
- Offer simple meal ideas with common local food, chosen by the player's country. Start with a global set: oats, eggs, wholegrain toast, yoghurt, berries, banana, chicken, fish, beans, rice, salad, soup. Add local sets for the biggest player countries later.
- Let the player list foods they do not eat. Never suggest them. Say clearly that the game cannot check photos for allergies.

### Photos
- Photos are always optional. A tap gives the same reward, so nobody has to prove anything.
- Use the Android photo picker or the camera only at the moment of use. Do not ask for access to all photos.
- Photos stay on the phone. No upload, no sharing, no public wall. Remove location data. One button deletes them all.
- The player may place chosen photos on a wall inside their own base.
- In version 1, photos are a private diary. The game does not claim to understand them. See section 5 for later AI.

### Rewards
- Habits unlock base rooms, uniforms, music, stories and conversations. They never give weapon power.
- Missing a day costs nothing. The guide says: "Welcome back. Pick one step."
- Rest days count as progress. After the morning mission, the guide tells the player to put the phone down.
- At most three notifications a day, chosen by the player, and none late at night.

### Safety
- No extreme training: no breath holding, water challenges, ice baths, sleep loss, fasting, pain tests or punishment exercise.
- Before exercise: "Stop if you feel pain, dizzy or unwell. If you have a health condition, ask a doctor first."
- If a player writes that they want to hurt themselves, or shows signs of an eating problem, stop the game tone. Reply kindly, encourage them to contact someone they trust, show local help lines that have been checked, and never give a task or a score.
- Say clearly that this is not medical advice.

## 4. Character: courage, humanity, respect, discipline

Never test, label or score the player's personality. Show it through choices and how people respond.

**In missions**
- **Courage:** go back for a teammate, tell the truth to a commander, admit a mistake.
- **Humanity:** protect civilians, accept surrender, give first aid even to an enemy, finish a mission without killing when possible.
- **Respect:** listen before acting, keep promises, treat people as equals.
- **Discipline:** wait for the right moment, control fire, keep the plan when angry.

**Respect for women, shown naturally**
- Women are commanders, pilots, engineers, medics and enemies, with their own goals, humour and mistakes. They wear practical clothes and gear.
- They are never prizes, decoration or helpless victims.
- Everyday situations with real choices: a teammate is talked over in a meeting, someone will not stop following a woman at a harbour, a colleague gets the credit for her work. The player can listen, support, step in safely or get help.
- The same respect applies to every person, whatever their gender, faith, country or ability.

**How choices matter**
- People remember. They trust the player with better information, extra help and personal stories.
- No good or evil meter. After a mission, one teammate says one honest sentence about what they noticed.
- No speeches. If a scene feels like a lesson, rewrite it.

## 5. Talking with characters

**Version 1, offline and free**
- Text conversations with short replies to choose from, plus a box for typed words. Match typed text to a set of topics on the phone. If the game does not understand, the character says so naturally and offers choices.
- Six main characters, each with a clear way of speaking, a memory of important choices and at least 60 written lines for daily life.
- English first, in simple and natural American English. Prepare the text for translation, then add Spanish, Portuguese, German, Arabic, Hindi and other languages according to where players are.

**Version 2, optional AI chat, only after release**
- Before building, compare on-device and online models. Show me the monthly cost for 100, 1,000 and 10,000 daily players, and wait for my yes.
- Never put an API key in the app. Use a small server with daily limits per player.
- Ask for permission before any message or photo leaves the phone, and say who receives it.
- Adults only. Tell the player it is an AI. Add a report button on every reply, content filters and the safety rules in section 3.
- Characters stay friendly teammates. No romance, no claim to be a real person, no asking the player to stay longer.
- The game must work fully without AI.

## 6. Ground war, air war and back

### In the middle of a battle, with no loading screen
1. Aircraft stand parked in the battle area. The player runs to one and holds "Enter".
2. A short climb-in animation, engine start, and the camera moves into the seat. Enemies keep fighting and shoot at the aircraft.
3. Take off, fly, aim and shoot, or rescue people.
4. Land on pads, roads, fields, roofs or runways, depending on the aircraft.
5. Get out with the same weapons, ammunition, health and mission, and continue the ground war.

### Shooting from the air
- **Door gunner:** a teammate flies while the player aims and shoots from the open door. Build this first.
- **Pilot:** the player flies and shoots.
- Machine gun with heat, a few rockets, reload over time, and a marker that shows where to aim at a moving target.
- The auto shoot setting works in the air with the same rules.
- Clear marks for teammates and civilians. Weapons do not fire at them.

### The enemy answers
- Ground enemies run to cover, shoot back, call for help and use launchers with a clear warning sound. The player can dodge or use flares.
- Vehicles, fuel tanks and some buildings can be destroyed.
- Damage shows as smoke, alarms and harder steering. The player can land and repair, or jump with a parachute into the fight.

### Aircraft, build in this order

| Order | Aircraft | Main use | Where |
|---|---|---|---|
| 1 | Helicopter, player as door gunner | Support the team from above | Current map, with a larger area around it |
| 2 | Helicopter, player as pilot | Fly, fight, land anywhere flat, lift people | Current map |
| 3 | Small propeller plane | Scouting, supplies, light support | Norrhavn |
| 4 | Jet | Fast attack passes, interception over the sea | Norrhavn |

The first helicopter stands on the open ground north of the command building.

### Controls, portrait and landscape
- **Easy flight** is the default: left thumb for speed and height, right thumb for direction and aim. The aircraft levels itself, avoids sudden stalls and helps with landing.
- **Pro flight** gives full control.
- Clear signs for height, speed, damage and landing area. The landing guide turns green when it is safe.
- First-person and outside cameras. A comfort setting reduces camera roll.
- The first flight is a five-minute lesson with the pilot, **Lieutenant Noor Halden**. Nobody fails it.

### Norrhavn, the large region for the plane and jet
- An original island region, about 4 by 4 kilometres in the first version: snowy mountains, a harbour town, an airfield with a runway, the radar base, a forest, small islands.
- Load the world in tiles around the player, use simple distant versions, and keep numbers accurate far from the centre.
- Load detailed ground areas when the player slows down or comes close.

### Missions
- Hold the yard on foot, take the helicopter, break the attack from the air, land and rescue the last team
- Fly low under radar, land, enter a base on foot, escape by air
- Rescue hikers in a snowstorm
- Protect a hospital ship from drones
- Air race and landing challenges for fun

## 7. Order of work

| Step | Build | Move on only when |
|---|---|---|
| 1 | Section 0: check, connect and improve the current game | It looks clearly better and all old features work |
| 2 | Helicopter door gunner in the current map | Shooting from the air feels great on a phone |
| 3 | Player flies the helicopter, ground to air to ground | A new player takes off, fights, lands and gets out within five minutes |
| 4 | My Base with three habits, morning mission, "What should I do now?" | Ten people use it for seven days and tell us what helped |
| 5 | Food tags, private photo diary, base rooms | Works offline, photos never leave the phone |
| 6 | Text conversations and mission choices | Players can name a character they care about |
| 7 | Norrhavn, small plane, jet, parachute | Holds the frame rate while flying low |
| 8 | AI chat, if the cost and safety make sense | I said yes to the monthly cost |

Release the game to players after step 3 if it is stable, then add the rest as updates. The whole game must run from start to end after every step.

**Tests:** ground to helicopter to ground 100 times during a fight, save and load in the base, on the ground and after landing, old save files, alarm and time zone changes, missed days, phone restart, flight mode, photo deletion, denied permissions, enter and leave every aircraft 100 times, landing on slopes and roofs, rotation during flight, 30 minutes of flight without overheating.

**Reviews:** ask a doctor or psychologist, a woman player, and a native English speaker to read the relevant parts before release. Remind me when it is time.

## 8. My reference images

I will add images made with ChatGPT to `references/life-and-flight/`. Open each one, work out which scene it shows, and use it for light, mood, materials and shapes. If one is missing, follow the text here.

## Start now

1. Save this file in the project, replace any older version and link to it from `CLAUDE.md`.
2. Do section 0. Work in a branch named `connect-life-and-flight`.
3. Remove Sinhala from the first release, including the subtitles in the studio upgrade file.
4. Create skills only when needed: `connect-check`, `air-combat-feel`, `flight-feel`, `habit-design`, `wellbeing-safety`, `character-writing`, `world-streaming`, `privacy-check`.
5. Finish the research, update `DESIGN.md` and `PLAN.md`, then continue through section 7 without waiting for me.
6. Stop only for a purchase, a login, a licence, a third-party install, a file from me, a phone test or a decision marked "wait for my yes".
7. After each step, show me screenshots and tell me one next step in simple English.

---

# Additions from the user, 2026-12-25 (binding)

## Outfits, aircraft, people

- The team has two outfits: the rescue uniform for My Base, daily life and rescue missions, and the combat uniform for battles. Same people, faces, colours, boots and red sleeve line in both. The player changes in the armoury, and teammates change automatically before a mission.
- The white and red helicopter is only for rescue and never carries weapons. Battles use a dark grey helicopter and a dark grey fast jet. The white jet is only for travel scenes.
- Remove every cross symbol and all unreadable text seen in the images. Use a plain red line and our own simple team emblem.
- The woman with brown and grey hair is Captain Claire Bennett. The blonde woman is Lieutenant Noor Halden. The bearded man is the team medic.
- The island image is the main reference for Norrhavn: radar base on the west hill, harbour town in the south, airfield in the east, mountains in the north.

## My Log (build in step 5 of the work order, with the base rooms)

It extends the photo diary above. Use the existing save, menu style and guide. No second diary.

Add an update, in under 20 seconds
- One large "Add update" button in the bedroom, the kitchen, the team room and the quick menu.
- Up to 4 photos, a short text, or both. Photos are never required.
- Type: Morning, Food, Training, Study or work, Kindness, Win, Hard day. Feeling: great, good, okay, tired, low.
- Edit or delete any update at any time.

The game answers at once
- Captain Claire or a teammate replies with one personal sentence based on the type, feeling and words, then gives one clear next step: "What to do now".
- Use the time of day, the player's plan and what is already done. Never repeat the same reply within 14 days. At least 40 replies for each type.
- Without AI, the game cannot see what is in a photo. Never pretend that it can. Reply to the type and text only.
- For "Hard day" or "low", listen first. Offer rest, a calm minute or talking to someone they trust. No task and no score. Follow the safety rules.

See the progress
- A timeline by day with photos, text and feelings. Search and filter by type. Monthly view.
- Updates appear in the 3D base: photos on the wall, a tidier room, teammates who mention them later.
- Every Sunday, a "Week in review": best moments, habits done, one gentle idea, and a 20 second film made on the phone from the player's own photos with our music.

Share, only when the player chooses
- "Share" makes a clean picture card with the photo, one line of text and the game name, and opens the normal Android share menu. Preview first. Remove location data. Never share by itself.

Privacy and safety
- Everything stays on the phone. Android photo picker or camera only at that moment.
- Optional lock with the phone's fingerprint or PIN. Export all and delete all buttons. Warn that removing the game also removes the log, and offer a backup file.
- No calories, body weight, body comparison photos or scores for looks.

Later, not now: "Team feed". Friends join with a code and see only what a player shares, with simple reactions. First plan server cost, reporting, blocking, photo checks and age rules, show the plan and wait for the user's yes. No public feed for strangers.
