using System.Collections;
using UnityEngine;

namespace Game.FX
{
    public class MaterialBlinker : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Settings")]
        Color blinkColor = Color.white;
        [SerializeField] string propertyName = "_Color";
        [SerializeField] float blinkTime = 0.1f;

        [Header("Components")]
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        [SerializeField] Renderer renderer;
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
        public Renderer Renderer => renderer;

        Color originalColor;
        Coroutine blinkRoutine;
        bool isBlinking => blinkRoutine != null;

        private void Awake()
        {
            renderer = renderer ?? GetComponent<Renderer>();
        }

        private void OnDisable()
        {
            if (isBlinking)
            {
                StopCoroutine(blinkRoutine);
                ResetColor();
            }
        }

        public void Blink(float overrideBlinkTime = 0f)
        {
            if (isBlinking) StopCoroutine(blinkRoutine);

            float actualBlinkTime = overrideBlinkTime == 0f ? blinkTime : overrideBlinkTime;

            if (debug) Debug.Log("Blink!");

            blinkRoutine = StartCoroutine(BlinkTimer(actualBlinkTime));
        }

        void SetBlinkColor()
        {
            originalColor = renderer.material.GetColor(propertyName);
            renderer.material.SetColor(propertyName, blinkColor);
        }

        void ResetColor()
        {
            renderer.material.SetColor(propertyName, originalColor);
            blinkRoutine = null;
        }

        IEnumerator BlinkTimer(float blinkTime)
        {
            SetBlinkColor();
            yield return new WaitForSeconds(blinkTime);
            ResetColor();
        }
    }
}
