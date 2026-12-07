using System;
using UnityEngine;

namespace BelowTheCity.Events
{
    /// <summary>
    /// ScriptableObject event channels decouple producers (vehicle, player, missions)
    /// from consumers (HUD, audio). Rubric: "Events or interfaces between systems",
    /// "HUD updates through events".
    /// </summary>
    public abstract class EventChannelSO<T> : ScriptableObject
    {
        [TextArea, SerializeField] private string description;

        public event Action<T> OnRaised;
        public T LastValue { get; private set; }

        public void Raise(T value)
        {
            LastValue = value;
            OnRaised?.Invoke(value);
        }

        // SO assets keep state between Play sessions in the Editor; reset it.
        private void OnEnable() => LastValue = default;
    }
}
