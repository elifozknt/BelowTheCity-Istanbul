using System.Text;
using BelowTheCity.Core;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// "Kerem'in Son Gecesi": five echoes give the clues, three people are suspects, one of them betrayed him.
    /// Pure rules on top of the world flags (saved with the game), EditMode-tested.
    /// </summary>
    public static class CaseFile
    {
        public const int Echoes = 5;
        public const string SolvedFlag = "case.solved";

        private static readonly string[] Clues = { "mürekkepli eldiven", "cep saati", "demiryolcu değil", "polis değil", "antika kartı" };

        public static string FlagOf(int echo) => "case.echo." + echo;

        public static int Found(WorldStateData data)
        {
            int n = 0;
            for (int i = 1; data != null && i <= Echoes; i++) if (data.HasFlag(FlagOf(i))) n++;
            return n;
        }

        public static bool CanAccuse(WorldStateData data) => Found(data) >= Echoes && !data.HasFlag(SolvedFlag);

        public static bool Solved => WorldStateManager.Instance != null && WorldStateManager.Instance.HasFlag(SolvedFlag);

        /// <summary>"Dosya 2/5: cep saati, antika kartı"</summary>
        public static string Summary(WorldStateData data)
        {
            var text = new StringBuilder($"Dosya {Found(data)}/{Echoes}: ");
            bool any = false;
            for (int i = 1; data != null && i <= Echoes; i++)
            {
                if (!data.HasFlag(FlagOf(i))) continue;
                if (any) text.Append(", ");
                text.Append(Clues[i - 1]);
                any = true;
            }
            if (!any) text.Append("henüz ipucu yok");
            return text.ToString();
        }
    }
}
