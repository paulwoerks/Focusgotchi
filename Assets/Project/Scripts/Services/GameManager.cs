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
            saveGame.Load();
        }

        void OnApplicationPause(bool pause)
        {
            if (!pause)
                saveGame.LoadTimeStamp();
            else
                saveGame.SaveTimeStamp();
        }

        void OnApplicationQuit()
        {
            saveGame.SaveTimeStamp();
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
