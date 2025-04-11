using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.Events;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Data/Game Settings")]
    public class GameSettingsSO : ScriptableObject
    {
        [SerializeField] bool debug;
        public LanguageSetting Language;
        public MusicSetting Music;
        public SoundSetting Sound;
        public QualitySetting GraphicsQuality;
        public FrameRateSetting FrameRate;
        public HapticsSetting Haptics;

    }
    [System.Serializable]
    public class LanguageSetting
    {
        [SerializeField] Locale currentLanguage;
        public string Get() => LocalizationSettings.SelectedLocale.Identifier.Code;

        public void Set(string language)
        {
            if (string.IsNullOrEmpty(language))
            {
                language = Get();
            }

            List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
            Locale locale = locales.Find(l => l.Identifier.Code == language);
            if (locale != null) SetLocale(locale);
        }
        public void SetLocale(Locale language)
        {
            currentLanguage = language;
            LocalizationSettings.SelectedLocale = currentLanguage;
        }

        public void SetNext()
        {
            var availableLocales = LocalizationSettings.AvailableLocales.Locales;
            int currentIndex = availableLocales.IndexOf(LocalizationSettings.SelectedLocale);

            // Get the next index, looping back to the start if necessary
            int nextIndex = (currentIndex + 1) % availableLocales.Count;

            SetLocale(availableLocales[nextIndex]);
        }
    }
    [System.Serializable]
    public class MusicSetting
    {
        bool isOn = true;
        [SerializeField] AudioMixer channel;
        private const string KEY = "MusicVolume";
        public void Set(bool isOn)
        {
            this.isOn = isOn;
            Apply();
        }

        public bool Get() => isOn;

        void Apply()
        {
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }

        public void Toggle() => Set(!isOn);
    }
    [System.Serializable]
    public class SoundSetting
    {
        bool isOn = true;
        [SerializeField] AudioMixer channel;
        private const string KEY = "SFXVolume";
        public void Set(bool isOn)
        {
            this.isOn = isOn;
            Apply();
        }
        public bool Get() => isOn;

        void Apply()
        {
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }

        public void Toggle() => Set(!isOn);
    }

    [System.Serializable]
    public class QualitySetting
    {
        [SerializeField] int level = 2;

        private const string KEY = "QualityLevel";

        public int Get() => level;
        public void Set(int level)
        {
            this.level = level;
            Apply();
        }

        void Apply() => QualitySettings.SetQualityLevel(level);
    }

    [System.Serializable]
    public class FrameRateSetting
    {
        [SerializeField] int frameRate = 60;
        private const string KEY = "FameRate";

        public int Get() => frameRate;
        public void Set(int frameRate)
        {
            this.frameRate = frameRate;
            Apply();
        }

        void Apply()
        {
            Application.targetFrameRate = this.frameRate;
        }
    }

    [System.Serializable]
    public class HapticsSetting
    {
        [SerializeField] bool isEnabled = true;
        private const string KEY = "isHapticsEnabled";

        public UnityEvent<bool> OnSetHaptics;
        public void Set(bool enable)
        {
            isEnabled = enable;
            OnSetHaptics?.Invoke(isEnabled);
        }
        public bool Get() => isEnabled;
    }
}