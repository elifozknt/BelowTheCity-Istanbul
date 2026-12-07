using System;

namespace BelowTheCity.Core
{
    public enum GameState
    {
        Boot,
        MainMenu,
        Loading,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    /// <summary>
    /// Pure C# state machine for the game loop. No Unity dependencies, so it is unit-tested
    /// in Tests/EditMode/GameStateMachineTests.cs. GameManager applies the side effects.
    /// </summary>
    public sealed class GameStateMachine
    {
        public GameState Current { get; private set; }

        /// <summary>(previous, next)</summary>
        public event Action<GameState, GameState> Changed;

        public GameStateMachine(GameState initial = GameState.Boot)
        {
            Current = initial;
        }

        public static bool IsAllowed(GameState from, GameState to)
        {
            switch (from)
            {
                case GameState.Boot:     return to == GameState.MainMenu || to == GameState.Loading || to == GameState.Playing;
                case GameState.MainMenu: return to == GameState.Loading;
                case GameState.Loading:  return to == GameState.Playing || to == GameState.MainMenu;
                case GameState.Playing:  return to == GameState.Paused || to == GameState.GameOver || to == GameState.Victory || to == GameState.Loading;
                case GameState.Paused:   return to == GameState.Playing || to == GameState.Loading;
                case GameState.GameOver: return to == GameState.Loading;
                case GameState.Victory:  return to == GameState.Loading;
                default: return false;
            }
        }

        public bool TryTransition(GameState next)
        {
            if (next == Current || !IsAllowed(Current, next)) return false;
            Set(next);
            return true;
        }

        /// <summary>Used only when a scene is opened directly in the Editor or after a scene load completes.</summary>
        public void Force(GameState next)
        {
            if (next == Current) return;
            Set(next);
        }

        private void Set(GameState next)
        {
            var previous = Current;
            Current = next;
            Changed?.Invoke(previous, next);
        }
    }
}
