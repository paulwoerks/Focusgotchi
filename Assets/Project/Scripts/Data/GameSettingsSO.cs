using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.Events;
using Game.Events;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Data/Game Settings")]
    public class GameSettingsSO : ScriptableObject
    {
        [SerializeField] bool debug;

        #region Language
        [SerializeField] Locale language;
        public string Language => LocalizationSettings.SelectedLocale.ToString();
        public string LanguageCode => LocalizationSettings.SelectedLocale.Identifier.Code;

        public void SetLanguage(string language)
        {
            if (string.IsNullOrEmpty(language))
                language = LanguageCode;

            List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
            Locale locale = locales.Find(l => l.Identifier.Code == language);
            if (locale == null) return;
            this.language = locale;
            LocalizationSettings.SelectedLocale = this.language;
        }

        public void SelectNextLanguage()
        {
            var availableLocales = LocalizationSettings.AvailableLocales.Locales;
            int currentIndex = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);

            int nextIndex = (currentIndex + 1) % availableLocales.Count;
            language = availableLocales[nextIndex];
            LocalizationSettings.SelectedLocale = this.language;
        }
        #endregion

        #region Music
        [SerializeField] bool isMusicOn = true;
        public bool IsMusicOn => isMusicOn;

        public void SetMusic(bool isOn)
        {
            isMusicOn = isOn;
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat("MusicVolume", db);
        }

        public void ToggleMusic()
        {
            SetMusic(!isMusicOn);
        }
        #endregion

        #region Sound
        [SerializeField] bool isSoundOn = true;
        public bool IsSoundOn => isSoundOn;

        public void SetSound(bool isOn)
        {
            isSoundOn = isOn;
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat("SFXVolume", db);
        }

        public void ToggleSound()
        {
            SetSound(!isSoundOn);
        }
        #endregion

        #region Graphics
        [SerializeField] int graphicsLevel = 2;
        public int GraphicsLevel => graphicsLevel;

        public void SetGraphicsLevel(int level)
        {
            this.graphicsLevel = level;
            QualitySettings.SetQualityLevel(level);
        }
        #endregion

        #region Framerate
        [SerializeField] int framerate = 60;
        public int Framerate => framerate;

        public void SetFramerate(int framerate)
        {
            this.framerate = framerate;
            Application.targetFrameRate = this.framerate;
        }
        #endregion

        #region Haptics
        [SerializeField] bool hasHaptics = true;
        public bool HasHaptics => hasHaptics;
        public void SetHaptics(bool hasHaptics)
        {
            this.hasHaptics = hasHaptics;
            OnSetHaptics?.Invoke(this.hasHaptics);
        }

        public void ToggleHaptics()
        {
            SetHaptics(!hasHaptics);
        }
        public UnityEvent<bool> OnSetHaptics;
        #endregion

        #region Debug
        public bool ShowConsole => OnShowConsole.Value;
        [SerializeField] BoolEventSO OnShowConsole;

        public void SetShowConsole(bool showConsole)
        {
            OnShowConsole.Invoke(showConsole);
        }

        public void ToggleShowConsole()
        {
            OnShowConsole.Invoke(!OnShowConsole.Value);
        }
        #endregion
        [Header("References")]
        [SerializeField] AudioMixer channel;


    }
}