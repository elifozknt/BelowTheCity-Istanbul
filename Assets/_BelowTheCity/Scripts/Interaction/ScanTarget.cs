using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>Hidden signal / energy line that the scanner pulse reveals for a few seconds.</summary>
    public sealed class ScanTarget : MonoBehaviour
    {
        private static readonly List<ScanTarget> all = new List<ScanTarget>();
        public static IReadOnlyList<ScanTarget> All => all;

        [SerializeField] private string targetId;
        [SerializeField] private GameObject revealVisual;
        [SerializeField, Min(0.5f)] private float revealDuration = 6f;

        private float hideAt;

        public string TargetId => targetId;

        private void OnEnable() => all.Add(this);
        private void OnDisable() => all.Remove(this);

        private void Start()
        {
            if (revealVisual != null) revealVisual.SetActive(false);
        }

        public void Reveal()
        {
            hideAt = Time.time + revealDuration;
            if (revealVisual != null) revealVisual.SetActive(true);
        }

        private void Update()
        {
            if (revealVisual != null && revealVisual.activeSelf && Time.time > hideAt) revealVisual.SetActive(false);
        }
    }
}
