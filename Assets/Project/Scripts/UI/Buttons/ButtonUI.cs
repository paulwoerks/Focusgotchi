using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using TMPro;

namespace Game.UI
{
    public class ButtonUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] LocalizedString buttonText;
        [SerializeField] bool isActive = true;
        [SerializeField] bool hasTextureScroller = false;

        [Header("Style")]
        [SerializeField] ButtonStyleSO style;

        [Header("References")]
        [SerializeField] TextMeshProUGUI textmesh;
        [SerializeField] LocalizeStringEvent localizeStringEvent;
        [SerializeField] Image image;
        [SerializeField] GameObject textureScroller;

        private void OnValidate()
        {
            SetText(buttonText);
            SetActive(isActive);
            textureScroller?.SetActive(hasTextureScroller);
        }

        public void SetActive(bool isActive)
        {
            this.isActive = isActive;
            if (image != null) image.sprite = isActive ? style.Default : style.Inactive;
        }

        public void SetManualText(string text)
        {
            localizeStringEvent.enabled = false;
            textmesh.SetText(text);
        }

        public void SetText(LocalizedString localizedText)
        {
            if (localizeStringEvent == null || localizedText == null) return;
            localizeStringEvent.enabled = true;

            buttonText = localizedText;
            localizeStringEvent.StringReference = buttonText;
            localizeStringEvent.RefreshString();
        }
    }
}