using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace Game
{
    public class ButtonStyleUI : MonoBehaviour
    {
        enum Style { Yellow, Violet, Blue }
        [SerializeField] Style buttonStyle;

        [Button("Apply")]
        void ApplyStyle()
        {
            background ??= GetComponent<Image>();
            ButtonStyle style = null;
            switch (buttonStyle)
            {
                case Style.Yellow:
                    style = yellow;
                    break;
                case Style.Violet:
                    style = violet;
                    break;
                case Style.Blue:
                    style = blue;
                    break;
            }
            background.color = style.background;
            frame.color = style.frame;
            scrollTexture.color = style.scrollTexture;
        }

        [SerializeField] ButtonStyle yellow;
        [SerializeField] ButtonStyle violet;
        [SerializeField] ButtonStyle blue;
        [SerializeField] Image frame;
        [SerializeField] RawImage scrollTexture;
        Image background;

        void Awake()
        {
            ApplyStyle();
        }

        [System.Serializable]
        class ButtonStyle
        {
            public Color background;
            public Color frame;
            public Color scrollTexture;
        }
    }
}
