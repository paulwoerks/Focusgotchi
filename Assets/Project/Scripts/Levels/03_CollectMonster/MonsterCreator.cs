using UnityEngine;
using Game.Management;
using Game.Data;
using UnityEngine.Events;

namespace Game.Levels.CollectMonster
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
#if UNITY_EDITOR
        [SerializeField] MonsterPresetSO testMonster;
#endif
        [SerializeField] EggSO egg;
        [SerializeField] MonsterCollectionSO monsterCollection;
        [SerializeField] Transform monsterVisualizer;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnMonsterNameSet;
        [SerializeField] StringEventSO OnMonsterRaritySet;

        [SerializeField] UnityEvent OnCreate;
        private void Start()
        {
#if UNITY_EDITOR
            if (testMonster != null)
            {
                Debug.LogWarning("Spawning Test Monster " + testMonster.Name);
                Spawn(testMonster);
                return;
            }
#endif
            ChooseMonster();
            OnCreate.Invoke();
        }

        void ChooseMonster()
        {
            RarityPresetSO rarity = egg.EggType.Rarity;
            MonsterPresetSO monster = Singleton.PresetsDB.Monsters.GetMonsterWithRarity(rarity);

            if (monster == null)
            {
                Debug.LogWarning($"No monster of {egg.EggType.Rarity} found. Picking random");
                monster = Singleton.PresetsDB.Monsters.GetRandom();
            }

            Spawn(monster);

            monsterCollection.AddMonster(monster, egg.MonsterCount);
            if (debug) Debug.Log("Spawn Type: " + monster.Name);
        }

        void Spawn(MonsterPresetSO monster)
        {
            GameObject m = Singleton.Pooler.Spawn(monster.Visual, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            m.GetComponent<Poser>().SetPosing(true);
            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterRaritySet?.Invoke(monster.Rarity.Name);
        }
    }
}