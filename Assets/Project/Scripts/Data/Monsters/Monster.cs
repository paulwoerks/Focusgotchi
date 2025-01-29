
using UnityEngine;
using System.Collections.Generic;

namespace Game.Data
{
    [System.Serializable]
    public class Monster
    {
        [SerializeField] private MonsterPresetSO preset;
        [SerializeField] private MonsterData monsterData;
        public MonsterPresetSO Info => preset;
        public int Count => monsterData.Count;
        public RaritySO Rarity => preset.Rarity;
        public string Name => preset.Name;
        public GameObject Prefab => preset.Prefab;
        public bool IsUnlocked => monsterData.IsUnlocked;
        public bool CanEvolve => Count > 9;
        [SerializeField] private List<SessionData> sessionHistory = new();
        public List<SessionData> SessionHistory => sessionHistory;

        public Monster(MonsterPresetSO preset, int amount = 0)
        {
            this.preset = preset;
            monsterData = new(preset.Name, amount);
        }
        public void SetUnlocked(bool isUnlocked) => monsterData.SetUnlocked(isUnlocked);
        public void SetCount(int count) => monsterData.SetCount(count);

        public void AddCount(int amount) => monsterData.AddCount(amount);

        public void ReduceCount(int amount) => monsterData.RemoveCount(amount);

        public void AddSession(SessionData session)
        {
            if (sessionHistory.Contains(session)) return;
            sessionHistory.Add(session);
        }
        public void SetSessions(List<SessionData> sessions) => this.sessionHistory = sessions;
    }
}
