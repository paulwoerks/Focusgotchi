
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
        public MonsterData Data => monsterData;
        public RaritySO Rarity => preset.Rarity;
        public string Name => preset.Name;
        public GameObject Prefab => preset.Prefab;
        public string UDID => preset.UDID;
        public bool IsUnlocked => Count > 0;
        public bool CanEvolve => Count > 9;
        [SerializeField] private List<SessionInfo> sessions = new();
        public List<SessionInfo> Sessions => sessions;

        public Monster(MonsterPresetSO preset, int amount = 0)
        {
            this.preset = preset;
            monsterData = new(preset.UDID, amount);
        }
        public void SetCount(int count) => monsterData.SetCount(count);

        public void AddCount(int amount) => monsterData.AddCount(amount);

        public void AddSession(SessionInfo session)
        {
            if (sessions.Contains(session)) return;
            sessions.Add(session);
        }
        public void SetSessions(List<SessionInfo> sessions) => this.sessions = sessions;
    }
}
