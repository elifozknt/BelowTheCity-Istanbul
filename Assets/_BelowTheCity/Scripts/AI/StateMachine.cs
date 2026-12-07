using System;

namespace BelowTheCity.AI
{
    /// <summary>One behaviour of an NPC (Patrol, Chase...). Enter once, Tick every frame, Exit once.</summary>
    public interface IState
    {
        string Name { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }

    /// <summary>
    /// Minimal finite state machine shared by every NPC type. Pure C# (unit-tested).
    /// Transitions are decided by the brains / states; this class only switches safely.
    /// </summary>
    public sealed class StateMachine
    {
        public IState Current { get; private set; }
        public IState Previous { get; private set; }
        public float TimeInState { get; private set; }

        /// <summary>(from, to)</summary>
        public event Action<IState, IState> Changed;

        /// <param name="allowReenter">Re-run Enter() on the same state (e.g. Investigate a new position).</param>
        public bool ChangeState(IState next, bool allowReenter = false)
        {
            if (next == null) return false;
            if (next == Current && !allowReenter) return false;

            Previous = Current;
            Current?.Exit();
            Current = next;
            TimeInState = 0f;
            Current.Enter();
            Changed?.Invoke(Previous, Current);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (Current == null) return;
            TimeInState += deltaTime;
            Current.Tick(deltaTime);
        }

        public bool IsIn(IState state) => Current == state;
    }
}
