using System;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Five finishes for the guns' metal parts (main menu / pause → STİL). Saved in PlayerPrefs.
    /// GunAccent paints the "Gun_Metal" renderers with the chosen colour through a property block.
    /// </summary>
    public static class GunSkin
    {
        public const string PrefKey = "btc.gunskin";

        public struct Finish
        {
            public string name;
            public Color color;
            public float metallic, smoothness;
            public Finish(string n, Color c, float m, float s) { name = n; color = c; metallic = m; smoothness = s; }
        }

        public static readonly Finish[] Finishes =
        {
            new Finish("Mat siyah", new Color(0.12f, 0.12f, 0.13f), 0.6f, 0.45f),
            new Finish("Krom", new Color(0.78f, 0.8f, 0.83f), 1f, 0.92f),
            new Finish("Altın", new Color(0.95f, 0.72f, 0.28f), 1f, 0.85f),
            new Finish("Kamuflaj", new Color(0.3f, 0.34f, 0.2f), 0.1f, 0.25f),
            new Finish("Neon mor", new Color(0.35f, 0.12f, 0.55f), 0.4f, 0.8f),
        };

        public static int Count => Finishes.Length;
        public static int Current => Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, Finishes.Length - 1);
        public static string CurrentName => Finishes[Current].name;

        public static event Action<int> Changed;

        public static void Select(int index)
        {
            index = Mathf.Clamp(index, 0, Finishes.Length - 1);
            PlayerPrefs.SetInt(PrefKey, index);
            PlayerPrefs.Save();
            Changed?.Invoke(index);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Changed = null;
    }
}
