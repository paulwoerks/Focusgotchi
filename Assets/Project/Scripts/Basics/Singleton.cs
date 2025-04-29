using Game.Services;
using UnityEngine;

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
                Debug.LogWarning($"Duplicate Singleton detected: {gameObject.name}. Destroying the new one.");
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