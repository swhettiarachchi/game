using System.Collections.Generic;
using System.Linq;
using Game.AI;
using Game.Mission;
using Game.Player;
using Game.Sound;
using Game.UI;
using Game.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using static Game.EditorTools.PlayerBuilder;

namespace Game.EditorTools
{
    /// <summary>Connects the rifle, its effects, the player and the enemies.</summary>
    public static class CombatBuilder
    {
        static readonly string[] Ways = { "forward", "forward right", "right", "backward right", "backward", "backward left", "left", "forward left" };

        public static void Build(Scenery scenery, MapData map, Transform world, Transform eye, Transform weapon, (string name, Vector3 from, Vector3 to, float hearing, bool rooms)[] groups = null)
        {
            SoundMaker.WriteAll();
            NameSurfaces(world);
            ShotEffects effects = Effects(scenery);
            var motor = eye.GetComponentInParent<PlayerMotor>();
            var controls = Object.FindFirstObjectByType<TouchControls>();
            Rifle rifle = ConnectRifle(eye, weapon, motor, controls, effects);

            var combat = controls.GetComponent<CombatHud>();
            Set(combat, "rifle", rifle);
            Set(combat, "health", motor.GetComponent<PlayerHealth>());
            Set(combat, "eye", eye.GetComponent<Camera>());
            Set(combat, "voice", Voice(controls.gameObject, 0f));
            Set(combat, "hitSound", SoundMaker.Get("hit"));
            Set(combat, "headSound", SoundMaker.Get("head hit"));
            Set(combat, "killSound", SoundMaker.Get("kill"));
            Set(combat, "pickUpSound", SoundMaker.Get("pick up"));
            Set(combat, "hurtSound", SoundMaker.Get("hurt"));

            var help = eye.gameObject.AddComponent<AimAssist>();
            Set(help, "controls", controls);
            Set(help, "rifle", rifle);

            var auto = eye.gameObject.AddComponent<AutoShoot>();
            Set(auto, "rifle", rifle);
            Set(auto, "motor", motor);
            Set(combat, "autoShoot", auto);
            var reload = eye.gameObject.AddComponent<AutoReload>();
            Set(reload, "rifle", rifle);
            Set(reload, "eye", eye.GetComponent<Camera>());

            Enemies(map, motor, rifle, effects, groups ?? GroupPlan);
            Sounds(motor, effects.GetComponent<StepSounds>());
        }

        static Object[] Clips(string name, int count) => Enumerable.Range(1, count).Select(i => (Object)SoundMaker.Get($"{name} {i}")).ToArray();

        static void Sounds(PlayerMotor motor, StepSounds steps)
        {
            var root = new GameObject("Sound");
            var around = root.AddComponent<Surroundings>();
            Set(around, "motor", motor);
            Set(around, "health", motor.GetComponent<PlayerHealth>());
            Set(around, "steps", steps);
            Set(around, "wind", Loop("Wind", "wind"));
            Set(around, "machines", Loop("Machines", "machines"));
            Set(around, "voice", Voice(root, 0f));
            AudioSource far = Voice(Blockout.Group("Far away", root.transform).gameObject, 0.8f);
            far.minDistance = 60f;
            Set(around, "far", far);
            SetAll(around, "farAway", new Object[] { SoundMaker.Get("far battle"), SoundMaker.Get("far metal") });
            Set(around, "heart", SoundMaker.Get("heart"));
            var music = root.AddComponent<MusicPlayer>();
            SetAll(music, "layers", new Object[] { Loop("Music calm", "music calm"), Loop("Music tension", "music tension"), Loop("Music combat", "music combat") });

            AudioSource Loop(string name, string clip)
            {
                AudioSource source = Voice(Blockout.Group(name, root.transform).gameObject, 0f);
                source.clip = SoundMaker.Get(clip);
                source.loop = true;
                source.volume = 0f;
                source.priority = 20; // never dropped when many shots sound at once
                return source;
            }
        }

        static Rifle ConnectRifle(Transform eye, Transform weapon, PlayerMotor motor, TouchControls controls, ShotEffects effects)
        {
            var rifle = motor.gameObject.AddComponent<Rifle>();
            Set(rifle, "settings", Settings<WeaponSettings>("Rifle"));
            Set(rifle, "inputSource", controls);
            Set(rifle, "motor", motor);
            Set(rifle, "view", eye.GetComponent<PlayerView>());
            Set(rifle, "controls", controls);
            Set(rifle, "effects", effects);
            Set(rifle, "muzzle", Point(weapon, "Muzzle", new Vector3(0f, -0.030f, 0.72f)));
            Set(rifle, "ejector", Point(weapon, "Ejector", new Vector3(0.028f, -0.018f, 0.05f)));
            var view = weapon.GetComponent<RifleView>();
            Set(view, "rifle", rifle);
            Set(view, "motor", motor);
            Set(view, "controls", controls);
            Set(view, "magazine", weapon.Find("Rifle magazine"));
            Set(view, "leftArm", weapon.Find("Left arm"));
            Set(view, "voice", Voice(weapon.gameObject, 0f));
            SetAll(view, "shots", Clips("rifle shot", 3));
            AudioSource ring = Voice(Blockout.Group("Ring", weapon).gameObject, 0f);
            ring.volume = 0.55f;
            Set(view, "ring", ring);
            Set(view, "ringOutside", SoundMaker.Get("tail outside"));
            Set(view, "ringInside", SoundMaker.Get("tail inside"));
            Set(view, "dry", SoundMaker.Get("dry click"));
            Set(view, "magazineOut", SoundMaker.Get("magazine out"));
            Set(view, "magazineIn", SoundMaker.Get("magazine in"));
            Set(view, "bolt", SoundMaker.Get("bolt"));
            return rifle;
        }

        // Group, the box in which the player wakes it (x, z, height), how well it hears, and whether it fights in rooms
        static readonly (string name, Vector3 from, Vector3 to, float hearing, bool rooms)[] GroupPlan =
        {
            ("Gate guard", Vector3.zero, Vector3.zero, 1f, false), ("Yard west", Vector3.zero, Vector3.zero, 1f, false),
            ("Yard east", new Vector3(-40f, -2f, 37f), new Vector3(40f, 20f, 200f), 1f, false),
            ("Rear patrol", new Vector3(-40f, -2f, 56f), new Vector3(40f, 20f, 89f), 1f, false),
            ("Ground floor", new Vector3(-40f, -2f, 68f), new Vector3(40f, 20f, 200f), 0.35f, true),
            ("Upper floor", new Vector3(-20f, -2f, 88f), new Vector3(20f, 20f, 122f), 0.3f, true),
            ("Escape", new Vector3(-40f, 6f, 90f), new Vector3(40f, 20f, 122f), 1f, false)
        };

        static void Enemies(MapData map, PlayerMotor motor, Rifle rifle, ShotEffects effects, (string name, Vector3 from, Vector3 to, float hearing, bool rooms)[] groups)
        {
            var root = new GameObject("Enemy groups");
            var cover = root.AddComponent<CoverMap>();
            WritePlaces(cover, map);
            var outside = Settings<EnemySettings>("Rifleman");
            var rooms = Settings<EnemySettings>("Rifleman in rooms");
            outside.coverSearch = 22f;
            EditorUtility.SetDirty(outside);
            rooms.closest = 4f; rooms.farthest = 24f; rooms.coverSearch = 14f; rooms.calmRange = 15f; rooms.sightRange = 30f; rooms.noticeNear = 0.4f;
            EditorUtility.SetDirty(rooms);
            int people = 0;
            foreach (var plan in groups)
            {
                if (!Soldiers.Groups.TryGetValue(plan.name, out List<Animator> group)) group = new List<Animator>(); // the Mixamo files are missing
                people += group.Count;
                var squad = Blockout.Group(plan.name, root.transform).gameObject.AddComponent<Squad>();
                Set(squad, "cover", cover);
                Set(squad, "player", motor);
                Set(squad, "playerHealth", motor.GetComponent<PlayerHealth>());
                Set(squad, "rifle", rifle);
                var data = new SerializedObject(squad);
                data.FindProperty("hearing").floatValue = plan.hearing;
                data.FindProperty("wakeArea").boundsValue = new Bounds((plan.from + plan.to) * 0.5f, plan.to - plan.from);
                data.ApplyModifiedPropertiesWithoutUndo();
                SetAll(squad, "members", group.Select(e => (Object)Enemy(e, plan.rooms ? rooms : outside, squad, effects)).ToArray());
            }
            Debug.Log($"[MapBuilder] {people} enemies in {groups.Length} groups");
        }

        static EnemyBrain Enemy(Animator person, EnemySettings settings, Squad squad, ShotEffects effects)
        {
            GameObject root = person.gameObject;
            bool low = root.name.Contains("crouching");
            var solid = root.GetComponent<CapsuleCollider>();
            solid.radius = 0.27f;
            solid.height = low ? 0.95f : 1.42f; // the head has its own shape
            solid.center = Vector3.up * solid.height * 0.5f;
            var heavy = root.AddComponent<Rigidbody>();
            heavy.isKinematic = true;

            Transform skull = person.GetBoneTransform(HumanBodyBones.Head);
            Transform head = Blockout.Group("Head area", skull);
            head.position = skull.position + skull.up * 0.08f;
            head.gameObject.layer = GameLayers.Soldier;
            var ball = head.gameObject.AddComponent<SphereCollider>();
            ball.radius = 0.135f / head.lossyScale.x;

            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = 0.35f;
            agent.height = 1.8f;
            agent.acceleration = 22f;
            agent.angularSpeed = 0f;
            agent.stoppingDistance = 0.1f;

            var body = root.AddComponent<EnemyBody>();
            Set(body, "animator", person);
            Set(body, "solid", solid);
            var data = new SerializedObject(body);
            data.FindProperty("low").boolValue = low;
            Strides(data.FindProperty("runs"), "run");
            Strides(data.FindProperty("walks"), "walk");
            data.ApplyModifiedPropertiesWithoutUndo();

            var health = root.AddComponent<EnemyHealth>();
            Set(health, "settings", settings);
            Set(health, "body", body);
            SetAll(health, "solids", new Object[] { solid, ball });
            foreach (GameObject part in new[] { root, head.gameObject })
            {
                var area = part.AddComponent<HitArea>();
                Set(area, "owner", health);
                var areaData = new SerializedObject(area);
                areaData.FindProperty("head").boolValue = part != root;
                areaData.ApplyModifiedPropertiesWithoutUndo();
            }

            var gun = root.AddComponent<EnemyGun>();
            Set(gun, "settings", settings);
            Set(gun, "effects", effects);
            Set(gun, "muzzle", Point(root.GetComponentsInChildren<Transform>().First(t => t.name == "Rifle in hands"), "Muzzle", new Vector3(0f, -0.030f, 0.72f)));

            var brain = root.AddComponent<EnemyBrain>();
            Set(brain, "settings", settings);
            Set(brain, "agent", agent);
            Set(brain, "body", body);
            Set(brain, "health", health);
            Set(brain, "gun", gun);
            Set(brain, "squad", squad);
            if (Soldiers.Patrols.TryGetValue(person.transform, out Vector3 patrol))
            {
                var path = new NavMeshPath();
                if (!NavMesh.CalculatePath(person.transform.position, patrol, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) throw new System.InvalidOperationException($"No way to {patrol} for a patrol");
                var walk = new SerializedObject(brain);
                walk.FindProperty("patrols").boolValue = true;
                walk.FindProperty("patrolTo").vector3Value = patrol;
                walk.ApplyModifiedPropertiesWithoutUndo();
            }
            return brain;
        }

        static void Strides(SerializedProperty list, string gait)
        {
            list.arraySize = Ways.Length;
            for (int i = 0; i < Ways.Length; i++)
            {
                string move = $"{gait} {Ways[i]}";
                AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath($"{SoldierImport.Folder}/Moves/{move}.fbx").OfType<AnimationClip>().First(c => c.name == move);
                float speed = Vector3.ProjectOnPlane(clip.averageSpeed, Vector3.up).magnitude;
                if (speed < 0.5f || speed > 9f) throw new System.InvalidOperationException($"{move} walks at {speed} m/s");
                list.GetArrayElementAtIndex(i).FindPropertyRelative("move").stringValue = move;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("speed").floatValue = speed;
                if (i == 0) Debug.Log($"[MapBuilder] {move}: {speed:0.00} m/s");
            }
        }

        /// <summary>Both long sides of every low barrier, and both sides of every corner of containers and high walls.</summary>
        static void WritePlaces(CoverMap cover, MapData map)
        {
            var places = new List<(Vector3 hide, Vector3 shoot, bool low)>();
            foreach (MapData.Block b in map.cover)
                if (b.h < 1.4f) Low(b.x, b.z, b.w, b.d); else Corners(b.x, b.z, b.w, b.d);
            foreach (MapData.Container c in map.containers)
            {
                bool turned = Mathf.Abs(c.rot - 90f) < 1f;
                Corners(c.x, c.z, turned ? map.container.width : c.length, turned ? c.length : map.container.width);
            }
            foreach (var (name, alongZ, line, centre, width, floor) in MapBuilder.Doors) Door(alongZ, line, centre, width, floor);
            var data = new SerializedObject(cover);
            SerializedProperty list = data.FindProperty("places");
            list.arraySize = places.Count;
            for (int i = 0; i < places.Count; i++)
            {
                SerializedProperty place = list.GetArrayElementAtIndex(i);
                place.FindPropertyRelative("hide").vector3Value = places[i].hide;
                place.FindPropertyRelative("shoot").vector3Value = places[i].shoot;
                place.FindPropertyRelative("low").boolValue = places[i].low;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log($"[MapBuilder] {places.Count} cover places, {places.Count(p => p.low)} of them low");

            void Low(float x, float z, float w, float d)
            {
                bool wide = w >= d;
                float length = wide ? w : d, off = (wide ? d : w) * 0.5f + 0.55f;
                int count = Mathf.Max(1, Mathf.FloorToInt(length / 1.6f));
                for (int i = 0; i < count; i++)
                    foreach (int side in new[] { -1, 1 })
                    {
                        float along = (i + 0.5f) / count * length - length * 0.5f;
                        var p = new Vector3(x + (wide ? along : side * off), 0f, z + (wide ? side * off : along));
                        Add(p, p, true);
                    }
            }

            void Corners(float x, float z, float w, float d)
            {
                foreach (bool alongX in new[] { true, false })
                    foreach (int side in new[] { -1, 1 })
                        foreach (int end in new[] { -1, 1 })
                        {
                            float half = (alongX ? w : d) * 0.5f, off = side * ((alongX ? d : w) * 0.5f + 0.6f);
                            float inside = end * Mathf.Max(0f, half - 0.55f), outside = end * (half + 0.6f);
                            Vector3 P(float along) => new Vector3(x + (alongX ? along : off), 0f, z + (alongX ? off : along));
                            Add(P(inside), P(outside), false);
                        }
            }

            // Beside a doorway, on both sides of the wall
            void Door(bool alongZ, float line, float centre, float width, float floor)
            {
                foreach (int side in new[] { -1, 1 })
                    foreach (int end in new[] { -1, 1 })
                    {
                        Vector3 P(float along) => alongZ ? new Vector3(line + side * 0.62f, floor, centre + along) : new Vector3(centre + along, floor, line + side * 0.62f);
                        Add(P(end * (width * 0.5f + 0.75f)), P(end * (width * 0.5f - 0.35f)), false);
                    }
            }

            void Add(Vector3 hide, Vector3 shoot, bool low)
            {
                if (hide.z < 36f) return; // the forest belongs to the player's side
                if (NavMesh.SamplePosition(hide, out NavMeshHit a, 0.4f, NavMesh.AllAreas) && NavMesh.SamplePosition(shoot, out NavMeshHit b, 0.4f, NavMesh.AllAreas)
                    && Mathf.Abs(a.position.y - hide.y) < 0.5f && Mathf.Abs(b.position.y - shoot.y) < 0.5f && !NavMesh.Raycast(a.position, b.position, out _, NavMesh.AllAreas)) places.Add((a.position, b.position, low));
            }
        }

        static void NameSurfaces(Transform world)
        {
            foreach (Collider solid in world.GetComponentsInChildren<Collider>())
            {
                string name = solid.name;
                SurfaceKind? kind = name.StartsWith("Container") || name == "Fence" || name.Contains("Stairs") ? SurfaceKind.Metal
                    : name == "Ground" ? SurfaceKind.Snow : name.Contains("rock") ? SurfaceKind.Rock : name == "high wall" || (name == "Solid" && solid.bounds.size.x < 0.6f) ? SurfaceKind.Wood : (SurfaceKind?)null;
                if (kind == null) continue;
                var data = new SerializedObject(solid.gameObject.AddComponent<Surface>());
                data.FindProperty("kind").intValue = (int)kind.Value;
                data.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static ShotEffects Effects(Scenery scenery)
        {
            var root = new GameObject("Shot effects");
            var effects = root.AddComponent<ShotEffects>();
            ParticleSystem flash = System("Flash", "MuzzleFlash", 40, 0.045f, 0f, Color.white);
            Set(effects, "flash", flash);

            ParticleSystem smoke = System("Gun smoke", "ShotDust", 60, 0.7f, -0.05f, new Color(0.62f, 0.60f, 0.64f, 0.16f));
            var m = smoke.main; m.startSize = 0.12f;
            Grow(smoke, 5f);
            Set(effects, "gunSmoke", smoke);

            ParticleSystem tracer = System("Tracers", "Tracer", 60, 0.3f, 0f, Color.white);
            m = tracer.main; m.startSize = 0.045f;
            var look = tracer.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Stretch;
            look.velocityScale = 0.012f;
            look.lengthScale = 1f;
            Set(effects, "tracer", tracer);

            ParticleSystem shell = System("Shells", "Brass", 40, 1.1f, 1.1f, Color.white);
            m = shell.main; m.startSize = 1f; m.startRotation3D = true;
            look = shell.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Mesh;
            var kit = new MeshKit();
            kit.Tube(new Vector3(0f, 0f, -0.020f), new Vector3(0f, 0f, 0.020f), 0.0050f, 0.0045f, 7);
            look.mesh = scenery.Keep(kit.ToMesh("Shell"));
            Set(effects, "shell", shell);

            ParticleSystem dust = System("Impact dust", "ShotDust", 160, 0.75f, 0.12f, Color.white);
            Grow(dust, 3.4f);
            var limit = dust.limitVelocityOverLifetime; limit.enabled = true; limit.limit = 0.25f; limit.dampen = 0.14f;
            Set(effects, "dust", dust);

            ParticleSystem sparks = System("Impact sparks", "Tracer", 120, 0.22f, 0.8f, Color.white);
            m = sparks.main; m.startSize = 0.014f;
            look = sparks.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Stretch;
            look.velocityScale = 0.03f;
            Set(effects, "sparks", sparks);

            var voices = new Object[10];
            for (int i = 0; i < voices.Length; i++) voices[i] = Voice(Blockout.Group($"Voice {i}", root.transform).gameObject, 1f);
            SetAll(effects, "voices", voices);
            SetAll(effects, "enemyShots", Clips("enemy shot", 2));
            SetAll(effects, "passes", Clips("bullet pass", 2));
            Set(effects, "radio", SoundMaker.Get("radio call"));
            var feet = new Object[5];
            for (int i = 0; i < feet.Length; i++)
            {
                AudioSource foot = Voice(Blockout.Group($"Foot {i}", root.transform).gameObject, 1f);
                foot.minDistance = 2.5f;
                foot.maxDistance = 30f;
                foot.priority = 200;
                feet[i] = foot;
            }
            SetAll(effects, "stepVoices", feet);
            var steps = root.AddComponent<StepSounds>();
            SetAll(steps, "clips", new[] { "concrete", "metal", "wood", "snow", "rock" }.SelectMany(n => Clips($"step {n}", StepSounds.Each)).ToArray());
            Set(effects, "steps", steps);
            SetAll(effects, "impacts", new[] { "concrete", "metal", "wood", "snow", "rock" }.Select(n => (Object)SoundMaker.Get($"impact {n}")).ToArray());
            var colours = new[] { new Color(0.42f, 0.38f, 0.40f, 0.75f), new Color(0.24f, 0.22f, 0.24f, 0.5f), new Color(0.34f, 0.24f, 0.17f, 0.75f), new Color(0.72f, 0.70f, 0.82f, 0.9f), new Color(0.30f, 0.26f, 0.28f, 0.75f) };
            var data = new SerializedObject(effects);
            SerializedProperty list = data.FindProperty("dustColours");
            list.arraySize = colours.Length;
            for (int i = 0; i < colours.Length; i++) list.GetArrayElementAtIndex(i).colorValue = colours[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            return effects;

            ParticleSystem System(string name, string material, int most, float life, float gravity, Color colour)
            {
                ParticleSystem p = Scenery.Particles(name, material, root.transform, Vector3.zero);
                var main = p.main;
                main.playOnAwake = true; main.loop = true; main.maxParticles = most; main.startLifetime = life; main.startSpeed = 0f; main.startColor = colour;
                main.gravityModifier = gravity; main.simulationSpace = ParticleSystemSimulationSpace.World;
                var emission = p.emission; emission.enabled = false;
                var shape = p.shape; shape.enabled = false;
                return p;
            }

            void Grow(ParticleSystem p, float to)
            {
                var size = p.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, to));
                var colour = p.colorOverLifetime; colour.enabled = true;
                var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
                colour.color = g;
            }
        }

        static AudioSource Voice(GameObject holder, float space)
        {
            var voice = holder.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = space;
            voice.minDistance = 7f;
            voice.maxDistance = 140f;
            voice.dopplerLevel = 0f;
            return voice;
        }

        static Transform Point(Transform parent, string name, Vector3 at)
        {
            Transform point = Blockout.Group(name, parent);
            point.localPosition = at;
            point.localRotation = Quaternion.identity;
            return point;
        }

        static T Settings<T>(string name) where T : ScriptableObject
        {
            string path = $"Assets/_Game/Settings/{name}.asset";
            var settings = AssetDatabase.LoadAssetAtPath<T>(path);
            if (settings != null) return settings;
            settings = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(settings, path);
            return settings;
        }
    }
}
