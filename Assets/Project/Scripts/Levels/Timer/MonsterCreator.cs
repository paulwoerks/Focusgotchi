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
        [SerializeField] MonsterSO testMonster;
#endif
        [SerializeField] FocusSO focusObject;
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
            MonsterSO monster = Singleton.Database.Monsters.GetRandom(focusObject.Egg.RarityPreset);
            if (monster == null)
            {
                Debug.LogWarning($"No monster of {focusObject.Egg.RarityPreset} found. Picking random");
                monster = Singleton.Database.Monsters.GetRandom();
            }

            Spawn(monster);

            monsterCollection.Add(monster);
            if (debug) Debug.Log("Spawn Type: " + monster.Name);
        }

        void Spawn(MonsterSO monster)
        {
            GameObject m = Singleton.Pooler.Spawn(monster.Visual, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            m.GetComponent<Poser>().SetPosing(true);
            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterRaritySet?.Invoke(monster.Rarity.ToString());
        }
    }
}