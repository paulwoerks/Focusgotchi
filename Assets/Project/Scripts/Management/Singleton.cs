using UnityEngine;
using Game.Management.Pooling;
using Game.Management.Audio;
using Game.Management.Input;

namespace Game.Management
{
    public class Singleton : MonoBehaviour
    {
        public static Singleton Instance { get; private set; }

        Pooler pooler;
        AudioPooler audioPooler;
        SceneHandler sceneHandler;
        InputReader inputReader;
        DatabaseHandler databaseHandler;
        public static AudioPooler Audio => Instance.audioPooler;
        public static Pooler Pooler => Instance.pooler;
        public static SceneHandler SceneHandler => Instance.sceneHandler;
        public static InputReader InputReader => Instance.inputReader;

        public static DatabaseHandler Database => Instance.databaseHandler;
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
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
            inputReader = GetComponentInChildren<InputReader>();
            databaseHandler = GetComponentInChildren<DatabaseHandler>();
        }
    }
}
