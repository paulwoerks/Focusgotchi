using System;
using UnityEngine;

namespace Game.Data
{
    [Serializable]
    public class SessionInfo
    {
        [SerializeField] string sessionName;
        [SerializeField] int duration;
        [SerializeField] DateTime timeStamp;

        public string Name => sessionName;
        public int Duration => duration;
        public DateTime TimeStamp => timeStamp;

        public SessionInfo() { }

        public SessionInfo(string name, int minutes, DateTime timeStamp)
        {
            this.sessionName = name;
            this.duration = minutes;
            this.timeStamp = timeStamp;
        }

        public void SetName(string name) => this.sessionName = name;
        public void SetDuration(int duration) => this.duration = duration;
        public void SetTimeStamp() => this.timeStamp = DateTime.Now;
    }
}
