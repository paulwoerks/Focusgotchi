using UnityEngine;
using Game.Data;

namespace Game.UI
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

        string GetKey(bool isOn) => isOn ? "ON" : "OFF";

        void OnEnable()
        {
            musicToggle.SetActive(settings.IsMusicOn);
            musicToggle.SetText(GetKey(settings.IsMusicOn));

            sfxToggle.SetActive(settings.IsSoundOn);
            sfxToggle.SetText(GetKey(settings.IsSoundOn));

            UpdateGraphicsQualityButton();
            UpdateFrameRateButton();
            UpdateHapticsToggle();
            UpdateHapticsToggle();
            UpdateLanguageButton();
        }

        public void SetNextLanguage()
        {
            settings.SelectNextLanguage();
            UpdateLanguageButton();
        }
        public void SetMusic()
        {
            settings.ToggleMusic();
            musicToggle.SetActive(settings.IsMusicOn);
            musicToggle.SetText(GetKey(settings.IsMusicOn));
        }

        public void SetSFX()
        {
            settings.ToggleSound();
            sfxToggle.SetActive(settings.IsSoundOn);
            sfxToggle.SetText(GetKey(settings.IsSoundOn));
        }
        public void SetNextQualityLevel()
        {
            settings.SetGraphicsLevel((settings.GraphicsLevel + 1) % 3);
            UpdateGraphicsQualityButton();
        }
        public void SetNextFrameRate()
        {
            settings.SetFramerate(settings.Framerate == 60 ? 30 : 60);
            UpdateFrameRateButton();
        }
        public void SetHaptics()
        {
            settings.ToggleHaptics();
            UpdateHapticsToggle();
        }

        void UpdateGraphicsQualityButton()
        {
            string qualityLevel = "";
            switch (settings.GraphicsLevel)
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
            frameRateButton.SetText(settings.Framerate.ToString());
        }
        void UpdateLanguageButton()
        {
            languageButton.SetText(settings.Language.ToString());
        }
        void UpdateHapticsToggle()
        {
            hapticsToggle.SetActive(settings.HasHaptics);
            hapticsToggle.SetText(GetKey(settings.HasHaptics));
        }
    }
}
