using TMPro;
using UnityEngine;
using Game.Data;
using System;

namespace Game.Levels.Main
{
    public class SessionUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI timestampText;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI durationText;
        public void SetUI(SessionData info)
        {
            SetTimestamp(info.Timestamp);
            string sessionName = info.Name == "" ? "Session" : info.Name;
            nameText.SetText($"{sessionName}");
            durationText.SetText($"{info.Duration} Min.");
        }

        void SetTimestamp(string timestamp)
        {
            //string date = $"{timestamp.Day}.{timestamp.Month}.{timestamp.Year}";
            //string time = $"{timestamp.Hour}:{timestamp.Minute}";
            //timestampText.SetText($"{date} {time}");
            timestampText.SetText(timestamp);
        }
    }
}
