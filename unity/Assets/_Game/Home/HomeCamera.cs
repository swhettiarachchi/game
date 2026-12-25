using Game.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Home
{
    /// <summary>Walks between the places of the base and looks round with a drag.</summary>
    public sealed class HomeCamera : MonoBehaviour, IDragHandler
    {
        [SerializeField] Transform eye;
        [SerializeField] Camera view;
        [SerializeField] Transform[] places;
        const float WalkSeconds = 1.4f, DegreesPerCm = 9f, MostSide = 55f, MostUp = 22f;

        Vector3 fromPlace; Quaternion fromTurn = Quaternion.identity;
        float walked = 1f;
        Vector2 look;

        public int Place { get; private set; }
        public int Places => places.Length;
        public string PlaceName => places[Place].name;
        public bool Walking => walked < 1f;

        void Start() => eye.SetPositionAndRotation(places[0].position, places[0].rotation);

        public void Go(int place)
        {
            Place = (place + places.Length) % places.Length;
            fromPlace = eye.position; fromTurn = eye.rotation;
            look = Vector2.zero;
            walked = 0f;
        }

        public void OnDrag(PointerEventData drag)
        {
            if (Walking) return;
            Vector2 turn = drag.delta / ScreenInfo.PixelsPerCm * DegreesPerCm;
            look = new Vector2(Mathf.Clamp(look.x - turn.x, -MostSide, MostSide), Mathf.Clamp(look.y + turn.y, -MostUp, MostUp));
        }

        void LateUpdate()
        {
            Transform to = places[Place];
            view.fieldOfView = ScreenInfo.IsLandscape ? 52f : 74f;
            if (Walking)
            {
                walked = Mathf.Min(1f, walked + Time.unscaledDeltaTime / WalkSeconds);
                float t = Mathf.SmoothStep(0f, 1f, walked);
                eye.SetPositionAndRotation(Vector3.Lerp(fromPlace, to.position, t) + Vector3.up * (Mathf.Sin(walked * Mathf.PI * 4f) * 0.012f), Quaternion.Slerp(fromTurn, to.rotation, t));
                return;
            }
            Vector3 turn = to.eulerAngles;
            eye.SetPositionAndRotation(to.position, Quaternion.Euler(turn.x + look.y * -1f, turn.y + look.x, 0f));
        }
    }
}
