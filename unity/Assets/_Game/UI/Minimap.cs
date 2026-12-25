using System;
using Game.Player;
using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>A small map, north up. The player stays in the middle and the arrow turns. Only enemies who already fight are shown.</summary>
    public sealed class Minimap : MonoBehaviour
    {
        [Serializable]
        public struct Place { public string name; public Bounds area; }

        [SerializeField] Transform player;
        [SerializeField] RectTransform window, picture, arrow, goalMark;
        [SerializeField] RectTransform[] enemies;
        [SerializeField, Tooltip("World x, z and size that the picture shows")] Rect area;
        [SerializeField] float unitsPerMetre = 2.2f;
        [SerializeField] Text title;
        [SerializeField] Place[] places;
        [SerializeField] GoalTrack goals;

        int place = -1;
        float nextLook;

        void LateUpdate()
        {
            Vector3 at = player.position;
            picture.sizeDelta = area.size * unitsPerMetre;
            picture.anchoredPosition = (area.center - new Vector2(at.x, at.z)) * unitsPerMetre;
            arrow.localRotation = Quaternion.Euler(0f, 0f, -player.eulerAngles.y);
            Vector2 half = window.rect.size * 0.5f - Vector2.one * 7f;
            int used = 0;
            for (int i = 0; i < Targets.All.Count && used < enemies.Length; i++)
            {
                ITarget target = Targets.All[i];
                if (!target.Alive || !target.Fighting) continue;
                RectTransform mark = enemies[used++];
                if (!mark.gameObject.activeSelf) mark.gameObject.SetActive(true);
                mark.anchoredPosition = Inside(target.AimPoint);
            }
            for (int i = used; i < enemies.Length; i++) if (enemies[i].gameObject.activeSelf) enemies[i].gameObject.SetActive(false);
            bool aim = goals != null && goals.HasPlace;
            if (goalMark.gameObject.activeSelf != aim) goalMark.gameObject.SetActive(aim);
            if (aim) goalMark.anchoredPosition = Inside(goals.Place);
            if (Time.time < nextLook) return;
            nextLook = Time.time + 0.5f;
            for (int i = 0; i < places.Length; i++)
            {
                if (!places[i].area.Contains(at)) continue;
                if (place != i) title.text = places[place = i].name;
                break;
            }

            Vector2 Inside(Vector3 world)
            {
                var off = new Vector2(world.x - at.x, world.z - at.z) * unitsPerMetre;
                return new Vector2(Mathf.Clamp(off.x, -half.x, half.x), Mathf.Clamp(off.y, -half.y, half.y));
            }
        }
    }
}
