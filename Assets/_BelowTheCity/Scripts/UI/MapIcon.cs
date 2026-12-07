using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>
    /// Flat icon floating high above its target, on the MinimapIcon layer (only the map camera sees it).
    /// Put it as a child of the object it marks.
    /// </summary>
    public sealed class MapIcon : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float height = 120f;
        [Tooltip("Arrow icons follow the target's heading; dots stay flat.")]
        [SerializeField] private bool rotateWithTarget;

        private void LateUpdate()
        {
            var t = target != null ? target : transform.parent;
            if (t == null) return;
            transform.position = new Vector3(t.position.x, height, t.position.z);
            float yaw = rotateWithTarget ? t.eulerAngles.y : 0f;
            transform.rotation = Quaternion.Euler(90f, yaw, 0f);
        }
    }
}
