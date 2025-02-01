using System.Collections.Generic;
using UnityEngine;
using Game.Management;
using System.Collections;
using Game.Data;
using TMPro;
using Game.Levels.Main;

namespace Game.UI
{
    public class MonsterCardsUI : MonoBehaviour
    {
        [Header("References")]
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

            foreach (MonsterFamilySO family in Singleton.Database.Monsters.Families)
            {
                Monster highestMonster = Singleton.Database.Monsters.GetHighestMonsterUnlocked(family);
                if (highestMonster == null) highestMonster = Singleton.Database.Monsters.GetMonster(family.Monsters[0].Name);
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
                    card = Singleton.Pooler.Spawn(cardPrefab, transform.position, Quaternion.identity, parent);
                    card.GetComponent<IMonsterSettable>().SetMonster(monster);
                }
                else
                {
                    card = Singleton.Pooler.Spawn(cardLockedPrefab, transform.position, Quaternion.identity, parent);
                }

                card.transform.localScale = Vector3.one;
                cards.Add(card);
            }
        }

        void SetMonstersUnlockedText()
        {
            int totalMonsters = Singleton.Database.Monsters.GetAllMonsters().Count;
            int monstersUnlocked = Singleton.Database.Monsters.GetMonstersUnlocked().Count;
            monstersUnlockedText.SetText($"{monstersUnlocked}/{totalMonsters}");
        }

        void DespawnCards()
        {
            Singleton.Pooler.Despawn(cards);
            cards.Clear();
        }
    }
}
