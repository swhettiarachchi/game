#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
using System.Collections;
using Game.Weapons;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Art
{
    /// <summary>
    /// Measures frame times on a real phone without touching the screen. Development builds only.
    /// adb shell am start -n com.silentradar.game/com.unity3d.player.UnityPlayerGameActivity -e probe parts|things|places|fight [-e turn landscape]
    /// Results are lines with [Probe] in logcat.
    /// </summary>
    public sealed class PhoneProbe : MonoBehaviour
    {
        static string wanted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent = activity.Call<AndroidJavaObject>("getIntent");
            wanted = intent.Call<string>("getStringExtra", "probe");
            Debug.Log($"[Probe] {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsDeviceType}, {SystemInfo.systemMemorySize} MB, level {GraphicsLevel.Level}, screen {Screen.width}x{Screen.height}");
            if (string.IsNullOrEmpty(wanted)) return;
            if (intent.Call<string>("getStringExtra", "turn") == "landscape") Screen.orientation = ScreenOrientation.LandscapeLeft;
            else Screen.orientation = ScreenOrientation.Portrait;
            DontDestroyOnLoad(new GameObject("Phone probe").AddComponent<PhoneProbe>().gameObject);
        }

        static readonly (string name, Vector3 at, float turn)[] Places =
        {
            ("forest", new Vector3(0f, 0.1f, 5f), 338f), ("yard", new Vector3(-8f, 0.1f, 64f), 345f), ("yard east", new Vector3(8f, 0.1f, 64f), 300f),
            ("allied squad", new Vector3(-7.5f, 0.1f, 22f), 165f), ("hall", new Vector3(0f, 0.1f, 95f), 0f), ("roof", new Vector3(12f, 8.1f, 93f), 313f), ("escape", new Vector3(6f, 0.1f, 158f), 196f)
        };

        readonly FrameTiming[] timing = new FrameTiming[1];

        IEnumerator Start()
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MyBase") yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LastSignal");
            yield return new WaitForSecondsRealtime(4f);
            var body = Object.FindFirstObjectByType<CharacterController>();
            bool real = wanted == "places" || wanted == "fight";
            GraphicsKeeper.Steady = !real;
            Application.targetFrameRate = !real ? 120 : Application.targetFrameRate;
            if (wanted == "room")
            {
                GraphicsKeeper.Steady = false;
                Application.targetFrameRate = GraphicsLevel.Level == 0 ? 30 : 60;
                foreach (var (at, turn) in new[] { (new Vector3(-1f, 0.1f, 203f), 350f), (new Vector3(-8f, 0.1f, 207f), 0f), (new Vector3(9.5f, 0.1f, 215f), 340f), (new Vector3(-2f, 0.1f, 216f), 20f) })
                {
                    body.enabled = false;
                    body.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
                    body.enabled = true;
                    yield return new WaitForSecondsRealtime(4f);
                    yield return Measure($"room {at.x:0} {at.z:0}");
                }
            }
            else if (wanted == "fight") yield return Fight(body);
            else if (wanted == "things") yield return Things(body);
            else if (wanted == "parts")
            {
                Go(body, 0);
                UniversalRenderPipelineAsset pipe;
                Set(1); yield return Measure("medium");
                pipe.renderScale = 0.5f; yield return Measure("medium, scale 0.5"); pipe.renderScale = 1f;
                pipe.msaaSampleCount = 1; yield return Measure("medium, no msaa"); 
                RenderSettings.sun.shadows = LightShadows.None; yield return Measure("medium, no msaa, no shadows"); RenderSettings.sun.shadows = LightShadows.Soft; pipe.msaaSampleCount = 4;
                Shader.EnableKeyword("SR_SIMPLE"); yield return Measure("medium, simple shader");
                Set(0); yield return Measure("low, scale 1");
                pipe.renderScale = 0.75f; yield return Measure("low, scale 0.75");
                Lamps(false); yield return Measure("low, 0.75, no lamps"); Lamps(true);
                RenderSettings.sun.shadows = LightShadows.None; yield return Measure("low, 0.75, no shadows"); RenderSettings.sun.shadows = LightShadows.Soft;
                Snow(false); yield return Measure("low, 0.75, no particles"); Snow(true);
                Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = false; yield return Measure("low, 0.75, no film look"); Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                pipe.supportsHDR = false; yield return Measure("low, 0.75, no hdr"); pipe.supportsHDR = true;
                pipe.msaaSampleCount = 1; yield return Measure("low, 0.75, no msaa");
                pipe.renderScale = 0.5f; yield return Measure("low, 0.5, no msaa");
                int all = Camera.main.cullingMask; Camera.main.cullingMask = 0; yield return Measure("sky only"); Camera.main.cullingMask = all;

                void Set(int level)
                {
                    GraphicsLevel.Apply(level);
                    Application.targetFrameRate = 120;
                    pipe = GraphicsLevel.Pipeline;
                    pipe.renderScale = 1f;
                }
            }
            else
                for (int i = 0; i < Places.Length; i++)
                {
                    Go(body, i);
                    yield return new WaitForSecondsRealtime(5f); // the sharpness settles
                    yield return Measure(Places[i].name);
                }
            Debug.Log("[Probe] done");
        }

        /// <summary>A real fight for a minute, with the player kept alive.</summary>
        IEnumerator Fight(CharacterController body)
        {
            var health = body.GetComponent<PlayerHealth>();
            Go(body, 0);
            yield return new WaitForSecondsRealtime(1f);
            body.enabled = false;
            body.transform.SetPositionAndRotation(new Vector3(-1f, 0.1f, 56f), Quaternion.identity);
            body.enabled = true;
            StartCoroutine(Keep());
            for (int i = 0; i < 12; i++)
            {
                body.transform.rotation = Quaternion.Euler(0f, i * 60f, 0f);
                yield return Measure($"fight, looking {i * 60 % 360}, fighting {Player.FightState.Active}");
            }

            IEnumerator Keep()
            {
                while (true)
                {
                    Noise.Make(body.transform.position, 60f);
                    if (health.Health < 70f) health.TakeHit(new Hit(health.Health - 100f, body.transform.position, Vector3.forward, false));
                    yield return new WaitForSecondsRealtime(0.25f);
                }
            }
        }

        /// <summary>Hides one kind of thing at a time in the forest, the heaviest view.</summary>
        IEnumerator Things(CharacterController body)
        {
            Go(body, 0);
            yield return null;
            yield return Measure("all");
            var hud = Object.FindFirstObjectByType<Canvas>();
            hud.enabled = false; yield return Measure("no hud"); hud.enabled = true;
            float detail = QualitySettings.meshLodThreshold;
            QualitySettings.meshLodThreshold = 10f; yield return Measure("rough shapes"); QualitySettings.meshLodThreshold = detail;
            RenderSettings.sun.shadows = LightShadows.None; yield return Measure("no shadows"); RenderSettings.sun.shadows = LightShadows.Hard;
            var kinds = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Renderer>>();
            foreach (Renderer part in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!part.enabled || !part.isVisible || part.sharedMaterial == null) continue;
                string kind = part is SkinnedMeshRenderer ? "soldiers" : part is ParticleSystemRenderer ? "particles" : part.sharedMaterial.name;
                if (!kinds.TryGetValue(kind, out var list)) kinds[kind] = list = new System.Collections.Generic.List<Renderer>();
                list.Add(part);
            }
            foreach (var kind in kinds)
            {
                long corners = 0;
                foreach (Renderer part in kind.Value)
                {
                    Mesh mesh = part is SkinnedMeshRenderer skin ? skin.sharedMesh : part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                    if (mesh != null) corners += mesh.vertexCount;
                }
                foreach (Renderer part in kind.Value) part.forceRenderingOff = true;
                yield return Measure($"no {kind.Key} ({kind.Value.Count} parts, {corners} corners)", 1.2f);
                foreach (Renderer part in kind.Value) part.forceRenderingOff = false;
            }
            yield return Measure("all again");
        }

        static void Go(CharacterController body, int place)
        {
            body.enabled = false;
            body.transform.SetPositionAndRotation(Places[place].at, Quaternion.Euler(0f, Places[place].turn, 0f));
            body.enabled = true;
        }

        static void Lamps(bool on)
        {
            foreach (Light lamp in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (lamp.type != LightType.Directional) lamp.enabled = on;
        }

        static void Snow(bool on)
        {
            foreach (ParticleSystemRenderer p in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) p.enabled = on;
        }

        IEnumerator Measure(string name, float length = 3f)
        {
            yield return new WaitForSecondsRealtime(length > 2f ? 1f : 0.4f);
            float start = Time.realtimeSinceStartup, worst = 0f;
            double cpu = 0, render = 0, gpu = 0;
            int frames = 0, timed = 0;
            while (Time.realtimeSinceStartup - start < length)
            {
                yield return null;
                FrameTimingManager.CaptureFrameTimings();
                frames++;
                worst = Mathf.Max(worst, Time.unscaledDeltaTime);
                if (FrameTimingManager.GetLatestTimings(1, timing) == 0) continue;
                timed++;
                cpu += timing[0].cpuMainThreadFrameTime; render += timing[0].cpuRenderThreadFrameTime; gpu += timing[0].gpuFrameTime;
            }
            float seconds = Time.realtimeSinceStartup - start;
            timed = Mathf.Max(1, timed);
            Debug.Log($"[Probe] {name}: {frames / seconds:0.0} fps, worst {worst * 1000f:0} ms, main {cpu / timed:0.0}, render {render / timed:0.0}, gpu {gpu / timed:0.0}, scale {GraphicsLevel.Pipeline.renderScale:0.00}, level {GraphicsLevel.Level}, {Screen.width}x{Screen.height}");
        }
    }
}
#endif
