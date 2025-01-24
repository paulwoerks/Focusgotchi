using Game.Data;
using Game.Management;
using UnityEngine;

namespace Game.Levels.Main
{
    public class MonsterDetailHandler : MonoBehaviour
    {
        private GameObject activeMonster;
        [SerializeField] Transform monsterVisualizer;

        [SerializeField] StringEventSO OnMonsterNameSet;

        public void CreateMonster(string UDID)
        {
            if (activeMonster != null)
            {
                Singleton.Pooler.Despawn(activeMonster);
            }
            MonsterPresetSO monster = Singleton.PresetsDB.Monsters.GetByUDID(UDID);
            activeMonster = Singleton.Pooler.Spawn(monster.Visual, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);

            OnMonsterNameSet?.Invoke(monster.Name);
        }
    }
}
