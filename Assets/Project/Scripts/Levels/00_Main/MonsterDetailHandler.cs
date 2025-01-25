using Game.Data;
using Game.Management;
using UnityEngine;

namespace Game.Levels.Main
{
    public class MonsterDetailHandler : MonoBehaviour
    {
        private GameObject activeMonster;
        [SerializeField] Transform monsterVisualizer;

        public void CreateMonster(string UDID)
        {
            if (activeMonster != null)
            {
                Singleton.Pooler.Despawn(activeMonster);
            }
            Monster monster = Singleton.PresetsDB.Monsters.GetMonsterByUDID(UDID);
            activeMonster = Singleton.Pooler.Spawn(monster.Prefab, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
        }
    }
}
