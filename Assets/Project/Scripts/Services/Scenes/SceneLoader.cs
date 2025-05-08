using System.Collections;
using Game.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Services
{
    public class SceneLoader : MonoBehaviour
    {
        SceneReference sceneToLoad;
        [SerializeField] SceneReference currentlyLoadedScene; // default InitializationLoader

        Coroutine coroutine;

        [Header("Listening to ...")]
        [SerializeField] SceneRequestSO OnLoadingRequested;

        [Header("Broadcasting on ...")]
        [SerializeField] FadeEventSO OnFade;
        [SerializeField] VoidEventSO OnUnloadScene;

        void OnEnable()
        {
            OnLoadingRequested.Subscribe(LoadLevel, this);
        }

        void OnDisable()
        {
            OnLoadingRequested.Unsubscribe(LoadLevel, this);
            StopLoading();
        }


        void StopLoading()
        {
            if (coroutine == null) return;
            StopCoroutine(coroutine);
            coroutine = null;
        }

        void LoadLevel(SceneReference scene, float duration, Color fadeColor)
        {
            bool isLoading = coroutine != null;
            if (isLoading) return;

            sceneToLoad = scene;
            coroutine = StartCoroutine(LoadScene(duration, fadeColor));
        }

        IEnumerator LoadScene(float duration, Color fadeColor)
        {
            // Unload old scene with fade
            // Fade In
            OnFade.Invoke(1f, duration, fadeColor);
            if (currentlyLoadedScene == null)
            {
                currentlyLoadedScene = new SceneReference();
                currentlyLoadedScene.ScenePath = SceneManager.GetActiveScene().path;
            }
            OnUnloadScene.Invoke();
            AsyncOperation unloadOperaton = SceneManager.UnloadSceneAsync(currentlyLoadedScene);
            if (unloadOperaton != null) yield return new WaitUntil(() => unloadOperaton.isDone);

            yield return new WaitForSecondsRealtime(duration);

            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Additive);
            yield return new WaitUntil(() => loadOperation.isDone);
            OnFade.Invoke(0f, duration, fadeColor);

            currentlyLoadedScene = sceneToLoad;

            Scene newScene = SceneManager.GetSceneByName(currentlyLoadedScene.SceneName);
            SceneManager.SetActiveScene(newScene);

            coroutine = null;
        }
    }
}
