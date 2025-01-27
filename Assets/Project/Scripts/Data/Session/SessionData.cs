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
        [SerializeField] string monsterName;
        [SerializeField] int count;

        public string Name => sessionName;
        public int Duration => duration;
        public string Timestamp => timestamp;
        public string MonsterName => monsterName;
        public int Count => count;

        public SessionData(string name, int minutes, string timeStamp, string monsterName, int count)
        {
            this.sessionName = name;
            this.duration = minutes;
            this.timestamp = timeStamp;
            this.monsterName = monsterName;
            this.count = count;
        }
    }
}
