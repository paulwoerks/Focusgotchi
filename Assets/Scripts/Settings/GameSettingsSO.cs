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
        void OnEnable()
        {
            SetSound();
            SetFrameRate(frameRate);
            SetQuality(graphicsQuality);
            SetLanguage(currentLanguage);
        }
        #region Sound
        [Title("Sound")]
        [SerializeField][Range(0f, 1f)] float musicVolume = 1f;
        [SerializeField][Range(0f, 1f)] float fxVolume = 1f;
        [SerializeField][Required] AudioMixer audioMixer;

        void SetSound()
        {
            SetMusic(musicVolume);
            SetFX(fxVolume);
        }
        public float GetMusic() => musicVolume;
        public float GetFX() => fxVolume;
        public void SetMusic(float volume)
        {
            musicVolume = volume;
            float db = -80 + (80 * volume);
            audioMixer.SetFloat("musicVol", db);
        }

        public void SetFX(float volume)
        {
            fxVolume = volume;
            float db = -80 + (80 * volume);
            audioMixer.SetFloat("fxVol", db);
        }
        #endregion

        #region Language
        [SerializeField] Locale currentLanguage;
        public string CurrentLanguage => LocalizationSettings.SelectedLocale.ToString();
        public void SetNextLanguage()
        {
            var locales = LocalizationSettings.AvailableLocales.Locales;
            int maxLanguages = locales.Count;

            int currentIndex = locales.IndexOf(LocalizationSettings.SelectedLocale);
            int nextIndex = (currentIndex + 1) % maxLanguages;
            SetLanguage(locales[nextIndex]);
        }

        void SetLanguage(Locale language)
        {
            this.currentLanguage = language;
            LocalizationSettings.SelectedLocale = this.currentLanguage;
        }
        #endregion

        #region Performance
        [Title("Performance")]

        public enum GraphicsQuality { Low, Medium, High }

        [SerializeField] GraphicsQuality graphicsQuality = GraphicsQuality.High;
        [SerializeField] int frameRate = 60;

        public GraphicsQuality Quality => graphicsQuality;
        public int FrameRate => frameRate;

        public void ToggleGraphicsQuality()
        {
            int nextQuality = ((int)graphicsQuality + 1) % 3;
            SetQuality((GraphicsQuality)nextQuality);
        }

        public void SetQuality(GraphicsQuality quality)
        {
            graphicsQuality = quality;
            QualitySettings.SetQualityLevel((int)graphicsQuality);
        }

        public void SetFrameRate(int frameRate)
        {
            this.frameRate = frameRate;
            Application.targetFrameRate = this.frameRate;
        }
        #endregion
    }
}
