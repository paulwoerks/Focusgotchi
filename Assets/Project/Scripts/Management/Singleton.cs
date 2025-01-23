using UnityEngine;
using Game.Management.Pooling;
using Game.Management.Audio;
using Game.Management.Input;
using Game.Data;

namespace Game.Management
{
    public class Singleton : MonoBehaviour
    {
        public static Singleton Instance { get; private set; }

        Pooler pooler;
        AudioPooler audioPooler;
        SceneHandler sceneHandler;
        InputReader inputReader;
        PresetsDB presetsDB;
        public static AudioPooler Audio => Instance.audioPooler;
        public static Pooler Pooler => Instance.pooler;
        public static SceneHandler SceneHandler => Instance.sceneHandler;
        public static InputReader InputReader => Instance.inputReader;

        public static PresetsDB PresetsDB => Instance.presetsDB;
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
            presetsDB = GetComponentInChildren<PresetsDB>();
        }
    }
}
