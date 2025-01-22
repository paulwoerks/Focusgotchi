using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.Events;

namespace Game.Data.Settings
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Data/Game Settings")]
    public class GameSettingsSO : ScriptableObject
    {
        public LanguageSetting Language;
        public MusicSetting Music;
        public SFXSetting SFX;
        public QualitySetting GraphicsQuality;
        public FrameRateSetting FrameRate;
        public HapticsSetting Haptics;

        private void OnEnable() => Load();

        public void Load()
        {
            Language.Load();
            Music.Load();
            SFX.Load();
            GraphicsQuality.Load();
            FrameRate.Load();
            Haptics.Load();
        }

        public void Save()
        {
            Language.Save();
            Music.Save();
            SFX.Save();
            GraphicsQuality.Save();
            FrameRate.Save();
            Haptics.Save();
        }
    }
    [System.Serializable]
    public class LanguageSetting
    {
        [SerializeField] Locale currentLanguage;

        private const string KEY = "Language";

        public void Load()
        {
            string savedLanguage = PlayerPrefs.GetString(KEY, LocalizationSettings.SelectedLocale.ToString());

            if (string.IsNullOrEmpty(savedLanguage))
            {
                Debug.LogWarning("Language was null or empty");
                return;
            }

            List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
            Locale locale = locales.Find(l => l.Identifier.Code == savedLanguage);
            if (locale == null)
            {
                Debug.LogWarning($"{savedLanguage} is not identified");
                return;
            }
            Set(locale);
        }

        public void Save()
        {
            PlayerPrefs.SetString(KEY, LocalizationSettings.SelectedLocale.Identifier.Code.ToString());
        }
        public Locale Get() => currentLanguage;

        public void Set(string language)
        {
            if (string.IsNullOrEmpty(language)) return;

            List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
            Locale locale = locales.Find(l => l.Identifier.Code == language);
            if (locale != null) Set(locale);
        }
        public void Set(Locale language)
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

            Set(availableLocales[nextIndex]);
        }
    }
    [System.Serializable]
    public class MusicSetting
    {
        [SerializeField, Range(0f, 1f)] float volume = 1f;
        [SerializeField] AudioMixer channel;
        private const string KEY = "MusicVolume";
        public float Get() => volume;
        public void Load()
        {
            volume = PlayerPrefs.GetFloat(KEY, 1f);
            Set(volume);
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(KEY, volume);
        }

        public void Set(float volume)
        {
            this.volume = volume;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }
    }
    [System.Serializable]
    public class SFXSetting
    {
        [SerializeField, Range(0f, 1f)] float volume = 1f;
        [SerializeField] AudioMixer channel;
        private const string KEY = "SFXVolume";
        public float Get() => volume;
        public void Load()
        {
            volume = PlayerPrefs.GetFloat(KEY, 1f);
            Set(volume);
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(KEY, volume);
        }

        public void Set(float volume)
        {
            this.volume = volume;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }
    }

    [System.Serializable]
    public class QualitySetting
    {
        [SerializeField] int level = 2;

        private const string KEY = "QualityLevel";

        public int Get() => level;

        public void Load()
        {
            Set(PlayerPrefs.GetInt(KEY, 2));
        }

        public void Save()
        {
            PlayerPrefs.SetInt(KEY, level);
        }

        public void Set(int level)
        {
            this.level = level;
            QualitySettings.SetQualityLevel(this.level);
        }

    }

    [System.Serializable]
    public class FrameRateSetting
    {
        [SerializeField] int frameRate = 60;
        private const string KEY = "FameRate";

        public int Get() => frameRate;
        public void Load()
        {
            Set(PlayerPrefs.GetInt(KEY, 60));
        }
        public void Save()
        {
            PlayerPrefs.SetInt(KEY, frameRate);
        }
        public void Set(int frameRate)
        {
            this.frameRate = frameRate;
            Application.targetFrameRate = this.frameRate;
        }
    }

    [System.Serializable]
    public class HapticsSetting
    {
        [SerializeField] bool isEnabled = true;
        public bool IsEnabled => isEnabled;
        private const string KEY = "isHapticsEnabled";

        public UnityEvent<bool> OnSetHaptics;

        public void Load()
        {
            Set(PlayerPrefs.GetInt(KEY, 1) == 1 ? true : false);
        }

        public void Save()
        {
            PlayerPrefs.SetInt(KEY, isEnabled == true ? 1 : 0);
        }
        public void Set(bool enable)
        {
            isEnabled = enable;
            OnSetHaptics?.Invoke(isEnabled);
        }
    }
}