using System;
using UnityEngine;

namespace Game.Data
{
    [Serializable]
    public class SessionInfo
    {
        [SerializeField] string sessionName;
        [SerializeField] int duration;
        [SerializeField] string timestamp;
        [SerializeField] string udid;

        public string Name => sessionName;
        public int Duration => duration;
        public string Timestamp => timestamp;
        public string UDID => udid;

        public SessionInfo(string name, int minutes, string timeStamp, string udid)
        {
            this.sessionName = name;
            this.duration = minutes;
            this.timestamp = timeStamp;
            this.udid = udid;
        }

        public void SetName(string name) => this.sessionName = name;
        public void SetDuration(int duration) => this.duration = duration;
        public void SetTimeStamp() => this.timestamp = DateTime.Now.ToString();
        public void SetUDID(string udid) => this.udid = udid;
    }
}
