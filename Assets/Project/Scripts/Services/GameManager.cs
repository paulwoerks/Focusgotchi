using Game.Data;
using UnityEngine;
using Game.Services.FileIO;

namespace Game.Services
{
    public class GameManager : MonoBehaviour
    {
        [Header("Libraries")]
        [SerializeField] MonstersDB monstersDB;
        [SerializeField] RaritiesDB raritiesDB;
        [SerializeField] GradientsDB gradientsDB;

        [Header("Save Data")]
        [SerializeField] SaveGameSO saveGame;

        void Awake()
        {
            Init();
            Load();
        }

        void OnApplicationPause(bool pause)
        {
            if (!pause)
                Load();
            else
                Save();
        }

        void OnApplicationQuit()
        {
            Save();
        }


        void Init()
        {
            if (!ServiceLocator.Instance.HasRegistered<SaveSystem>())
                ServiceLocator.Instance.Register(new SaveSystem());

            monstersDB.Initialize();
            raritiesDB.Initialize();
            gradientsDB.Initialize();
        }

        void Load()
        {
            saveGame.Load();
        }

        void Save()
        {
            saveGame.Save();
        }
    }
}
