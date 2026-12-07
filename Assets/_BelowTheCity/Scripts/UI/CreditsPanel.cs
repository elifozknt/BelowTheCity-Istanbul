using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Shows UI/Credits.txt (keep it in sync with Docs/ASSET_CREDITS.md).</summary>
    public sealed class CreditsPanel : MonoBehaviour
    {
        [SerializeField] private TextAsset creditsText;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button backButton;

        public event Action Closed;

        private void Awake()
        {
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            if (body != null && creditsText != null) body.text = creditsText.text;
            if (EventSystem.current != null && backButton != null)
                EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }
    }
}
