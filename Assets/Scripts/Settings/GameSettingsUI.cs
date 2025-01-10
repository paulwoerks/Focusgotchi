using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Settings
{
    public class GameSettingsUI : MonoBehaviour
    {
        [SerializeField] GameSettingsSO settings;
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider sfxSlider;
        [SerializeField] ToggleGroup graphicsQualityToggles;
        [SerializeField] ToggleGroup frameRateToggles;
        [SerializeField] Toggle haptics;

        void OnEnable()
        {
            SetMusicUI();
            SetSFXUI();
            SetGraphicsQualityUI();
            SetFrameRateUI();
            SetHapticsUI();
        }

        public void Save()
        {
            settings.Save();
        }
        public void SetNextLanguage()
        {
            settings.Language.SetNext();
        }
        public void SetLanguage(string language) => settings.Language.Set(language);
        public void SetMusic(float volume) => settings.Music.Set(volume);
        public void SetSFX(float volume) => settings.SFX.Set(volume);
        public void SetQualityLevel(int level) => settings.GraphicsQuality.Set(level);
        public void SetFrameRate(int frameRate) => settings.FrameRate.Set(frameRate);
        public void SetHapticsEnabled(bool isEnabled) => settings.Haptics.Set(isEnabled);

        void SetMusicUI() => musicSlider.value = settings.Music.Get();
        void SetSFXUI() => sfxSlider.value = settings.SFX.Get();

        void SetGraphicsQualityUI()
        {
            int activeIndex = settings.GraphicsQuality.Get();
            Toggle toggle = graphicsQualityToggles.transform.GetChild(activeIndex).GetComponent<Toggle>();
            toggle.isOn = true;
        }
        void SetFrameRateUI()
        {
            int activeIndex = settings.FrameRate.Get() == 60 ? 1 : 0;
            Toggle toggle = frameRateToggles.transform.GetChild(activeIndex).GetComponent<Toggle>();
            toggle.isOn = true;
        }
        void SetHapticsUI() => haptics.isOn = settings.Haptics.IsEnabled;
    }
}
