using Game.Data;
using UnityEngine;
using Game.Services.FileIO;
using Game.Events;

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

        [Header("Broadcasting on ...")]
        [SerializeField] BoolEventSO OnGamePaused;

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
            {
                saveGame.SaveTimeStamp();
                OnGamePaused.Invoke(true);
            }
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
