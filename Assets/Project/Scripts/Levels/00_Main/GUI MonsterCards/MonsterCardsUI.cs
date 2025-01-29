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
        [Header("Settings")]
        [SerializeField] bool unlockedMonstersOnly;
        [SerializeField] int itemsInRow = 3;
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
            SetMonstersUnlockedText();
            spawnRoutine = StartCoroutine(SpawnCards());
        }

        void OnDisable()
        {
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
        }

        void SetMonstersUnlockedText()
        {
            int totalMonsters = Singleton.Database.Monsters.GetAllMonsters().Count;
            int monstersUnlocked = Singleton.Database.Monsters.GetMonstersUnlocked().Count;
            monstersUnlockedText.SetText($"{monstersUnlocked}/{totalMonsters}");
        }

        IEnumerator SpawnCards()
        {
            int i = 0;
            foreach (Monster monster in Singleton.Database.Monsters.GetAllMonsters())
            {
                if (unlockedMonstersOnly && !monster.IsUnlocked) continue;
                SpawnCard(monster);
                if (i % itemsInRow == 1) yield return new WaitForSecondsRealtime(0.05f);
                i++;
            }
            spawnRoutine = null;
        }

        void SpawnCard(Monster monster)
        {
            GameObject card = null;
            if (monster.IsUnlocked)
            {
                card = Singleton.Pooler.Spawn(cardPrefab, transform.position, Quaternion.identity, parent);
            }
            else
            {
                card = Singleton.Pooler.Spawn(cardLockedPrefab, transform.position, Quaternion.identity, parent);
            }
            card.GetComponent<IMonsterSettable>().SetMonster(monster);

            if (card.TryGetComponent(out ISelectable selectable))
            {
                selectable.SetState(SelectionState.None);
            }
            card.transform.localScale = Vector3.one;
            cards.Add(card);
        }

        void DespawnCards()
        {
            Singleton.Pooler.Despawn(cards);
            cards.Clear();
        }
    }
}
