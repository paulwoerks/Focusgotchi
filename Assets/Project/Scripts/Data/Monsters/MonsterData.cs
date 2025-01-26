using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class MonsterData
    {
        [SerializeField] private string udid;
        [SerializeField] private int count;
        [SerializeField] private List<SessionInfo> sessions = new();

        public string UDID => udid;
        public int Count => count;

        public MonsterData(string udid, int count)
        {
            this.udid = udid;
            this.count = count;
        }
        public void SetSessions(List<SessionInfo> sessions) => this.sessions = sessions;
        public void AddSession(SessionInfo session) => sessions.Add(session);
        public void SetCount(int count) => this.count = count;
        public void AddCount(int count) => this.count += count;
    }
}