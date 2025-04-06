using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class ButtonUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] string buttonText = "Button";
        [SerializeField] bool isActive = true;
        [SerializeField] bool hasTextureScroller = false;

        [Header("Style")]
        [SerializeField] ButtonStyleSO style;

        [Header("References")]
        [SerializeField] TextMeshProUGUI textMesh;
        [SerializeField] GameObject textureScroller;

        void OnValidate()
        {
            SetActive(isActive);
            UpdateButtonText();
            textureScroller.SetActive(hasTextureScroller);
        }

        public void SetActive(bool isActive)
        {
            this.isActive = isActive;
            GetComponent<Image>().sprite = isActive ? style.Default : style.Inactive;
        }

        public void SetText(string text)
        {
            buttonText = text;
            UpdateButtonText();
        }

        void UpdateButtonText()
        {
            textMesh.SetText(buttonText);
        }
    }
}
