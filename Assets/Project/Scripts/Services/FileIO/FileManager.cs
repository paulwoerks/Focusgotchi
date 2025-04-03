using UnityEngine;
using System;

namespace Game.Services.FileIO
{
    public class FileManager : MonoBehaviour
    {
        [SerializeField] SaveGameSO saveData;

        void Awake()
        {
            ServiceLocator.Instance.Register(new SaveSystem());
        }

        void OnEnable()
        {
            saveData.LoadGame();
        }

        void OnDisable()
        {
            saveData.SaveGame();
        }

        void OnDestroy()
        {
            ServiceLocator.Instance.Unregister<SaveSystem>();
        }

        void OnApplicationFocus(bool focus)
        {
            Action action = focus ? saveData.LoadTimeStamp : saveData.SaveTimeStamp;
            action.Invoke();
        }

        void OnApplicationQuit() => saveData.SaveTimeStamp();

    }
}
