using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.AI
{
    /// <summary>The feel test: sends a new guard some seconds after the last one fell, and opens the way to the mission.</summary>
    public sealed class FeelRoom : MonoBehaviour
    {
        [SerializeField, Tooltip("A switched-off group with one guard. Copied for every new guard")] Squad template;
        [SerializeField] PlayerMotor player;
        [SerializeField] float nextGuardAfter = 8f;
        [SerializeField, Tooltip("Behind this line the mission begins")] float exitLine;
        [SerializeField] string mission = "LastSignal";

        Squad now;
        float fellAt = -1f;
        bool leaving;

        public EnemyBrain Guard => now.Members[0];

        void Awake() => Send();

        void Update()
        {
            if (!leaving && player.transform.position.z > exitLine)
            {
                leaving = true;
                SceneManager.LoadSceneAsync(mission);
                return;
            }
            if (Guard.Alive) return;
            if (fellAt < 0f) fellAt = Time.time;
            else if (Time.time > fellAt + nextGuardAfter) Send();
        }

        void Send()
        {
            if (now != null) Destroy(now.gameObject);
            fellAt = -1f;
            now = Instantiate(template, template.transform.parent);
            now.gameObject.SetActive(true);
        }
    }
}
