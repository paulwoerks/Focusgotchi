using UnityEngine;
using Game.Management.Pooling;
using UnityEngine.Scripting;

namespace Game.Management
{
    [Preserve] // Prevents Unity from stripping this class in IL2CPP builds
    public class Singleton : MonoBehaviour
    {
        private static Singleton instance;
        public static Singleton Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<Singleton>();
                    if (instance == null)
                    {
                        Debug.LogError("No Singleton instance found in the scene!");
                    }
                }
                return instance;
            }
        }

        private Pooler pooler;
        public static Pooler Pooler => Instance?.pooler;
        void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate Singleton detected. Destroying this instance.");
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            SetReferences();
        }

        private void SetReferences()
        {
            pooler = GetComponentInChildren<Pooler>();

            // Log warnings if components are missing
            if (pooler == null) Debug.LogWarning("Pooler component is missing in Singleton.");
        }
    }
}