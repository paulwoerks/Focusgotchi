using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Services
{
    public class EditorColdStartup : MonoBehaviour
    {
        [SerializeField] SceneReference persistentManagers;

        void Awake()
        {
            if (!SceneManager.GetSceneByName(persistentManagers.SceneName).isLoaded)
            {
                SceneManager.LoadSceneAsync(persistentManagers, LoadSceneMode.Additive);
            }
        }
    }
}
