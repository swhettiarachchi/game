using System;
using Game.Player;
using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Shows the state of every play button: ready, pressed, busy, empty. Runs after the touch input, so a press is seen in the same frame.</summary>
    [DefaultExecutionOrder(90)]
    public sealed class HudButtons : MonoBehaviour
    {
        public static readonly Color Disc = new Color(0.03f, 0.045f, 0.065f, 0.58f), Pressed = new Color(0.62f, 0.68f, 0.76f, 0.62f), Red = new Color(0.80f, 0.10f, 0.09f, 0.88f);
        static readonly Color Ink = Color.white, Faint = new Color(1f, 1f, 1f, 0.35f), Empty = new Color(1f, 0.34f, 0.28f);

        [Serializable]
        public struct Look
        {
            public RectTransform area, look;
            public Image disc, icon;
        }

        [SerializeField] TouchControls controls;
        [SerializeField] Rifle rifle;
        [SerializeField] GrenadeThrower grenade;
        [SerializeField] PlayerMotor motor;
        [SerializeField, Tooltip("Fire, second fire, aim, crouch, jump, reload, grenade, sprint lock, auto, pause")] Look[] looks;
        [SerializeField, Tooltip("Hidden while auto shoot is on, when the player wants it")] TwoWayRect firePlace;
        [SerializeField] Image reloadRing, grenadeRing;
        [SerializeField] Sprite aimIcon, cancelIcon, crouchIcon, standIcon;

        void OnEnable() => controls.ButtonDown += Shake;
        void OnDisable() => controls.ButtonDown -= Shake;
        void Shake() => Haptics.Tick(false);

        void LateUpdate()
        {
            bool hide = ShootingChoice.HideFire && ShootingChoice.Shoot != ShootingChoice.Auto.Off;
            if (firePlace.Off != hide)
            {
                firePlace.Off = hide;
                firePlace.Apply(ScreenInfo.IsLandscape);
            }
            for (int i = 0; i < looks.Length; i++)
            {
                Look look = looks[i];
                bool held = controls.Held(look.area), on = i == 2 && rifle.Aiming || i == 8 && ShootingChoice.Shoot != ShootingChoice.Auto.Off;
                Color disc = held ? Pressed : i == 2 && rifle.Aiming ? Red : i == 7 && controls.SprintLocked ? Red : Disc, ink = Ink;
                if (i <= 1 && rifle.Ammo.InGun == 0) ink = Empty;
                else if (i == 5) ink = rifle.Reloading ? Faint : rifle.Ammo.InGun == 0 ? Empty : Ink;
                else if (i == 6 && grenade.Ready < 1f || i == 8 && !on) ink = Faint;
                if (look.disc.color != disc) look.disc.color = disc;
                if (look.icon.color != ink) look.icon.color = ink;
                float scale = held ? 0.90f : Mathf.MoveTowards(look.look.localScale.x, 1f, Time.unscaledDeltaTime * 1.4f);
                if (!Mathf.Approximately(look.look.localScale.x, scale)) look.look.localScale = new Vector3(scale, scale, 1f);
            }
            Swap(looks[2].icon, rifle.Aiming ? cancelIcon : aimIcon);
            Swap(looks[3].icon, motor.Current == PlayerMotor.Stance.Crouch ? standIcon : crouchIcon);
            reloadRing.fillAmount = rifle.ReloadPart;
            grenadeRing.fillAmount = grenade.Ready < 1f ? grenade.Ready : 0f;
        }

        static void Swap(Image image, Sprite sprite)
        {
            if (image.sprite != sprite) image.sprite = sprite;
        }
    }
}
