using Game.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The page where the player moves, resizes and fades every button. A place on top of another button or outside the screen is refused.</summary>
    public sealed class LayoutEditor : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        const float Smallest = 48f, Largest = 1.5f, Slack = 1f;

        [SerializeField] Canvas canvas;
        [SerializeField] RectTransform safe;
        [SerializeField] TwoWayRect[] parts;
        [SerializeField] RectTransform frame;
        [SerializeField] Text chosenName;
        [SerializeField] Button smaller, larger, fainter, stronger, reset;
        [SerializeField] Button[] slots;
        [SerializeField] Color chosenFill = Color.white, normalFill = new Color(1f, 1f, 1f, 0.14f), chosenText = new Color(0.07f, 0.09f, 0.13f);

        TwoWayRect chosen;
        HudLayout.Spot before;
        Vector2 from;
        bool dragging, wide;

        public TwoWayRect Chosen => chosen;
        Camera Eye => canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        void Awake()
        {
            smaller.onClick.AddListener(() => Resize(-0.1f));
            larger.onClick.AddListener(() => Resize(0.1f));
            fainter.onClick.AddListener(() => Fade(-0.15f));
            stronger.onClick.AddListener(() => Fade(0.15f));
            reset.onClick.AddListener(ResetAll);
            for (int i = 0; i < slots.Length; i++)
            {
                int number = i;
                slots[i].onClick.AddListener(() => Use(number));
            }
        }

        void OnEnable()
        {
            wide = ScreenInfo.IsLandscape;
            chosen = null;
            Show("Tap a button, then drag it");
        }

        void OnDisable() => dragging = false;

        void Update()
        {
            if (wide == ScreenInfo.IsLandscape) return;
            // The phone was turned: the other direction has its own places
            wide = ScreenInfo.IsLandscape;
            dragging = false;
            chosen = null;
            Show("Tap a button, then drag it");
        }

        public void OnPointerDown(PointerEventData data) => Pick(data.position);
        public void OnDrag(PointerEventData data) => DragTo(data.position);
        public void OnPointerUp(PointerEventData data) => Drop();

        public void Pick(Vector2 screen)
        {
            chosen = null;
            foreach (TwoWayRect part in parts)
                if (part.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)part.transform, screen, Eye)) chosen = part;
            dragging = chosen != null;
            if (dragging)
            {
                before = HudLayout.Get(chosen.name, wide);
                from = Local(screen);
            }
            Show(chosen != null ? chosen.name : "Tap a button, then drag it");
        }

        public void DragTo(Vector2 screen)
        {
            if (!dragging) return;
            HudLayout.Spot spot = before;
            spot.move = before.move + Local(screen) - from;
            Put(spot);
        }

        public void Drop()
        {
            if (!dragging) return;
            dragging = false;
            Finish();
        }

        public void Resize(float step)
        {
            if (chosen == null) return;
            before = HudLayout.Get(chosen.name, wide);
            Vector2 size = ((RectTransform)chosen.transform).sizeDelta;
            HudLayout.Spot spot = before;
            spot.scale = Mathf.Clamp(before.scale + step, Mathf.Min(1f, Smallest / Mathf.Min(size.x, size.y)), Largest);
            Put(spot);
            Finish();
        }

        public void Fade(float step)
        {
            if (chosen == null) return;
            before = HudLayout.Get(chosen.name, wide);
            HudLayout.Spot spot = before;
            spot.alpha = Mathf.Clamp(before.alpha + step, 0.25f, 1f);
            Put(spot);
            Finish();
        }

        public void ResetAll()
        {
            HudLayout.Reset(wide);
            ApplyAll();
            chosen = null;
            Show("Back to the normal places");
        }

        public void Use(int number)
        {
            HudLayout.Slot = number;
            ApplyAll();
            chosen = null;
            Show($"Layout {number + 1}");
        }

        void ApplyAll() { foreach (TwoWayRect part in parts) part.Apply(wide); }

        void Put(HudLayout.Spot spot)
        {
            HudLayout.Keep(spot);
            chosen.Apply(wide);
            Show(chosen.name);
        }

        void Finish()
        {
            string problem = Problem(chosen);
            if (problem != null) { HudLayout.Keep(before); chosen.Apply(wide); }
            HudLayout.Save();
            Show(problem ?? chosen.name);
        }

        string Problem(TwoWayRect part)
        {
            Rect area = Area(part), screen = safe.rect;
            if (area.xMin < screen.xMin - Slack || area.yMin < screen.yMin - Slack || area.xMax > screen.xMax + Slack || area.yMax > screen.yMax + Slack) return "Keep it on the screen";
            area = new Rect(area.position + Vector2.one * Slack, area.size - Vector2.one * Slack * 2f);
            foreach (TwoWayRect other in parts)
                if (other != part && other.gameObject.activeInHierarchy && Area(other).Overlaps(area)) return "Buttons cannot overlap";
            return null;
        }

        /// <summary>The touch area in the space of the safe area.</summary>
        Rect Area(TwoWayRect part)
        {
            var rect = (RectTransform)part.transform;
            Vector2 size = rect.rect.size * rect.localScale.x, middle = safe.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
            return new Rect(middle - size * 0.5f, size);
        }

        Vector2 Local(Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, screen, Eye, out Vector2 point);
            return point;
        }

        void Show(string words)
        {
            chosenName.text = words;
            frame.gameObject.SetActive(chosen != null);
            if (chosen != null)
            {
                var rect = (RectTransform)chosen.transform;
                frame.position = rect.TransformPoint(rect.rect.center);
                frame.sizeDelta = rect.rect.size * rect.localScale.x;
            }
            for (int i = 0; i < slots.Length; i++)
            {
                bool now = i == HudLayout.Slot;
                slots[i].image.color = now ? chosenFill : normalFill;
                slots[i].GetComponentInChildren<Text>(true).color = now ? chosenText : Color.white;
            }
        }
    }
}
