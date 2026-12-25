using System;
using Game.Player;
using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The two guns with their rounds, and the health bar below. A tap on a card takes that gun.</summary>
    public sealed class WeaponCards : MonoBehaviour
    {
        static readonly Color Low = new Color(1f, 0.32f, 0.26f), Active = new Color(0.10f, 0.13f, 0.17f, 0.72f), Quiet = new Color(0.03f, 0.045f, 0.065f, 0.38f);

        [Serializable]
        public struct Card
        {
            public RectTransform area;
            public Image back, gun, line;
            public Text inGun, spare;
            public CanvasGroup group;
        }

        [SerializeField] TouchControls controls;
        [SerializeField] Rifle rifle;
        [SerializeField] PlayerHealth health;
        [SerializeField] Card[] cards;
        [SerializeField] Image healthBar, healthLoss;
        [SerializeField] Text healthNumber;

        readonly int[] gun = { -1, -1 }, spare = { -1, -1 };
        int shownHealth = -1, shownSlot = -1;
        float loss = 1f, got;
        static string[] numbers;

        /// <summary>Text for a number. Made once, so counting never makes garbage.</summary>
        public static string Words(int number)
        {
            if (numbers == null)
            {
                numbers = new string[1000];
                for (int i = 0; i < numbers.Length; i++) numbers[i] = i.ToString();
            }
            return numbers[Mathf.Clamp(number, 0, numbers.Length - 1)];
        }

        void OnEnable() => rifle.Collected += OnCollected;
        void OnDisable() => rifle.Collected -= OnCollected;
        void OnCollected() => got = 1.2f;

        void LateUpdate()
        {
            got = Mathf.Max(0f, got - Time.deltaTime);
            for (int i = 0; i < cards.Length; i++)
            {
                Ammo ammo = rifle.AmmoOf(i);
                Card card = cards[i];
                if (gun[i] != ammo.InGun)
                {
                    gun[i] = ammo.InGun;
                    card.inGun.text = Words(ammo.InGun);
                    card.inGun.color = ammo.InGun <= ammo.Magazine / 5 ? Low : Color.white;
                }
                if (spare[i] != ammo.Spare) card.spare.text = Words(spare[i] = ammo.Spare);
                float scale = controls.Held(card.area) ? 0.94f : 1f;
                if (card.back.rectTransform.localScale.x != scale) card.back.rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
            Color ink = Color.Lerp(new Color(1f, 1f, 1f, 0.7f), Color.white, got);
            if (cards[0].spare.color != ink) cards[0].spare.color = ink;
            if (shownSlot != rifle.Slot)
            {
                shownSlot = rifle.Slot;
                for (int i = 0; i < cards.Length; i++)
                {
                    bool now = i == shownSlot;
                    cards[i].back.color = now ? Active : Quiet;
                    cards[i].line.enabled = now;
                    cards[i].group.alpha = now ? 1f : 0.62f;
                }
            }
            float part = health.Part;
            loss = part > loss ? part : Mathf.MoveTowards(loss, part, Time.deltaTime * 0.5f);
            if (healthBar.fillAmount != part) healthBar.fillAmount = part;
            if (healthLoss.fillAmount != loss) healthLoss.fillAmount = loss;
            int points = Mathf.CeilToInt(health.Health);
            if (points == shownHealth) return;
            shownHealth = points;
            healthNumber.text = Words(points);
            healthBar.color = part < 0.35f ? Low : Color.white;
        }
    }
}
