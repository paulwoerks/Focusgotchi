using UnityEngine;
using UnityEngine.Audio;
using Sirenix.OdinInspector;
using System;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Game.Settings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Game Settings")]
    public class GameSettingsSO : ScriptableObject
    {
        [Title("Sound")]
        [SerializeField, Range(0f, 1f)] private float musicVolume = 1f;
        public float MusicVolume => musicVolume;
        [SerializeField, Range(0f, 1f)] private float fxVolume = 1f;
        public float FXVolume => fxVolume;
        [SerializeField, Required] private AudioMixer audioMixer;

        [Title("Language")]
        [SerializeField] private Locale currentLanguage;

        [Title("Performance")]
        public enum GraphicsQuality { Low, Medium, High }
        [SerializeField] private GraphicsQuality graphicsQuality = GraphicsQuality.High;
        [SerializeField] private int frameRate = 60;

        [Title("Haptics")]
        [SerializeField] bool hasHaptics;
        public bool HasHaptics => hasHaptics;
        public Action<bool> OnHapticsChange;

        private const string MusicVolKey = "MusicVol";
        private const string FXVolKey = "FXvol";
        private const string GraphicsQualityKey = "GraphicsQuality";
        private const string FramerateKey = "Framerate";
        private const string LanguageKey = "CurrentLanguage";
        private const string HapticsKey = "HasHaptics";

        public string CurrentLanguage => LocalizationSettings.SelectedLocale.ToString();
        public GraphicsQuality Quality => graphicsQuality;
        public int FrameRate => frameRate;

        private void Start() => LoadSettings();

        [Button("Load")]
        private void LoadSettings()
        {
            musicVolume = PlayerPrefs.GetFloat(MusicVolKey, 1f);
            fxVolume = PlayerPrefs.GetFloat(FXVolKey, 1f);
            frameRate = PlayerPrefs.GetInt(FramerateKey, 60);
            hasHaptics = PlayerPrefs.GetInt(HapticsKey, 1) == 1 ? true : false;

            string quality = PlayerPrefs.GetString(GraphicsQualityKey, GraphicsQuality.High.ToString());
            graphicsQuality = Enum.TryParse(quality, out GraphicsQuality parsedQuality) ? parsedQuality : GraphicsQuality.High;

            string savedLanguage = PlayerPrefs.GetString(LanguageKey, null);
            if (!string.IsNullOrEmpty(savedLanguage))
            {
                var locales = LocalizationSettings.AvailableLocales.Locales;
                var locale = locales.Find(l => l.Identifier.Code == savedLanguage);
                if (locale != null)
                {
                    SetLanguage(locale);
                }
            }

            ApplyAudioSettings();
            ApplyPerformanceSettings();
            SetHaptics(hasHaptics);

            SaveSettings();
        }

        [Button("Save")]
        public void SaveSettings()
        {
            PlayerPrefs.SetFloat(MusicVolKey, musicVolume);
            PlayerPrefs.SetFloat(FXVolKey, fxVolume);
            PlayerPrefs.SetString(GraphicsQualityKey, graphicsQuality.ToString());
            PlayerPrefs.SetInt(FramerateKey, frameRate);
            PlayerPrefs.SetInt(HapticsKey, hasHaptics == true ? 1 : 0);

            if (currentLanguage != null) PlayerPrefs.SetString(LanguageKey, currentLanguage.Identifier.Code);
        }

        #region Audio
        private void ApplyAudioSettings()
        {
            UpdateAudioMixerVolume("musicVol", musicVolume);
            UpdateAudioMixerVolume("fxVol", fxVolume);
        }

        private void UpdateAudioMixerVolume(string parameter, float volume)
        {
            float db = Mathf.Lerp(-80, 0, volume);
            audioMixer.SetFloat(parameter, db);
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            UpdateAudioMixerVolume("musicVol", musicVolume);
        }

        public void SetFXVolume(float volume)
        {
            fxVolume = Mathf.Clamp01(volume);
            UpdateAudioMixerVolume("fxVol", fxVolume);
        }
        #endregion

        #region Language
        public void SetNextLanguage()
        {
            var locales = LocalizationSettings.AvailableLocales.Locales;
            int nextIndex = (locales.IndexOf(LocalizationSettings.SelectedLocale) + 1) % locales.Count;
            SetLanguage(locales[nextIndex]);
        }

        private void SetLanguage(Locale language)
        {
            currentLanguage = language;
            LocalizationSettings.SelectedLocale = language;
        }
        #endregion

        #region Performance
        public void ToggleGraphicsQuality()
        {
            graphicsQuality = (GraphicsQuality)(((int)graphicsQuality + 1) % Enum.GetValues(typeof(GraphicsQuality)).Length);
            ApplyPerformanceSettings();
        }

        private void ApplyPerformanceSettings()
        {
            QualitySettings.SetQualityLevel((int)graphicsQuality);
            Application.targetFrameRate = frameRate;
        }

        public void SetGraphicsQuality(GraphicsQuality quality)
        {
            graphicsQuality = quality;
            QualitySettings.SetQualityLevel((int)graphicsQuality);
        }

        public void SetFrameRate(int targetFrameRate)
        {
            frameRate = targetFrameRate;
            Application.targetFrameRate = frameRate;
        }
        #endregion

        #region Haptics
        public void SetHaptics(bool hasHaptics)
        {
            this.hasHaptics = hasHaptics;
            OnHapticsChange?.Invoke(this.hasHaptics);
        }
        #endregion
    }
}