using System.Collections;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: the last scene. The core is awake and the player is back on Galata hill: Kerem stands there in person and
    /// the dragon circles the tower. The win condition itself stays with MissionManager / CampaignEnding.
    /// </summary>
    public sealed class StoryFinale : MonoBehaviour
    {
        [SerializeField] private GameObject kerem;
        [SerializeField] private DragonMount dragon;
        [SerializeField] private Transform tower;
        [SerializeField, Min(5f)] private float radius = 17f;
        [SerializeField, TextArea] private string[] lines = new string[0];

        private void Awake() => kerem.SetActive(false);

        private IEnumerator Start()
        {
            yield return null;   // the player is placed first
            var w = WorldStateManager.Instance;
            if (w == null || !w.HasFlag(WorldFlags.CoreActivated)) yield break;
            kerem.SetActive(true);
            dragon.Orbit(tower.position, radius);
            yield return new WaitForSeconds(0.8f);
            StoryPanel.Say("KEREM", lines);
        }
    }
}
