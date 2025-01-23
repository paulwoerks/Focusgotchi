using System.Collections.Generic;
using UnityEngine;
using Game.Management;
using System.Collections;
using Game.Data;

namespace Game
{
    public class MonsterListUI : MonoBehaviour
    {
        [SerializeField] int itemsInRow = 2;
        [SerializeField] MonsterCollectionSO monsterCollection;
        [SerializeField] GameObject preview;

        List<GameObject> previews = new();

        Coroutine spawnRoutine;

        void OnEnable()
        {
            ClearPreviews();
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

        IEnumerator PoolPreviews()
        {
            int i = 0;
            foreach (MonsterCollectionSO.Monster monster in monsterCollection.GetAll())
            {
                GameObject _preview = Singleton.Pooler.Spawn(preview, transform.position, Quaternion.identity, transform);
                MonsterPresetSO type = monster.Type;
                _preview.GetComponent<MonsterPreviewUI>().SetPreview(type);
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
