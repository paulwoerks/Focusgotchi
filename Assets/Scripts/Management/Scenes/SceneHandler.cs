using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Game.Management
{
    public class SceneHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Animator transitionAnimator;
        [SerializeField] Image image;

        Coroutine transitionRoutine;
        AsyncOperation scenePreload;
        bool isSceneReady = false;

        public void StartTransition(SceneTransition transition)
        {
            if (transitionRoutine != null)
            {
                Debug.LogWarning("Transition ignored: Other transition still active.");
                return;
            }

            if (transition.time <= 0f)
            {
                SceneManager.LoadSceneAsync(transition.scene);
                return;
            }
            else
            {
                transitionRoutine = StartCoroutine(Transition(transition));
            }
        }

        IEnumerator PreloadScene(SceneReference scene)
        {
            scenePreload = SceneManager.LoadSceneAsync(scene);
            scenePreload.allowSceneActivation = false;
            while (!scenePreload.isDone)
            {
                isSceneReady = scenePreload.progress >= 0.9f;
                yield return null;
            }
            yield return null;
        }

        IEnumerator Transition(SceneTransition transition)
        {
            float animationTime = 1f / transition.time;
            transitionAnimator.speed = animationTime;

            image.color = transition.color;
            transitionAnimator.Play("Fade In");

            yield return new WaitForSeconds(transition.time / 2f);
            StartCoroutine(PreloadScene(transition.scene));
            while (!isSceneReady) yield return null;
            scenePreload.allowSceneActivation = true;
            transitionRoutine = null;
            transitionAnimator.Play("Fade Out");
        }
    }
}
