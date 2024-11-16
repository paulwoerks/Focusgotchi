using UnityEngine;
using Game.Management.Pooling;
using Game.Management.Audio;

namespace Game.Management
{
    public class Singleton : MonoBehaviour
    {
        public static Singleton Instance { get; private set; }

        Pooler pooler;
        AudioPooler audioPooler;
        SceneHandler sceneHandler;
        public static AudioPooler Audio => Instance.audioPooler;
        public static Pooler Pooler => Instance.pooler;
        public static SceneHandler SceneHandler => Instance.sceneHandler;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            SetReferences();
        }

        void SetReferences()
        {
            pooler = GetComponentInChildren<Pooler>();
            audioPooler = GetComponentInChildren<AudioPooler>();
            sceneHandler = GetComponentInChildren<SceneHandler>();
        }
    }
}
