using TMPro;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>Anything that can describe its current AI state (for labels, gizmos, tests).</summary>
    public interface INPCStateSource
    {
        string StateName { get; }
        string DebugInfo { get; }
    }

    /// <summary>
    /// World-space label above an NPC showing its FSM state ("Patrol", "Chase 80%").
    /// Toggle all labels at runtime with F3 (DevQuickSave) or per NPC in the Inspector.
    /// </summary>
    public sealed class NPCDebugLabel : MonoBehaviour
    {
        public static bool GlobalVisible;

        [SerializeField] private MonoBehaviour source;   // must implement INPCStateSource
        [SerializeField] private TextMeshPro label;
        [SerializeField] private bool alwaysVisible;

        private INPCStateSource stateSource;
        private Camera cachedCamera;

        private void Awake() => stateSource = source as INPCStateSource;

        private void LateUpdate()
        {
            if (label == null || stateSource == null) return;
            bool visible = alwaysVisible || GlobalVisible;
            if (label.enabled != visible) label.enabled = visible;
            if (!visible) return;

            label.text = stateSource.DebugInfo;
            if (cachedCamera == null) cachedCamera = Camera.main;
            if (cachedCamera != null) label.transform.rotation = cachedCamera.transform.rotation;
        }
    }
}
