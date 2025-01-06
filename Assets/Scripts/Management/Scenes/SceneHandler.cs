using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Game.Management
{
    public class SceneHandler : MonoBehaviour
    {
        private enum TransitionState { FadeIn, Load, FadeOut }

        [SerializeField] private Image image;
        private CanvasGroup cg;
        private AsyncOperation scenePreload;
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

            targetAlpha = 1f; // Begin Fade-In
            enabled = true;
            OnTransitionStart?.Invoke();
        }

        void Update()
        {
            if (!hasTransition) return;

            switch (state)
            {
                case TransitionState.FadeIn:
                    FadeTo(targetAlpha); // Fade-In auf Schwarz
                    if (Mathf.Approximately(cg.alpha, 1f)) // Prüfen, ob der Bildschirm vollständig schwarz ist
                    {
                        StartCoroutine(PreloadScene(transition.scene)); // Lade die Szene
                        state = TransitionState.Load;
                    }
                    break;

                case TransitionState.Load:
                    if (isSceneReady) // Szene ist fertig geladen
                    {
                        scenePreload.allowSceneActivation = true; // Szene aktivieren
                        targetAlpha = 0f; // Fade-Out vorbereiten
                        state = TransitionState.FadeOut;
                    }
                    break;

                case TransitionState.FadeOut:
                    FadeTo(targetAlpha); // Fade-Out auf transparent
                    if (Mathf.Approximately(cg.alpha, 0f)) // Prüfen, ob der Bildschirm vollständig transparent ist
                    {
                        OnTransitionEnd?.Invoke(); // Event am Ende der Transition
                        ResetTransition(); // Übergang zurücksetzen
                    }
                    break;
            }
        }

        private void FadeTo(float target)
        {
            cg.alpha = Mathf.MoveTowards(cg.alpha, target, Time.deltaTime / transition.time);
            if (Mathf.Approximately(cg.alpha, target))
            {
                cg.alpha = target; // Zielwert exakt setzen, um Fehler zu vermeiden
            }
        }

        private IEnumerator PreloadScene(SceneReference scene)
        {
            scenePreload = SceneManager.LoadSceneAsync(scene);
            scenePreload.allowSceneActivation = false;

            while (scenePreload.progress < 0.9f) // Szene ist fast geladen
            {
                yield return null; // Warte, bis der Ladeprozess abgeschlossen ist
            }

            isSceneReady = true; // Szene ist bereit zur Aktivierung
        }

        private void ResetTransition()
        {
            transition = null;
            state = TransitionState.FadeIn;
            enabled = false;
        }
    }
}