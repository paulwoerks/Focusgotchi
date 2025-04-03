using UnityEngine;
using Game.Services.Pooling;
using UnityEngine.Events;
using Game.Data;
using Game.Services;

namespace Game.Levels
{
    public class EggSpawner : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Settings")]
        GameObject spawnedPrefab;

        [Header("References")]
        [SerializeField] SessionSO session;
        [SerializeField] Transform prefabParent;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnEggRaritySet;

        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent<GameObject> OnPrefabSpawned;

        private void OnEnable()
        {
            OnEggRaritySet.Subscribe(SpawnPrefab, this);
        }

        private void OnDisable()
        {
            OnEggRaritySet.Unsubscribe(SpawnPrefab, this);
        }

        private void Start()
        {
            SpawnPrefab();
        }

        void SpawnPrefab(string _ = default)
        {
            GameObject oldPrefab = spawnedPrefab;
            GameObject newPrefab = session.Egg.Prefab;
            if (newPrefab == null) return;
            spawnedPrefab = ServiceRegistry.Pooler.Spawn(newPrefab, prefabParent.position, transform.rotation, prefabParent);

            if (oldPrefab == null)
                OnPrefabSpawned.Invoke(spawnedPrefab);
            else
                ServiceRegistry.Pooler.Despawn(oldPrefab);
        }
    }
}
