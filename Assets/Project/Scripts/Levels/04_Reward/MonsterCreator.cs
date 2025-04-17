using UnityEngine;
using Game.Services;
using Game.Data;
using Game.Characters;
using Game.Events;
using UnityEngine.Events;
using System.Collections.Generic;
using Game.Services.FileIO;

namespace Game.Levels.CollectMonster
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] SessionSO session;
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] Transform monsterParent;

        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent OnMonsterCreated;
        [SerializeField] StringEventSO OnMonsterNameSet;
        [SerializeField] StringEventSO OnMonsterRaritySet;
        [SerializeField] UnityEvent OnMonsterHasSpawned;
        [SerializeField] VoidEventSO OnMonsterUnlocked;
        private void Start()
        {
            CreateMonster();
        }

        void CreateMonster()
        {
            Egg egg = session.Egg;
            Monster monster = PickMonster(egg.Rarity, egg.Size);
            GameObject spawnedPrefab = ServiceRegistry.Pooler.Spawn(monster.Prefab, monsterParent.position, monsterParent.rotation, monsterParent);
            spawnedPrefab.GetComponent<Poser>().SetPosing(true);

            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterRaritySet?.Invoke(monster.Rarity.Name);
            OnMonsterHasSpawned.Invoke();

            if (!monster.IsUnlocked)
            {
                OnMonsterUnlocked?.Invoke();
                egg.SetMonsterAmount(1);
                if (debug) Debug.Log("New Monster unlocked!");
            }

            Camera.main.backgroundColor = monster.Rarity.Color;
            presetsDB.Monsters.AddMonsterCount(monster.Name, egg.MonsterAmount);
            session.AddSessionToHistory(monster.Name);
            OnMonsterCreated.Invoke(); // Save Session & Monsters
            if (debug) Debug.Log($"{monster.Name} spawned x{monster.Count}");
        }

        public Monster PickMonster(RaritySO rarity, int stage)
        {
            while (stage >= 0)
            {
                // Check whether to include locked monsters (only at stage 0)
                bool unlockedMonstersOnly = stage > 0;

                // Fetch monsters matching the current criteria
                List<Monster> monstersMatchingCriterias = presetsDB.Monsters.GetMonstersOfType(rarity, stage, unlockedMonstersOnly);

                // If we found monsters, pick one and return it
                if (monstersMatchingCriterias.Count > 0)
                {
                    if (debug) Debug.Log($"{monstersMatchingCriterias.Count} monsters found for {rarity} at stage {stage}.");
                    return monstersMatchingCriterias[Random.Range(0, monstersMatchingCriterias.Count)];
                }

                // If no monsters are found, reduce the stage
                Debug.LogWarning($"No unlocked monsters found in stage {stage}. Reducing stage to {stage - 1}.");
                stage--;
            }

            // If no monsters are found after looping through all stages, return null
            Debug.LogError($"No monsters found for {rarity} in any stage.");
            return null;
        }
    }
}