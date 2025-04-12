namespace Game.Services.FileIO
{
    [System.Serializable]
    public class SettingsData
    {
        public bool IsMusicOn;
        public bool IsSoundOn;
        public int Framerate;
        public int QualityLevel;
        public string Language;
        public bool HasHaptics;

        public SettingsData(bool isMusicOn, bool isSoundOn, int qualityLevel, int framerate, string language, bool hasHaptics)
        {
            IsMusicOn = isMusicOn;
            IsSoundOn = isSoundOn;
            Framerate = framerate;
            QualityLevel = qualityLevel;
            Language = language;
            HasHaptics = hasHaptics;
        }
    }
}
