using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Services
{
    public class InitializationLoader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] SceneReference persistentManagers;
        [SerializeField] SceneReference startScene;
        [Header("Broadcasting on ...")]
        [SerializeField] SceneRequestSO SceneRequestChannel;

        void Awake()
        {
            StartCoroutine(LoadManagersThenMenu());
        }

        private IEnumerator LoadManagersThenMenu()
        {
            AsyncOperation loadManagers = SceneManager.LoadSceneAsync(persistentManagers, LoadSceneMode.Additive);
            yield return new WaitUntil(() => loadManagers.isDone);
            if (debug) Debug.Log("Managers loaded! Requesting StartScene");
            SceneRequestChannel.Invoke(startScene, 0, Color.black);
        }
    }
}
