using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>One quick picture of every furniture scan, back and front, before it is used in a scene.</summary>
    public static class FurniturePicture
    {
        static readonly (string name, int cells)[] All =
        {
            ("steel_frame_shelves_01", 160), ("cardboard_box_01", 7), ("utility_box_01", 40), ("metal_office_desk", 60),
            ("classic_laptop", 22), ("classic_laptop", 50), ("classic_laptop", 100000), ("SchoolChair_01", 26), ("SchoolChair_01", 50), ("modern_wooden_cabinet", 60), ("sofa_02", 40), ("vintage_day_bed", 60), ("painted_wooden_cabinet", 50), ("potted_plant_04", 60), ("hanging_industrial_lamp", 40), ("wooden_table_02", 50), ("wall_clock", 30), ("vintage_electric_kettle", 30), ("rollershutter_door", 60), ("exterior_aircon_unit", 50), ("industrial_wall_lamp", 40), ("flood_lights", 60), ("mounted_fluorescent_lights", 60), ("modular_chainlink_fence", 80), ("Barrel_01", 30)
        };

        public static void Take() { Picture(0f, "furniture"); Picture(180f, "furniture_front"); }

        static void Picture(float turn, string file)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(40f, 25f, 0f); sun.intensity = 2f;
            RenderSettings.ambientLight = Color.grey;
            for (int i = 0; i < All.Length; i++)
            {
                try
                {
                    var item = new GameObject(All[i].name);
                    item.AddComponent<MeshFilter>().sharedMesh = Scans.Whole(All[i].name, All[i].cells);
                    Material look = new Material(Scans.Model(All[i].name)); look.SetFloat("_Snow", 0f);
                    item.AddComponent<MeshRenderer>().sharedMaterial = look;
                    item.transform.position = new Vector3((i % 5) * 1.5f, -(i / 5) * 1.6f, 0f);
                    item.transform.rotation = Quaternion.Euler(0f, turn, 0f);
                }
                catch (Exception e) { Debug.LogError($"[Furniture] {All[i].name}: {e.Message}"); }
            }
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.transform.SetPositionAndRotation(new Vector3(3.3f, -1.6f, -13.5f), Quaternion.Euler(12f, 0f, 0f));
            camera.fieldOfView = 34f; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.2f, 0.22f, 0.25f);
            var target = new RenderTexture(1600, 900, 24);
            camera.targetTexture = target; camera.Render();
            RenderTexture.active = target;
            var picture = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(Application.dataPath, "../../Screenshots/" + file + ".jpg"), picture.EncodeToJPG(88));
        }
    }
}
