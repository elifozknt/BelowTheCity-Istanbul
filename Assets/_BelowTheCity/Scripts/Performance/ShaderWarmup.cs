using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace BelowTheCity.Performance
{
    /// <summary>
    /// PART 19: Direct3D 12 builds a pipeline state the first time a material is drawn in a new way, which can stop the game
    /// for a moment. The list in Resources/BTC_Pipelines was recorded while playing (Below The City > Film > Trace pipelines);
    /// here everything on it is built once, on the job threads, while the main menu is open.
    /// </summary>
    public static class ShaderWarmup
    {
        public const string ResourcePath = "BTC_Pipelines";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (Application.isEditor) return;
            var list = Resources.Load<GraphicsStateCollection>(ResourcePath);
            if (list == null) return;
            list.WarmUp();
            Debug.Log($"[BTC] Warming up {list.totalGraphicsStateCount} pipeline states");
        }
    }
}
