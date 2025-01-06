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

        void OnEnable()
        {
            musicSlider.value = settings.GetMusic();
            fxSlider.value = settings.GetFX();
            frameRate.SetText($"{settings.FrameRate} FPS");
            UpdateQualityText();
            UpdateLanguageUI();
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
                    text = "Performance";
                    break;
                case GameSettingsSO.GraphicsQuality.Medium:
                    text = "Balanced";
                    break;
                case GameSettingsSO.GraphicsQuality.High:
                    text = "Beautiful";
                    break;
            }
            graphicsQuality.SetText(text);
        }
    }
}
