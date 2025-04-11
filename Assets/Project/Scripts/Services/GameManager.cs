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
        }

        void OnApplicationPause(bool pause)
        {
            if (!pause)
                saveGame.Load();
            else
                saveGame.Save();
        }

        void OnApplicationQuit()
        {
            saveGame.Save();
        }


        void Init()
        {
            if (!ServiceLocator.Instance.HasRegistered<SaveSystem>())
                ServiceLocator.Instance.Register(new SaveSystem());

            monstersDB.Initialize();
            raritiesDB.Initialize();
            gradientsDB.Initialize();
        }
    }
}
