using UnityEngine;
using Game.UI;

namespace Game.Data.Settings
{
    public class GameSettingsUI : MonoBehaviour
    {
        [SerializeField] GameSettingsSO settings;
        [SerializeField] ButtonUI frameRateButton;
        [SerializeField] ButtonUI graphicsQualityButton;
        [SerializeField] ButtonUI musicToggle;
        [SerializeField] ButtonUI sfxToggle;
        [SerializeField] ButtonUI languageButton;
        [SerializeField] ButtonUI hapticsToggle;

        void OnEnable()
        {
            musicToggle.SetActive(settings.Music.IsOn);
            musicToggle.SetText(settings.Music.IsOn ? "ON" : "OFF");

            sfxToggle.SetActive(settings.SFX.IsOn);
            sfxToggle.SetText(settings.SFX.IsOn ? "ON" : "OFF");

            UpdateGraphicsQualityButton();
            UpdateFrameRateButton();
            UpdateHapticsToggle();
            UpdateHapticsToggle();
            UpdateLanguageButton();
        }

        public void Save()
        {
            settings.Save();
        }
        public void SetNextLanguage()
        {
            settings.Language.SetNext();
            UpdateLanguageButton();
        }
        public void SetMusic()
        {
            settings.Music.Toggle();
            musicToggle.SetActive(settings.Music.IsOn);
            musicToggle.SetText(settings.Music.IsOn ? "ON" : "OFF");
        }

        public void SetSFX()
        {
            settings.SFX.Toggle();
            sfxToggle.SetActive(settings.SFX.IsOn);
            sfxToggle.SetText(settings.SFX.IsOn ? "ON" : "OFF");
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
            settings.Haptics.Set(!settings.Haptics.IsEnabled);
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
            hapticsToggle.SetActive(settings.Haptics.IsEnabled);
            hapticsToggle.SetText(settings.Haptics.IsEnabled ? "ON" : "OFF");
        }
    }
}
