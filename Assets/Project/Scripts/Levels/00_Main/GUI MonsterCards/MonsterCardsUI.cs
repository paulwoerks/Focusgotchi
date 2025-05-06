using System.Collections.Generic;
using UnityEngine;
using Game.Services;
using Game.Data;
using TMPro;
using Game.Levels.Main;
using Game.Events;
using Game.Services.Pooling;

namespace Game.UI
{
    public class MonsterCardsUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] PoolerSO pooler;
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] TextMeshProUGUI monstersUnlockedText;
        [SerializeField] GameObject cardPrefab;
        List<GameObject> cards = new();
        [SerializeField] Transform parent;
        Coroutine spawnRoutine;

        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnMonstersUpdated;


        void OnEnable()
        {
            UpdateUI();
            OnMonstersUpdated.Subscribe(UpdateUI, this);
        }

        void OnDisable()
        {
            OnMonstersUpdated.Unsubscribe(UpdateUI, this);
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
        }

        void UpdateUI()
        {
            DespawnCards();
            SpawnMonstersCards(GetMonstersToSpawn());
            SetMonstersUnlockedText();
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
                card = pooler.Spawn(cardPrefab, transform.position, Quaternion.identity, parent);
                card.GetComponent<IMonsterSettable>().SetMonster(monster);
                card.GetComponent<MonsterCardUI>().SetUnlocked(monster.IsUnlocked);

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
            foreach (GameObject card in cards)
            {
                pooler.Despawn(card);
            }
            cards.Clear();
        }
    }
}
