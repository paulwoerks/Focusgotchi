using UnityEngine;
using Game.Management;

namespace Game
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] MonsterDatabaseSO monsterDatabase;
        [SerializeField] FocusSO egg;
        [SerializeField] Transform monsterVisualizer;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnMonsterNameSet;
        [SerializeField] StringEventSO OnMonsterDescriptionSet;
        [SerializeField] StringEventSO OnMonsterRaritySet;
        private void Start()
        {
            Create();
        }

        void Create()
        {
            MonsterInformationSO monsterInfo = monsterDatabase.PickRandom();
            monsterDatabase.AddMonster(monsterInfo.name);

            if (debug) Debug.Log("Spawn Type: " + monsterInfo.ToString());

            GameObject monster = Singleton.Pooler.Spawn(monsterInfo.Prefab, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            monster.GetComponent<MonsterController>().SetMode(MonsterMode.Posing);
            OnMonsterNameSet?.Invoke(monsterInfo.name);
            OnMonsterDescriptionSet?.Invoke(monsterInfo.description);
            OnMonsterRaritySet?.Invoke(monsterInfo.rarity.ToString());
        }
    }
}