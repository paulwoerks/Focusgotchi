using System.Collections.Generic;
using UnityEngine;
using Game.Services;
using Game.Data;
using TMPro;
using Game.Levels.Main;

namespace Game.UI
{
    public class MonsterCardsUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] TextMeshProUGUI monstersUnlockedText;
        [SerializeField] GameObject cardPrefab;
        [SerializeField] GameObject cardLockedPrefab;
        List<GameObject> cards = new();
        [SerializeField] Transform parent;
        Coroutine spawnRoutine;

        void OnEnable()
        {
            DespawnCards();
            SpawnMonstersCards(GetMonstersToSpawn());
            SetMonstersUnlockedText();
        }

        void OnDisable()
        {
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
        }

        List<Monster> GetMonstersToSpawn()
        {
            List<Monster> monstersToSpawn = new();

            foreach (MonsterFamilySO family in presetsDB.Monsters.Families)
            {
                Monster highestMonster = presetsDB.Monsters.GetHighestMonsterUnlocked(family);
                if (highestMonster == null) highestMonster = presetsDB.Monsters.GetMonster(family.Monsters[0].Name);
                monstersToSpawn.Add(highestMonster);
            }

            return monstersToSpawn;
        }

        void SpawnMonstersCards(List<Monster> monstersToSpawn)
        {
            foreach (Monster monster in monstersToSpawn)
            {
                GameObject card = null;
                if (monster.IsUnlocked)
                {
                    card = ServiceRegistry.Pooler.Spawn(cardPrefab, transform.position, Quaternion.identity, parent);
                    card.GetComponent<IMonsterSettable>().SetMonster(monster);
                }
                else
                {
                    card = ServiceRegistry.Pooler.Spawn(cardLockedPrefab, transform.position, Quaternion.identity, parent);
                }

                card.transform.localScale = Vector3.one;
                cards.Add(card);
            }
        }

        void SetMonstersUnlockedText()
        {
            int totalMonsters = presetsDB.Monsters.GetAllMonsters().Count;
            int monstersUnlocked = presetsDB.Monsters.GetMonstersUnlocked().Count;
            monstersUnlockedText.SetText($"{monstersUnlocked}/{totalMonsters}");
        }

        void DespawnCards()
        {
            ServiceRegistry.Pooler.Despawn(cards);
            cards.Clear();
        }
    }
}
