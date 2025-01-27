using System.Collections.Generic;
using UnityEngine;
using Game.Management;
using System.Collections;
using Game.Data;
using TMPro;

namespace Game.UI
{
    public class MonsterListUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI monstersUnlockedText;
        [SerializeField] int itemsInRow = 3;
        [SerializeField] GameObject preview;

        List<GameObject> previews = new();
        [SerializeField] Transform parent;

        Coroutine spawnRoutine;

        void OnEnable()
        {
            ClearPreviews();
            SetMonstersUnlockedText();
            spawnRoutine = StartCoroutine(PoolPreviews());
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

        IEnumerator PoolPreviews()
        {
            int i = 0;
            foreach (Monster monster in Singleton.Database.Monsters.GetAllHighestFamilyMembersUnlocked())
            {
                GameObject _preview = Singleton.Pooler.Spawn(preview, transform.position, Quaternion.identity, parent);
                _preview.GetComponent<MonsterPreviewUI>().SetPreview(monster);
                _preview.transform.localScale = Vector3.one;
                previews.Add(_preview);
                if (i % itemsInRow == 1) yield return new WaitForSecondsRealtime(0.05f);
                i++;
            }
            spawnRoutine = null;
        }

        void ClearPreviews()
        {
            if (previews.Count == 0) return;
            foreach (GameObject preview in previews)
            {
                Singleton.Pooler.Despawn(preview);
            }
            previews.Clear();
        }
    }
}
