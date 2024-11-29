using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Game.Management
{
    public class SceneHandler : MonoBehaviour
    {
        enum TransitionState { FadeIn, Load, FadeOut }
        [SerializeField] private Image image;
        private CanvasGroup cg;
        private AsyncOperation scenePreload;
        private Coroutine preloadCoroutine;
        private bool isSceneReady;
        private SceneTransition transition;
        private float targetAlpha;
        public event Action OnTransitionStart;
        public event Action OnTransitionEnd;

        private bool hasTransition => transition != null;
        private TransitionState state = TransitionState.FadeIn;

        void Awake()
        {
            cg = GetComponent<CanvasGroup>();
            if (cg == null || image == null)
            {
                Debug.LogError("SceneHandler: Missing required components!");
            }
        }

        public void StartTransition(SceneTransition transition)
        {
            if (hasTransition) return;

            this.transition = transition;
            image.color = transition.color;

            if (transition.time <= 0f)
            {
                SceneManager.LoadSceneAsync(transition.scene);
                return;
            }

            targetAlpha = 1f; // Begin FadeIn
            enabled = true;
            OnTransitionStart?.Invoke();
        }

        void Update()
        {
            if (!hasTransition) return;

            switch (state)
            {
                case TransitionState.FadeIn:
                    FadeTo(targetAlpha);
                    if (cg.alpha >= 1f)
                    {
                        StartCoroutine(PreloadScene(transition.scene));
                        state = TransitionState.Load;
                    }
                    break;

                case TransitionState.Load:
                    if (isSceneReady)
                    {
                        scenePreload.allowSceneActivation = true;
                        targetAlpha = 0f; // Begin FadeOut
                        state = TransitionState.FadeOut;
                    }
                    break;

                case TransitionState.FadeOut:
                    FadeTo(targetAlpha);
                    if (cg.alpha <= 0f)
                    {
                        OnTransitionEnd?.Invoke();
                        ResetTransition();
                    }
                    break;
            }
        }

        private void FadeTo(float target)
        {
            cg.alpha = Mathf.MoveTowards(cg.alpha, target, 1 / transition.time * Time.deltaTime);
        }

        private IEnumerator PreloadScene(SceneReference scene)
        {
            scenePreload = SceneManager.LoadSceneAsync(scene);
            scenePreload.allowSceneActivation = false;

            while (!scenePreload.isDone)
            {
                isSceneReady = scenePreload.progress >= 0.9f;
                yield return null;
            }
        }

        private void ResetTransition()
        {
            transition = null;
            state = TransitionState.FadeIn;
            enabled = false;
        }
    }
}