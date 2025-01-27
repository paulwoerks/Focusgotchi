using System;
using UnityEngine;

namespace Game.Data
{
    [Serializable]
    public class SessionData
    {
        [SerializeField] string sessionName;
        [SerializeField] int duration;
        [SerializeField] string timestamp;
        [SerializeField] string udid;
        [SerializeField] int count;

        public string Name => sessionName;
        public int Duration => duration;
        public string Timestamp => timestamp;
        public string UDID => udid;
        public int Count => count;

        public SessionData(string name, int minutes, string timeStamp, string udid, int count)
        {
            this.sessionName = name;
            this.duration = minutes;
            this.timestamp = timeStamp;
            this.udid = udid;
            this.count = count;
        }
    }
}
