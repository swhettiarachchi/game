using Game.Player;
using Game.Weapons;
using UnityEngine;

namespace Game.AI
{
    /// <summary>What a group shares: calls, cover places, and how many may shoot at the same time.</summary>
    public sealed class Squad : MonoBehaviour
    {
        [SerializeField] EnemyBrain[] members;
        [SerializeField] CoverMap cover;
        [SerializeField] PlayerMotor player;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] int shootersAtOnce = 2;

        readonly EnemyBrain[] shooters = new EnemyBrain[4];
        Vector3 calledPlace;
        float callAt = float.MaxValue;

        public EnemyBrain[] Members => members;
        public CoverMap Cover => cover;
        public PlayerMotor Player => player;
        public bool PlayerAlive => playerHealth.Alive;

        void OnEnable()
        {
            Noise.Heard += OnNoise;
            foreach (EnemyBrain member in members) member.enabled = true;
        }

        void OnDisable()
        {
            Noise.Heard -= OnNoise;
            foreach (EnemyBrain member in members) if (member != null) member.enabled = false;
            FightState.Active = false;
        }

        void Update()
        {
            bool fight = false;
            for (int i = 0; i < members.Length; i++) fight |= members[i].InContact;
            FightState.Active = fight && PlayerAlive;
            if (Time.time < callAt) return;
            callAt = float.MaxValue;
            for (int i = 0; i < members.Length; i++) members[i].Learn(calledPlace);
        }

        void OnNoise(Vector3 place, float radius)
        {
            for (int i = 0; i < members.Length; i++)
                if ((members[i].transform.position - place).sqrMagnitude < radius * radius) members[i].Learn(place);
        }

        /// <summary>The others hear it after a moment.</summary>
        public void Call(Vector3 place, float delay)
        {
            calledPlace = place;
            if (callAt == float.MaxValue) callAt = Time.time + delay;
        }

        public bool MayShoot(EnemyBrain asker)
        {
            int free = -1;
            for (int i = 0; i < shootersAtOnce; i++)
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
    }
}
