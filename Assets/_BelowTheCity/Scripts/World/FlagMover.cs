using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Moves an object between two local positions depending on a world flag (retractable bridge,
    /// sliding wall). Reads the flag on start, so the state survives saves and scene changes.
    /// </summary>
    public sealed class FlagMover : MonoBehaviour
    {
        [SerializeField] private string flag = WorldFlags.BridgeExtended;
        [SerializeField] private Vector3 offsetWhenSet = new Vector3(0f, 0f, 10f);
        [SerializeField, Min(0.1f)] private float speed = 3f;

        private Vector3 home;
        private bool target;

        private void Awake() => home = transform.localPosition;

        private void OnEnable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged += OnFlag;
            target = w.HasFlag(flag);
            transform.localPosition = target ? home + offsetWhenSet : home;
        }

        private void OnDisable()
        {
            if (WorldStateManager.Instance != null) WorldStateManager.Instance.FlagChanged -= OnFlag;
        }

        private void OnFlag(string id, bool value)
        {
            if (id == flag) target = value;
        }

        private void Update()
        {
            Vector3 goal = target ? home + offsetWhenSet : home;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, goal, speed * Time.deltaTime);
        }
    }
}
