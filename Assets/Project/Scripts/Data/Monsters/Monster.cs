
using UnityEngine;
using System.Collections.Generic;

namespace Game.Data
{
    [System.Serializable]
    public class Monster
    {
        [Header("Stats")]
        [SerializeField] private int count;
        [SerializeField] private bool isUnlocked;
        public bool IsUnlocked => isUnlocked;
        public int Count => count;
        public bool CanEvolve => Count >= 9;
        [Header("Info")]
        [SerializeField] private MonsterPresetSO preset;
        public string Name => preset.Name;
        public MonsterFamilySO Family => preset.Family;
        public int Stage => preset.Stage;
        public RaritySO Rarity => preset.Rarity;
        public Sprite Icon => preset.Icon;
        public GameObject Prefab => preset.Prefab;
        [SerializeField] private List<SessionData> sessionHistory = new();
        public List<SessionData> SessionHistory => sessionHistory;

        public Monster(MonsterPresetSO preset, int amount, bool isUnlocked)
        {
            this.preset = preset;
        }
        public void SetUnlocked(bool isUnlocked) => this.isUnlocked = isUnlocked;
        public void SetCount(int count)
        {
            this.count = count;
            if (count > 0)
            {
                isUnlocked = true;
            }
        }
        public void AddCount(int amount) => count += amount;
        public void ReduceCount(int amount) => count -= amount;
        public void AddSession(SessionData session)
        {
            if (sessionHistory.Contains(session)) return;
            sessionHistory.Add(session);
        }
        public void SetSessions(List<SessionData> sessions) => sessionHistory = sessions;
    }
}
