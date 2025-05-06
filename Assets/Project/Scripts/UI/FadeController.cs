using UnityEngine;
using UnityEngine.UI;
using Game.Events;
using DG.Tweening;

namespace Game.UI
{
    public class FadeController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] FadeEventSO OnFade;
        [SerializeField] Image fadeImage;
        [SerializeField] CanvasGroup canvasGroup;

        float desiredValue;
        float duration;

        void OnEnable()
        {
            OnFade.Subscribe(InitiateFade, this);
        }

        void OnDisable()
        {
            OnFade.Unsubscribe(InitiateFade, this);
        }

        void Update()
        {
            if (canvasGroup.alpha < desiredValue) FadeIn();
            else if (canvasGroup.alpha > desiredValue) FadeOut();
        }

        void FadeIn()
        {
            canvasGroup.alpha += 1f / duration * Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp(canvasGroup.alpha, 0f, 1f);
        }

        void FadeOut()
        {
            canvasGroup.alpha -= 1f / duration * Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp(canvasGroup.alpha, 0f, 1f);
        }
        void InitiateFade(float desiredValue, float duration, Color desiredColor)
        {
            // Fade
            if (debug) Debug.Log("Fade initialized");
            this.desiredValue = desiredValue;
            this.duration = duration;
            canvasGroup.alpha = desiredValue == 1f ? 0f : 1f;
            fadeImage.color = desiredColor;
        }
    }
}
