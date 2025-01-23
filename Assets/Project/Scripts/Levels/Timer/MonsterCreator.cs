using UnityEngine;
using Game.Management;
using Game.Data;
using UnityEngine.Events;

namespace Game
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
#if UNITY_EDITOR
        [SerializeField] MonsterPresetSO testMonster;
#endif
        [SerializeField] EggSO focusObject;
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
            CreateRandom();
            OnCreate.Invoke();
        }

        void CreateRandom()
        {
            MonsterPresetSO monster = Singleton.PresetsDB.Monsters.GetRandom(focusObject.EggType.RarityPreset);
            if (monster == null)
            {
                Debug.LogWarning($"No monster of {focusObject.EggType.RarityPreset} found. Picking random");
                monster = Singleton.PresetsDB.Monsters.GetRandom();
            }

            Spawn(monster);

            monsterCollection.Add(monster);
            if (debug) Debug.Log("Spawn Type: " + monster.Name);
        }

        void Spawn(MonsterPresetSO monster)
        {
            GameObject m = Singleton.Pooler.Spawn(monster.Visual, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            m.GetComponent<Poser>().SetPosing(true);
            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterRaritySet?.Invoke(monster.Rarity.ToString());
        }
    }
}