using UnityEngine;
using Game.Data;
using UnityEngine.Localization;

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
        [SerializeField] ButtonUI consoleToggle;

        [SerializeField] LocalizedString on;
        [SerializeField] LocalizedString off;

        LocalizedString GetLocalizedOnOff(bool isOn) => isOn ? on : off;

        [SerializeField] LocalizedString Grahpics_Low;
        [SerializeField] LocalizedString Grahpics_Mid;
        [SerializeField] LocalizedString Grahpics_High;

        void OnEnable()
        {
            musicToggle.SetActive(settings.IsMusicOn);
            musicToggle.SetText(GetLocalizedOnOff(settings.IsMusicOn));

            sfxToggle.SetActive(settings.IsSoundOn);
            sfxToggle.SetText(GetLocalizedOnOff(settings.IsSoundOn));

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
            musicToggle.SetText(GetLocalizedOnOff(settings.IsMusicOn));
        }

        public void SetSFX()
        {
            settings.ToggleSound();
            sfxToggle.SetActive(settings.IsSoundOn);
            sfxToggle.SetText(GetLocalizedOnOff(settings.IsSoundOn));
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

        public void SetConsole()
        {
            settings.ToggleShowConsole();
            UpdateConsoleToggle();
        }

        void UpdateGraphicsQualityButton()
        {
            LocalizedString qualityLevel = Grahpics_Low;
            switch (settings.GraphicsLevel)
            {
                case 0:
                    qualityLevel = Grahpics_Low;
                    break;
                case 1:
                    qualityLevel = Grahpics_Mid;
                    break;
                case 2:
                    qualityLevel = Grahpics_High;
                    break;
            }
            graphicsQualityButton.SetText(qualityLevel);
        }
        void UpdateFrameRateButton()
        {
            frameRateButton.SetManualText(settings.Framerate.ToString());
        }
        void UpdateLanguageButton()
        {
            string language = settings.Language.ToString();
            languageButton.SetManualText(language);
        }
        void UpdateHapticsToggle()
        {
            hapticsToggle.SetActive(settings.HasHaptics);
            hapticsToggle.SetText(GetLocalizedOnOff(settings.HasHaptics));
        }

        void UpdateConsoleToggle()
        {
            consoleToggle.SetActive(settings.ShowConsole);
            consoleToggle.SetText(GetLocalizedOnOff(settings.ShowConsole));
        }
    }
}
