using System;
using UnityEngine;

namespace BelowTheCity.Events
{
    [CreateAssetMenu(menuName = "Below The City/Events/Void Channel", fileName = "EVT_Void")]
    public sealed class VoidEventChannelSO : ScriptableObject
    {
        [TextArea, SerializeField] private string description;
        public event Action OnRaised;
        public void Raise() => OnRaised?.Invoke();
    }
}
