using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: the tram rings its bell when somebody is on the rails in front of it.</summary>
    public sealed class TramBell : MonoBehaviour
    {
        [SerializeField] private AudioSource bell;
        [SerializeField, Min(1f)] private float distance = 18f;
        [SerializeField, Min(0.5f)] private float pause = 4f;

        private float next;
        private Vector3 last;

        private void Update()
        {
            bool moving = (transform.position - last).sqrMagnitude > 0.000001f;
            last = transform.position;
            if (!moving || Time.time < next || !PlayerLocator.Exists) return;
            Vector3 to = transform.InverseTransformPoint(PlayerLocator.Position);
            if (to.z < 0f || to.z > distance || Mathf.Abs(to.x) > 3.5f) return;
            next = Time.time + pause;
            bell.Play();
        }
    }
}
