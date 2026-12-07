using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Finale effect: the hidden city lights up in a wave spreading out from the core.
    /// Children of this object start inactive and are switched on ordered by distance.
    /// </summary>
    public sealed class CityLightWave : MonoBehaviour
    {
        [SerializeField] private Transform origin;
        [Tooltip("Metres per second the wave travels.")]
        [SerializeField, Min(1f)] private float waveSpeed = 40f;

        private readonly List<Transform> items = new List<Transform>();
        private bool played;

        private void Awake()
        {
            foreach (Transform child in transform) items.Add(child);
            Vector3 o = origin != null ? origin.position : transform.position;
            items.Sort((a, b) => (a.position - o).sqrMagnitude.CompareTo((b.position - o).sqrMagnitude));
        }

        public void Play()
        {
            if (played) return;
            played = true;
            StartCoroutine(Wave());
        }

        public void ShowAllInstant()
        {
            played = true;
            foreach (var t in items) t.gameObject.SetActive(true);
        }

        private IEnumerator Wave()
        {
            Vector3 o = origin != null ? origin.position : transform.position;
            float start = Time.time;
            foreach (var t in items)
            {
                float due = start + Vector3.Distance(o, t.position) / waveSpeed;
                while (Time.time < due) yield return null;
                t.gameObject.SetActive(true);
            }
        }
    }
}
