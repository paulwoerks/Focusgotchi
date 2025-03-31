using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Game.Management.Scenes
{
    public class SceneHandler : MonoBehaviour
    {
        private enum TransitionState { FadeIn, Load, FadeOut }

        [SerializeField] private Image image;
        private CanvasGroup canvasGroup;
        private AsyncOperation scenePreload;
        private SceneTransition currentTransition;
        private TransitionState state;

        public event Action OnTransitionStart;
        public event Action OnTransitionEnd;

        [Header("Listening to ...")]
        [SerializeField] SceneTransitionEventSO[] OnSceneTransitions;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (!canvasGroup || !image)
                Debug.LogError("SceneHandler: Missing required components!");
        }

        void OnEnable()
        {
            foreach (SceneTransitionEventSO transition in OnSceneTransitions)
            {
                transition.Subscribe(StartTransition, this);
            }
        }

        void OnDisable()
        {
            foreach (SceneTransitionEventSO transition in OnSceneTransitions)
            {
                transition.Unsubscribe(StartTransition, this);
            }
        }

        public void StartTransition(SceneTransition transition)
        {
            if (currentTransition != null) return;

            currentTransition = transition;
            image.color = transition.color;

            if (transition.time <= 0f)
            {
                SceneManager.LoadSceneAsync(transition.scene);
                return;
            }

            state = TransitionState.FadeIn;
            OnTransitionStart?.Invoke();
            enabled = true;
        }

        private void Update()
        {
            if (currentTransition == null) return;

            switch (state)
            {
                case TransitionState.FadeIn:
                    PerformFade(1f, TransitionState.Load);
                    break;

                case TransitionState.Load:
                    if (scenePreload == null) StartCoroutine(LoadSceneAsync(currentTransition.scene));
                    break;

                case TransitionState.FadeOut:
                    PerformFade(0f, TransitionState.FadeIn, ResetTransition);
                    break;
            }
        }

        private void PerformFade(float targetAlpha, TransitionState nextState, Action onComplete = null)
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, Time.deltaTime / currentTransition.time);
            if (Mathf.Approximately(canvasGroup.alpha, targetAlpha))
            {
                state = nextState;
                onComplete?.Invoke();
            }
        }

        private IEnumerator LoadSceneAsync(SceneReference scene)
        {
            canvasGroup.alpha = 1f;
            scenePreload = SceneManager.LoadSceneAsync(scene);
            scenePreload.allowSceneActivation = false;

            while (scenePreload.progress < 0.9f)
                yield return null;

            scenePreload.allowSceneActivation = true;
            state = TransitionState.FadeOut;
        }

        private void ResetTransition()
        {
            currentTransition = null;
            scenePreload = null;
            enabled = false;
            OnTransitionEnd?.Invoke();
        }
    }
}