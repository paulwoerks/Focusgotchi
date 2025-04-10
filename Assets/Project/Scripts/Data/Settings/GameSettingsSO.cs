using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.Events;
using Game.Services;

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

        //private void OnEnable() => Load();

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
            string savedLanguage = ServiceRegistry.FileIO.Load(KEY, LocalizationSettings.SelectedLocale.Identifier.ToString());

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
            ServiceRegistry.FileIO.Save(KEY, LocalizationSettings.SelectedLocale.Identifier.Code.ToString());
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
        bool isOn = true;
        [SerializeField] AudioMixer channel;
        private const string KEY = "MusicVolume";
        public bool IsOn => isOn;
        public void Load()
        {
            isOn = ServiceRegistry.FileIO.Load(KEY, 1) == 0 ? false : true;
            Set();
        }

        public void Save()
        {
            int volume = isOn ? 1 : 0;
            ServiceRegistry.FileIO.Save(KEY, volume);
        }

        public void Set()
        {
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }

        public void Toggle()
        {
            isOn = !isOn;
            Set();
        }
    }
    [System.Serializable]
    public class SFXSetting
    {
        bool isOn = true;
        [SerializeField] AudioMixer channel;
        private const string KEY = "SFXVolume";
        public bool IsOn => isOn;
        public void Load()
        {
            isOn = ServiceRegistry.FileIO.Load(KEY, 1) == 0 ? false : true;
            Set();
        }

        public void Save()
        {
            int volume = isOn ? 1 : 0;
            ServiceRegistry.FileIO.Save(KEY, volume);
        }

        public void Set()
        {
            int volume = isOn ? 1 : 0;
            float db = Mathf.Lerp(-80, 0, volume);
            channel.SetFloat(KEY, db);
        }

        public void Toggle()
        {
            isOn = !isOn;
            Set();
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
            Set(ServiceRegistry.FileIO.Load(KEY, 2));
        }

        public void Save()
        {
            ServiceRegistry.FileIO.Save(KEY, level);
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
            Set(ServiceRegistry.FileIO.Load(KEY, 60));
        }
        public void Save()
        {
            ServiceRegistry.FileIO.Save(KEY, frameRate);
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
            Set(ServiceRegistry.FileIO.Load(KEY, 1) == 1 ? true : false);
        }

        public void Save()
        {
            ServiceRegistry.FileIO.Save(KEY, isEnabled == true ? 1 : 0);
        }
        public void Set(bool enable)
        {
            isEnabled = enable;
            OnSetHaptics?.Invoke(isEnabled);
        }
    }
}