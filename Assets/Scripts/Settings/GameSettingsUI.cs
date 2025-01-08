using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Settings
{
    public class GameSettingsUI : MonoBehaviour
    {
        [SerializeField] GameSettingsSO settings;
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider fxSlider;

        [SerializeField] TextMeshProUGUI frameRate;
        [SerializeField] TextMeshProUGUI graphicsQuality;
        [SerializeField] TextMeshProUGUI language;
        [SerializeField] Image localeImage;

        [SerializeField] Sprite icon_EN;
        [SerializeField] Sprite icon_DE;
        [SerializeField] Toggle haptics;

        void OnEnable()
        {
            musicSlider.value = settings.MusicVolume;
            fxSlider.value = settings.FXVolume;
            frameRate.SetText($"{settings.FrameRate} FPS");
            UpdateQualityText();
            UpdateLanguageUI();
            haptics.isOn = settings.HasHaptics;
        }

        public void ToggleFramerate()
        {
            int newFrameRate = settings.FrameRate == 60 ? 30 : 60;
            settings.SetFrameRate(newFrameRate);
            frameRate.SetText($"{settings.FrameRate} FPS");
        }

        void UpdateLanguageUI()
        {
            language.SetText(settings.CurrentLanguage);
            switch (settings.CurrentLanguage.ToString())
            {
                case "English":
                    localeImage.sprite = icon_EN;
                    break;
                case "Deutsch":
                    localeImage.sprite = icon_DE;
                    break;
            }
        }

        public void SetNextLanguage()
        {
            settings.SetNextLanguage();
            UpdateLanguageUI();
        }

        public void ToggleGraphicsQuality()
        {
            settings.ToggleGraphicsQuality();
            UpdateQualityText();
        }

        void UpdateQualityText()
        {
            string text = "";
            switch (settings.Quality)
            {
                case GameSettingsSO.GraphicsQuality.Low:
                    text = "Low";
                    break;
                case GameSettingsSO.GraphicsQuality.Medium:
                    text = "Medium";
                    break;
                case GameSettingsSO.GraphicsQuality.High:
                    text = "High";
                    break;
            }
            graphicsQuality.SetText(text);
        }
    }
}
