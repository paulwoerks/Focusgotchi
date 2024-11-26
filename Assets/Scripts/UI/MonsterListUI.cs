using System.Collections.Generic;
using UnityEngine;
using Game.Management;

namespace Game
{
    public class MonsterListUI : MonoBehaviour
    {
        [SerializeField] MonsterDatabaseSO database;
        [SerializeField] GameObject preview;

        List<GameObject> previews = new();

        void OnEnable()
        {
            ClearPreviews();
            PoolPreviews();
        }

        void PoolPreviews()
        {
            foreach (MonsterGroup group in database.Collection)
            {
                GameObject _preview = Singleton.Pooler.Spawn(preview, transform.position, Quaternion.identity, transform);
                MonsterSO monster = database.GetMonster(group.Name);
                _preview.GetComponent<MonsterPreviewUI>().SetPreview(monster);
                _preview.transform.localScale = Vector3.one;
                previews.Add(_preview);
            }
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
