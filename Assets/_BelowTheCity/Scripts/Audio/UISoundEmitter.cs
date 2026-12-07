using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.Audio
{
    /// <summary>Hover / select and click sounds for a Button, Toggle or Slider (mouse, keyboard and gamepad).</summary>
    public sealed class UISoundEmitter : MonoBehaviour, IPointerEnterHandler, ISelectHandler
    {
        private Selectable selectable;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            if (selectable is Button b) b.onClick.AddListener(Click);
            else if (selectable is Toggle t) t.onValueChanged.AddListener(_ => Click());
        }

        public void OnPointerEnter(PointerEventData eventData) => Hover();
        public void OnSelect(BaseEventData eventData) => Hover();

        private void Hover()
        {
            if (selectable == null || selectable.IsInteractable()) Sfx.Play2D(SoundId.UIHover, 0.5f);
        }

        private static void Click() => Sfx.Play2D(SoundId.UIClick);
    }
}
