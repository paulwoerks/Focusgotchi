using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Services
{
    public class InitializationLoader : MonoBehaviour
    {
        [SerializeField] SceneReference persistentManagers;
        [SerializeField] SceneReference mainMenu;

        private void Start()
        {
            StartCoroutine(LoadManagersThenMenu());
        }

        private IEnumerator LoadManagersThenMenu()
        {
            AsyncOperation loadManagers = SceneManager.LoadSceneAsync(persistentManagers, LoadSceneMode.Additive);

            // Warten bis die Szene vollständig geladen ist
            yield return new WaitUntil(() => loadManagers.isDone);

            Debug.Log("Managers loaded!");

            // Jetzt das Main Menu laden (als neue Hauptszene)
            SceneManager.LoadSceneAsync(mainMenu, LoadSceneMode.Single);
        }
    }
}
