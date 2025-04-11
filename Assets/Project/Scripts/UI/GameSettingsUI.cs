using UnityEngine;
using Game.Data;
using Game.Services.FileIO;

namespace Game.UI
{
    public class GameSettingsUI : MonoBehaviour
    {
        [SerializeField] GameSettingsSO settings;
        [SerializeField] SaveGameSO saveGame;
        [SerializeField] ButtonUI frameRateButton;
        [SerializeField] ButtonUI graphicsQualityButton;
        [SerializeField] ButtonUI musicToggle;
        [SerializeField] ButtonUI sfxToggle;
        [SerializeField] ButtonUI languageButton;
        [SerializeField] ButtonUI hapticsToggle;

        void OnEnable()
        {
            musicToggle.SetActive(settings.Music.Get());
            musicToggle.SetText(settings.Music.Get() ? "ON" : "OFF");

            sfxToggle.SetActive(settings.Sound.Get());
            sfxToggle.SetText(settings.Sound.Get() ? "ON" : "OFF");

            UpdateGraphicsQualityButton();
            UpdateFrameRateButton();
            UpdateHapticsToggle();
            UpdateHapticsToggle();
            UpdateLanguageButton();
        }

        public void Save()
        {
            saveGame.Save();
        }
        public void SetNextLanguage()
        {
            settings.Language.SetNext();
            UpdateLanguageButton();
        }
        public void SetMusic()
        {
            settings.Music.Toggle();
            musicToggle.SetActive(settings.Music.Get());
            musicToggle.SetText(settings.Music.Get() ? "ON" : "OFF");
        }

        public void SetSFX()
        {
            settings.Sound.Toggle();
            sfxToggle.SetActive(settings.Sound.Get());
            sfxToggle.SetText(settings.Sound.Get() ? "ON" : "OFF");
        }
        public void SetNextQualityLevel()
        {
            settings.GraphicsQuality.Set((settings.GraphicsQuality.Get() + 1) % 3);
            UpdateGraphicsQualityButton();
        }
        public void SetNextFrameRate()
        {
            settings.FrameRate.Set(settings.FrameRate.Get() == 60 ? 30 : 60);
            UpdateFrameRateButton();
        }
        public void SetHaptics()
        {
            settings.Haptics.Set(!settings.Haptics.Get());
            UpdateHapticsToggle();
        }

        void UpdateGraphicsQualityButton()
        {
            string qualityLevel = "";
            switch (settings.GraphicsQuality.Get())
            {
                case 0:
                    qualityLevel = "Low";
                    break;
                case 1:
                    qualityLevel = "Balanced";
                    break;
                case 2:
                    qualityLevel = "High";
                    break;
            }
            graphicsQualityButton.SetText(qualityLevel);
        }
        void UpdateFrameRateButton()
        {
            frameRateButton.SetText(settings.FrameRate.Get().ToString());
        }
        void UpdateLanguageButton()
        {
            languageButton.SetText(settings.Language.Get().ToString());
        }
        void UpdateHapticsToggle()
        {
            hapticsToggle.SetActive(settings.Haptics.Get());
            hapticsToggle.SetText(settings.Haptics.Get() ? "ON" : "OFF");
        }
    }
}
