using UnityEngine;

namespace Game.Data.Settings
{
    public class GameSettingsHandler : MonoBehaviour
    {
        [SerializeField] GameSettingsSO gameSettings;
        void Awake()
        {
            gameSettings.Load();
        }

        void OcationQuit()
        {
            gameSettings.Save();
        }
    }
}
