using System;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Core
{
    public readonly struct GameMessage
    {
        public readonly string Sender;
        public readonly string Text;
        public readonly bool IsPhoneMessage;

        public GameMessage(string sender, string text, bool isPhoneMessage)
        {
            Sender = sender;
            Text = text;
            IsPhoneMessage = isPhoneMessage;
        }
    }

    /// <summary>
    /// Phone messages (kept in a history the Phone UI shows) and short toasts ("Checkpoint saved").
    /// Static so it survives scene changes; UI listens to Posted.
    /// </summary>
    public static class GameNotifications
    {
        private const int MaxHistory = 30;
        private static readonly List<GameMessage> history = new List<GameMessage>();

        public static IReadOnlyList<GameMessage> History => history;
        public static event Action<GameMessage> Posted;

        public static void Message(string sender, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            var m = new GameMessage(sender, text, true);
            history.Add(m);
            if (history.Count > MaxHistory) history.RemoveAt(0);
            Posted?.Invoke(m);
        }

        public static void Toast(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            Posted?.Invoke(new GameMessage(null, text, false));
        }

        public static void ClearHistory() => history.Clear();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            history.Clear();
            Posted = null;
        }
    }
}
