using UnityEngine;
using Game.Management;
using UnityEngine.Events;

namespace Game
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
#if UNITY_EDITOR
        [SerializeField] MonsterSO testMonster;
#endif
        [SerializeField] MonsterDatabaseSO monsterDatabase;
        [SerializeField] FocusSO focusObject;
        [SerializeField] Transform monsterVisualizer;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnMonsterNameSet;
        [SerializeField] StringEventSO OnMonsterDescriptionSet;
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
            MonsterSO monster = monsterDatabase.PickMonster(focusObject.Egg.Rarity);
            if (monster == null)
            {
                Debug.LogWarning($"No monster of {focusObject.Egg.Rarity} found. Picking random");
                monster = monsterDatabase.PickRandom();
            }

            Spawn(monster);

            monsterDatabase.AddMonster(monster);
            if (debug) Debug.Log("Spawn Type: " + monster.Name);
        }

        void Spawn(MonsterSO monster)
        {
            GameObject m = Singleton.Pooler.Spawn(monster.Visual, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            m.GetComponent<Poser>().SetPosing(true);
            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterDescriptionSet?.Invoke(monster.description);
            OnMonsterRaritySet?.Invoke(monster.Rarity.ToString());
        }
    }
}