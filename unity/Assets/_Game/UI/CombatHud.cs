using Game.Player;
using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Crosshair, ammunition, hit marker, damage direction, hurt edge and markers for enemies outside the view.</summary>
    [DefaultExecutionOrder(100)]
    public sealed class CombatHud : MonoBehaviour
    {
        static readonly Color Low = new Color(1f, 0.32f, 0.26f);
        static readonly Color Got = new Color(1f, 0.72f, 0.36f);
        static string[] numbers;

        [SerializeField] Rifle rifle;
        [SerializeField] PlayerHealth health;
        [SerializeField] Camera eye;
        [SerializeField] Canvas canvas;
        [SerializeField] TouchControls controls;
        [SerializeField] AutoShoot autoShoot;
        [SerializeField] CanvasGroup cross;
        [SerializeField, Tooltip("Right, up, left, down")] RectTransform[] crossBars;
        [SerializeField] Image dot;
        [SerializeField] CanvasGroup hitMarker;
        [SerializeField] Image[] hitBars;
        [SerializeField] Image hurtEdge;
        [SerializeField] RectTransform[] hurtArcs;
        [SerializeField] RectTransform[] edgeMarkers;
        [SerializeField, Tooltip("Turns towards the guard who begins to notice the player")] RectTransform noticeTurn;
        [SerializeField] Image noticeArc;
        [SerializeField] Text inGun, spare;
        [SerializeField] Image reloadRing;
        [SerializeField] Image[] fireFills;
        [SerializeField] AudioSource voice;
        [SerializeField] AudioClip hitSound, headSound, killSound, hurtSound, pickUpSound;

        Vector3[] hurtFrom;
        float[] hurtTime;
        CanvasGroup[] arcGroups;
        Image[] crossInk;
        float shownReady;
        int nextArc, shownGun = -1, shownSpare = -1;
        float hitTime, edge, gotTime;

        void Awake()
        {
            if (numbers == null)
            {
                numbers = new string[1000]; // made once, so counting rounds never makes garbage
                for (int i = 0; i < numbers.Length; i++) numbers[i] = i.ToString();
            }
            hurtFrom = new Vector3[hurtArcs.Length];
            hurtTime = new float[hurtArcs.Length];
            crossInk = System.Array.ConvertAll(crossBars, b => b.GetComponent<Image>());
            arcGroups = System.Array.ConvertAll(hurtArcs, a => a.GetComponent<CanvasGroup>());
        }

        void OnEnable()
        {
            rifle.TargetHit += OnTargetHit;
            health.Hurt += OnHurt;
            rifle.Collected += OnCollected;
        }

        void OnDisable()
        {
            rifle.TargetHit -= OnTargetHit;
            health.Hurt -= OnHurt;
            rifle.Collected -= OnCollected;
        }

        void OnTargetHit(bool head, bool killed)
        {
            hitTime = killed ? 0.32f : 0.16f;
            foreach (Image bar in hitBars) bar.color = killed ? Low : Color.white;
            voice.PlayOneShot(killed ? killSound : head ? headSound : hitSound, 0.7f);
            if (killed && head) voice.PlayOneShot(headSound, 0.6f);
        }

        void OnCollected()
        {
            gotTime = 1.2f;
            voice.PlayOneShot(pickUpSound, 0.7f);
        }

        void OnHurt(Vector3 direction)
        {
            hurtFrom[nextArc] = -Vector3.ProjectOnPlane(direction, Vector3.up);
            hurtTime[nextArc] = 1.4f;
            nextArc = (nextArc + 1) % hurtArcs.Length;
            edge = 1f;
            voice.PlayOneShot(hurtSound, 0.7f);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            float pixelsPerDegree = ScreenInfo.Size.y / canvas.scaleFactor / eye.fieldOfView;
            float ready = autoShoot.Ready;
            float gap = (5f + rifle.Spread * pixelsPerDegree) * Mathf.Lerp(1f, 0.6f, ready);
            if (!Mathf.Approximately(ready, shownReady))
            {
                // The crosshair closes and turns amber just before auto shoot fires
                shownReady = ready;
                foreach (Image bar in crossInk) bar.color = Color.Lerp(Color.white, Got, ready);
                dot.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 1.7f, ready);
            }
            crossBars[0].anchoredPosition = new Vector2(gap, 0f);
            crossBars[1].anchoredPosition = new Vector2(0f, gap);
            crossBars[2].anchoredPosition = new Vector2(-gap, 0f);
            crossBars[3].anchoredPosition = new Vector2(0f, -gap);
            cross.alpha = 1f - Mathf.Clamp01(rifle.Aim * 2f);
            SetAlpha(dot, Mathf.Clamp01(rifle.Aim * 3f - 2f));

            hitTime -= dt;
            hitMarker.alpha = Mathf.Clamp01(hitTime * 9f);

            edge = Mathf.MoveTowards(edge, 0f, dt * 1.6f);
            SetAlpha(hurtEdge, Mathf.Clamp01(Mathf.Max(edge * 0.45f, (0.6f - health.Part) * 1.4f)));
            for (int i = 0; i < hurtArcs.Length; i++)
            {
                hurtTime[i] -= dt;
                arcGroups[i].alpha = Mathf.Clamp01(hurtTime[i] * 2f);
                if (hurtTime[i] > 0f) hurtArcs[i].localRotation = Quaternion.Euler(0f, 0f, -Turn(hurtFrom[i]));
            }
            ShowAmmo();
            foreach (Image fill in fireFills) SetAlpha(fill, controls.Fire ? 0.45f : 0.16f);
            ShowEdgeMarkers();
            ShowNotice();
        }

        float Turn(Vector3 direction) => Vector3.SignedAngle(Vector3.ProjectOnPlane(eye.transform.forward, Vector3.up), direction, Vector3.up);

        void ShowAmmo()
        {
            if (shownGun != rifle.Ammo.InGun)
            {
                shownGun = rifle.Ammo.InGun;
                inGun.text = numbers[Mathf.Min(shownGun, numbers.Length - 1)];
                inGun.color = shownGun <= rifle.Ammo.Magazine / 5 ? Low : Color.white;
            }
            if (shownSpare != rifle.Ammo.Spare)
            {
                shownSpare = rifle.Ammo.Spare;
                spare.text = numbers[Mathf.Min(shownSpare, numbers.Length - 1)];
            }
            gotTime = Mathf.Max(0f, gotTime - Time.deltaTime);
            Color ink = Color.Lerp(Color.white, Got, gotTime);
            if (spare.color != ink) spare.color = ink;
            reloadRing.fillAmount = rifle.ReloadPart;
        }

        /// <summary>An arc that points at the guard and grows from pale to red until he is sure. It is the time left to hide.</summary>
        void ShowNotice()
        {
            float most = 0f;
            Vector3 place = Vector3.zero;
            for (int i = 0; i < Targets.All.Count; i++)
            {
                ITarget target = Targets.All[i];
                if (!target.Alive || target.Notice <= most) continue;
                most = target.Notice;
                place = target.AimPoint;
            }
            bool show = most > 0.02f;
            if (noticeTurn.gameObject.activeSelf != show) noticeTurn.gameObject.SetActive(show);
            if (!show) return;
            noticeTurn.localRotation = Quaternion.Euler(0f, 0f, -Turn(place - eye.transform.position));
            float width = Mathf.Lerp(14f, 80f, most);
            noticeArc.fillAmount = width / 360f;
            noticeArc.rectTransform.localRotation = Quaternion.Euler(0f, 0f, width * 0.5f);
            noticeArc.color = most < 0.5f ? Color.Lerp(Color.white, Got, most * 2f) : Color.Lerp(Got, Low, most * 2f - 1f);
        }

        void ShowEdgeMarkers()
        {
            const float Apart = 30f;
            int used = 0;
            float left = float.MaxValue, right = float.MaxValue;
            Vector2 size = (Vector2)ScreenInfo.Size / canvas.scaleFactor;
            Rect safe = ScreenInfo.SafeArea;
            var middle = (safe.center - (Vector2)ScreenInfo.Size * 0.5f) / canvas.scaleFactor;
            Vector2 half = safe.size / canvas.scaleFactor * 0.5f - Vector2.one * 22f;
            float tan = Mathf.Tan(eye.fieldOfView * 0.5f * Mathf.Deg2Rad);
            for (int i = 0; i < Targets.All.Count && used < edgeMarkers.Length; i++)
            {
                ITarget target = Targets.All[i];
                if (!target.Alive || !target.Fighting) continue;
                Vector3 local = eye.transform.InverseTransformPoint(target.AimPoint);
                if (local.z > 0f && Mathf.Abs(local.x) < local.z * tan * size.x / size.y) continue; // he is in the view
                float angle = Mathf.Atan2(local.x, local.z);
                // Along the sides of the screen: beside for an enemy at the side, lower for one behind
                float side = Mathf.Sign(angle), down = Mathf.InverseLerp(Mathf.PI * 0.35f, Mathf.PI, Mathf.Abs(angle));
                RectTransform marker = edgeMarkers[used++];
                if (!marker.gameObject.activeSelf) marker.gameObject.SetActive(true);
                float y = half.y * Mathf.Lerp(0.30f, 0f, down);
                // Never on top of each other: the next one goes below
                if (side < 0f) left = y = Mathf.Min(y, left - Apart); else right = y = Mathf.Min(y, right - Apart);
                marker.anchoredPosition = middle + new Vector2(side * half.x, y);
                marker.localScale = new Vector3(side, 1f, 1f);
            }
            for (int i = used; i < edgeMarkers.Length; i++) if (edgeMarkers[i].gameObject.activeSelf) edgeMarkers[i].gameObject.SetActive(false);
        }

        static void SetAlpha(Graphic graphic, float alpha)
        {
            Color colour = graphic.color;
            if (Mathf.Approximately(colour.a, alpha)) return;
            colour.a = alpha;
            graphic.color = colour;
        }
    }
}
