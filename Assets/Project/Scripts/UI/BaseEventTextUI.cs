using UnityEngine;
using TMPro;

namespace Game
{
    public abstract class BaseEventTextUI : MonoBehaviour
    {
        [Tooltip("Set text in {value} like this.")]
        [SerializeField] string fullText = "{value}";
        [SerializeField] bool updateOnEnable;

        public bool UpdateOnEnable => updateOnEnable;

        TextMeshProUGUI textMesh;
        public TextMeshProUGUI TextMesh => textMesh;

        private void Awake()
        {
            textMesh = GetComponent<TextMeshProUGUI>();
        }

        /// <summary>
        /// Converts full text into final text.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string ConvertText(string value)
        {
            string[] txt = fullText.Split("{value}");
            string outputText = $"{txt[0]}{value}";
            if (txt.Length >= 2) outputText += txt[1];
            return outputText;
        }
    }
}
