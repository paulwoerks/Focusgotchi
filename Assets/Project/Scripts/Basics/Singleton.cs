using Game.Services;
using UnityEngine;
using UnityEngine.Events;

namespace Game
{
    public class Singleton : MonoBehaviour
    {
        public static Singleton Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                ServiceRegistry.UnregisterAll();
                Instance = null;
            }
        }
    }
}
