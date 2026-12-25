using System.Collections.Generic;
using Game.Player;
using Game.Weapons;
using UnityEngine;

namespace Game.AI
{
    /// <summary>
    /// What a group shares: calls, cover places, and the right to shoot. All groups together keep to the same limit of shooters, so more enemies mean more places to watch, not more bullets.
    /// A group far away sleeps: its soldiers are switched off until the player comes near, and never appear in view.
    /// </summary>
    public sealed class Squad : MonoBehaviour
    {
        const int ShootersAtOnce = 2;
        const float LookEvery = 0.25f, TakeDistance = 1.5f, TooClose = 14f;

        [SerializeField] EnemyBrain[] members;
        [SerializeField] CoverMap cover;
        [SerializeField] PlayerMotor player;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] Rifle rifle;
        [SerializeField, Tooltip("1 hears a shot at the full distance. Walls make it less")] float hearing = 1f;
        [SerializeField, Tooltip("The group wakes when the player enters this box. No size: awake from the start")] Bounds wakeArea;
        [SerializeField, Tooltip("Rounds on each fallen enemy")] int roundsLeft = 15;

        static readonly List<Squad> all = new List<Squad>(8);
        public const int Sides = 6;
        static readonly int[] onSide = new int[Sides];
        static readonly EnemyBrain[] shooters = new EnemyBrain[ShootersAtOnce];

        Vector3 calledPlace;
        float callAt = float.MaxValue, nextLook;
        bool fighting, alarmed;
        int awake;

        public EnemyBrain[] Members => members;
        public CoverMap Cover => cover;
        public PlayerMotor Player => player;
        public bool PlayerAlive => playerHealth.Alive;
        public bool IsAwake => awake == members.Length;

        void Start()
        {
            bool sleeps = wakeArea.size.sqrMagnitude > 0f;
            foreach (EnemyBrain member in members) member.gameObject.SetActive(!sleeps);
            awake = sleeps ? 0 : members.Length;
        }

        void OnEnable()
        {
            all.Add(this);
            Noise.Heard += OnNoise;
            foreach (EnemyBrain member in members) member.enabled = true;
        }

        void OnDisable()
        {
            all.Remove(this);
            Noise.Heard -= OnNoise;
            foreach (EnemyBrain member in members)
            {
                if (member == null) continue;
                StopShooting(member);
                member.enabled = false;
            }
            fighting = alarmed = false;
            Tell();
        }

        void Update()
        {
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + LookEvery;
                if (awake < members.Length) TryWake(); else TakeRounds();
            }
            fighting = alarmed = false;
            for (int i = 0; i < members.Length; i++)
            {
                fighting |= members[i].InContact;
                alarmed |= members[i].Alarmed;
            }
            fighting &= PlayerAlive;
            Tell();
            if (Time.time < callAt) return;
            callAt = float.MaxValue;
            for (int i = 0; i < members.Length; i++) if (members[i].isActiveAndEnabled) members[i].Learn(calledPlace);
        }

        static void Tell()
        {
            bool fight = false, alarm = false;
            for (int i = 0; i < all.Count; i++) { fight |= all[i].fighting; alarm |= all[i].alarmed; }
            FightState.Active = fight;
            FightState.Alert = alarm;
        }

        /// <summary>One soldier at a time, so no frame has to do all the work.</summary>
        void TryWake()
        {
            Vector3 place = player.transform.position;
            if (awake == 0 && !wakeArea.Contains(place)) return;
            Transform next = members[awake].transform;
            if (CanBeSeen(next.position, place) && Vector3.Distance(next.position, place) > TooClose) return;
            next.gameObject.SetActive(true);
            awake++;
        }

        /// <summary>Switches on everybody at once, for tests and pictures.</summary>
        public void WakeAll()
        {
            foreach (EnemyBrain member in members) member.gameObject.SetActive(true);
            awake = members.Length;
        }

        bool CanBeSeen(Vector3 feet, Vector3 place)
        {
            Vector3 to = feet - place;
            if (Vector3.Angle(player.transform.forward, Vector3.ProjectOnPlane(to, Vector3.up)) > 62f) return false;
            Vector3 eye = place + Vector3.up * player.BodyHeight * 0.92f;
            return !Physics.Linecast(eye, feet + Vector3.up * 1.6f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore)
                || !Physics.Linecast(eye, feet + Vector3.up * 0.6f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore);
        }

        void TakeRounds()
        {
            if (!PlayerAlive) return;
            for (int i = 0; i < members.Length; i++)
            {
                EnemyBrain member = members[i];
                if (member.Alive || member.Searched || (member.transform.position - player.transform.position).sqrMagnitude > TakeDistance * TakeDistance) continue;
                member.Searched = true;
                rifle.Collect(roundsLeft);
            }
        }

        void OnNoise(Vector3 place, float radius)
        {
            radius *= hearing;
            for (int i = 0; i < members.Length; i++)
                if (members[i].isActiveAndEnabled && (members[i].transform.position - place).sqrMagnitude < radius * radius) members[i].Learn(place);
        }

        /// <summary>The others hear it after a moment.</summary>
        /// <returns>True for the first call, false when one is already on its way.</returns>
        public bool Call(Vector3 place, float delay)
        {
            calledPlace = place;
            if (callAt != float.MaxValue) return false;
            callAt = Time.time + delay;
            return true;
        }

        /// <summary>
        /// The side of the player with the fewest attackers, counted over all groups, so they come from different directions.
        /// Of equally empty sides it takes the one nearest to where he already is.
        /// </summary>
        public Vector3 FreeSide(EnemyBrain asker, Vector3 around)
        {
            System.Array.Clear(onSide, 0, Sides);
            for (int g = 0; g < all.Count; g++)
                foreach (EnemyBrain other in all[g].members)
                    if (other != asker && other.isActiveAndEnabled && other.Alarmed) onSide[SideOf(other.WantedPlace - around)]++;
            int mine = SideOf(asker.transform.position - around), best = mine;
            float bestScore = float.MaxValue;
            for (int i = 0; i < Sides; i++)
            {
                int turn = Mathf.Abs(i - mine);
                float score = onSide[i] + Mathf.Min(turn, Sides - turn) * 0.45f;
                if (score < bestScore) { bestScore = score; best = i; }
            }
            return Quaternion.Euler(0f, (best + 0.5f) * 360f / Sides, 0f) * Vector3.forward;
        }

        public static int SideOf(Vector3 away) => Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg, 360f) / (360f / Sides)) % Sides;

        public bool MayShoot(EnemyBrain asker)
        {
            int free = -1;
            for (int i = 0; i < shooters.Length; i++)
            {
                if (shooters[i] == asker) return true;
                if (shooters[i] == null) free = i;
            }
            if (free < 0) return false;
            shooters[free] = asker;
            return true;
        }

        public void StopShooting(EnemyBrain asker)
        {
            for (int i = 0; i < shooters.Length; i++) if (shooters[i] == asker) shooters[i] = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear()
        {
            all.Clear();
            System.Array.Clear(shooters, 0, shooters.Length);
        }
    }
}
