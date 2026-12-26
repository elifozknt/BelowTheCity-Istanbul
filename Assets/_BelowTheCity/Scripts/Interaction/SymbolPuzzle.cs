using System.Text;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.SideJobs;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    public enum CisternSymbol { Wave, Sun, Tower, Tree }

    /// <summary>
    /// Rules of the rhyme "Deniz, güneş, kule, ağaç": four people in the city each know one line,
    /// the four stones in the metro cistern must be touched in that order. Pure logic, EditMode-tested.
    /// </summary>
    public static class SymbolRiddle
    {
        public const int Length = 4;
        public const string SolvedFlag = "riddle.solved";

        private static readonly CisternSymbol[] Order = { CisternSymbol.Wave, CisternSymbol.Sun, CisternSymbol.Tower, CisternSymbol.Tree };

        public static string ClueFlag(int number) => "riddle.clue." + number;

        /// <summary>New progress after touching a stone. A wrong stone starts over (the first symbol counts as step 1).</summary>
        public static int Next(int progress, CisternSymbol touched)
        {
            if (progress >= 0 && progress < Length && Order[progress] == touched) return progress + 1;
            return touched == Order[0] ? 1 : 0;
        }

        public static string NameOf(CisternSymbol s) =>
            s == CisternSymbol.Wave ? "Deniz" : s == CisternSymbol.Sun ? "Güneş" : s == CisternSymbol.Tower ? "Kule" : "Ağaç";

        /// <summary>"Tekerleme: Deniz > Güneş > ? > ?" - only the lines the player already heard.</summary>
        public static string Describe(WorldStateData data)
        {
            var text = new StringBuilder("Tekerleme: ");
            for (int i = 0; i < Length; i++)
            {
                if (i > 0) text.Append(" > ");
                text.Append(data != null && data.HasFlag(ClueFlag(i + 1)) ? NameOf(Order[i]) : "?");
            }
            return text.ToString();
        }
    }

    /// <summary>Keeps the progress of the four stones and opens the hidden treasure when the order is right.</summary>
    public sealed class SymbolPuzzle : MonoBehaviour
    {
        [SerializeField] private SymbolStone[] stones = new SymbolStone[0];
        [SerializeField] private GameObject treasure;
        [SerializeField, Min(0)] private int reputationReward = 200;

        private WorldStateManager world;
        private int progress;

        public bool Solved => world != null && world.HasFlag(SymbolRiddle.SolvedFlag);

        private void Start()
        {
            world = WorldStateManager.Instance;
            if (world != null) world.Restored += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (world != null) world.Restored -= Refresh;
        }

        public void Touch(SymbolStone stone)
        {
            if (world == null || Solved) return;
            int before = progress;
            progress = SymbolRiddle.Next(progress, stone.Symbol);
            if (progress >= SymbolRiddle.Length) { Solve(); return; }

            if (progress > before) Sfx.Play(SoundId.CellInsert, stone.transform.position);
            else
            {
                Sfx.Play(SoundId.EmptyClick, stone.transform.position);
                GameNotifications.Toast("Taşlar karardı. " + SymbolRiddle.Describe(world.Data));
                foreach (var s in stones) if (s != null) s.SetLit(false);
            }
            if (progress > 0) stone.SetLit(true);
        }

        private void Solve()
        {
            world.SetFlag(SymbolRiddle.SolvedFlag);
            Reputation.Value += reputationReward;
            Sfx.Play(SoundId.NodeRepaired, transform.position);
            GameNotifications.Message("Kayıp Kurye", "Tekerlemeyi çözmüşsün. Sandığı benden sonra gelen için saklamıştım.");
            GameNotifications.Toast($"Sarnıcın sırrı çözüldü: +{reputationReward} itibar");
            Refresh();
        }

        private void Refresh()
        {
            progress = 0;
            if (treasure != null) treasure.SetActive(Solved);
            foreach (var s in stones) if (s != null) s.SetLit(Solved);
        }
    }
}
