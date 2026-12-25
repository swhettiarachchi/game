using System.IO;
using System.Linq;
using Game.Weapons;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>Builds only the training room and takes quick pictures of the room and the hands. Much faster than the whole map.</summary>
    public static class WeaponPreview
    {
        public static void Build()
        {
            ArtMaterials.WriteAll(MapBuilder.LoadMap());
            FeelRoomBuilder.Build();
            Shoot();
        }

        public static void Shoot()
        {
            EditorSceneManager.OpenScene(FeelRoomBuilder.ScenePath);
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/modern/quick");
            Directory.CreateDirectory(folder);
            Camera eye = Camera.main;
            Transform player = eye.transform.parent, rifle = eye.transform.Find("Rifle"), pistol = eye.transform.Find("Pistol");
            foreach (int level in new[] { 0, 1 })
            {
                Game.Art.GraphicsLevel.Apply(level);
                string name = level == 0 ? "low" : "medium";
                View(new Vector3(-6f, 0f, 203f), 4f);
                Gun(rifle, true); Take("warm up", 64, 64, 48f); // the first picture after a level change is drawn while shaders are still loading
                Gun(rifle, true); Take($"rifle_landscape_{name}", 1600, 720, 48f);
                Gun(rifle, false); Take($"rifle_portrait_{name}", 720, 1600, 78f);
                if (level == 1)
                {
                    Gun(pistol, true); Take("pistol_landscape", 1600, 720, 48f);
                    Gun(rifle, true);
                    rifle.localPosition = new Vector3(0f, 0f, 0.26f) - new Vector3(0f, 0.037f, 0.052f); rifle.localRotation = Quaternion.identity;
                    Take("rifle_aimed", 1600, 720, 38f);
                    rifle.localPosition = new Vector3(-0.12f, -0.02f, 0.62f); rifle.localRotation = Quaternion.Euler(0f, 88f, 0f);
                    Take("rifle_right_side", 1600, 720, 48f);
                    rifle.localPosition = new Vector3(0.12f, -0.02f, 0.62f); rifle.localRotation = Quaternion.Euler(0f, -88f, 0f);
                    Take("rifle_left_side", 1600, 720, 48f);
                }
                Gun(null, false);
                View(new Vector3(-1f, 0f, 203f), -10f); Take($"room_start_{name}", 1600, 720, 48f);
                View(new Vector3(9.5f, 0f, 214.5f), -15f); Take($"room_yard_{name}", 1600, 720, 48f);
            }

            void View(Vector3 at, float turn) { player.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f)); }

            void Gun(Transform wanted, bool wide)
            {
                foreach (Transform gun in new[] { rifle, pistol })
                {
                    foreach (MeshRenderer part in gun.GetComponentsInChildren<MeshRenderer>(true)) part.enabled = gun == wanted;
                    gun.GetComponent<RifleView>().Apply(wide);
                }
            }

            void Take(string name, int width, int height, float field)
            {
                var target = new RenderTexture(width, height, 24) { antiAliasing = 4 };
                eye.fieldOfView = field;
                eye.targetTexture = target;
                eye.Render();
                RenderTexture.active = target;
                var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                RenderTexture.active = null;
                eye.targetTexture = null;
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());
                Object.DestroyImmediate(picture);
                target.Release();
            }
        }
    }
}
