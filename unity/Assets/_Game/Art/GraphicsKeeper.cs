using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Art
{
    /// <summary>Applies the graphics level when the scene starts and keeps the frame rate by changing the sharpness of the picture.</summary>
    [DefaultExecutionOrder(-500)]
    public sealed class GraphicsKeeper : MonoBehaviour
    {
        const int IndoorLayer = 9; // GameLayers.Indoor
        const float IndoorDistance = 58f; // from the forest nobody can see furniture through the windows
        const float LowestPart = 0.65f, GiveUpAfter = 8f;

        [SerializeField] Volume look;

        ResolutionKeeper keeper;
        int level = -1;

        /// <summary>The measuring tool switches this off.</summary>
        public static bool Steady { get; set; }

        void Awake() => GraphicsLevel.Apply();

        void Update()
        {
            if (level != GraphicsLevel.Level) Begin();
            if (!Application.isMobilePlatform || Steady || Time.timeScale == 0f) return; // in the editor the pipeline is a file and must not change
            if (keeper.Tick(Time.unscaledDeltaTime, GraphicsLevel.FrameSeconds)) GraphicsLevel.Pipeline.renderScale = keeper.Scale;
            else if (keeper.Struggling > GiveUpAfter && GraphicsLevel.StepDown()) Begin();
        }

        void Start()
        {
            var distances = new float[32];
            distances[IndoorLayer] = IndoorDistance;
            foreach (Camera eye in Camera.allCameras) eye.layerCullDistances = distances;
        }

        void Begin()
        {
            level = GraphicsLevel.Level;
            float highest = GraphicsLevel.HighestScale(level, new Vector2Int(Screen.width, Screen.height));
            keeper = new ResolutionKeeper(highest * LowestPart, highest);
            if (Application.isMobilePlatform) GraphicsLevel.Pipeline.renderScale = highest;
            if (look.profile.TryGet(out Bloom bloom)) // a copy of the profile, so the file stays as it is
            {
                bloom.downscale.Override(level == 0 ? BloomDownscaleMode.Quarter : BloomDownscaleMode.Half);
                bloom.maxIterations.Override(level == 0 ? 3 : 6);
            }
        }
    }
}
