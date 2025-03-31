using UnityEngine;
using DG.Tweening;
using Game.FX;

namespace Game.Levels.Focus
{
    public class EggColorChanger : MonoBehaviour
    {
        [SerializeField] Color timerColor;
        [SerializeField] Color pauseColor;
        Color originalColor = default;
        Renderer targetRenderer;

        public void SetRenderer(GameObject target)
        {
            targetRenderer ??= target.GetComponent<MaterialBlinker>().Renderer;
            SetTimerColor();
        }

        public void SetTimerColor()
        {
            SetCustomColor(timerColor);
        }

        public void SetPauseColor()
        {
            SetCustomColor(pauseColor);
        }

        void SetCustomColor(Color color)
        {
            if (originalColor == default)
            {
                originalColor = targetRenderer.material.GetColor("_BaseColor");
            }
            targetRenderer?.material.SetColor("_BaseColor", color);
        }

        public void SetOriginalColor()
        {
            targetRenderer?.material.DOColor(originalColor, 1.5f);
        }
    }
}
