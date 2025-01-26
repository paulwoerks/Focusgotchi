using UnityEngine;
using Game.Management;
using UnityEngine.Events;

namespace Game.Levels
{
    public class EggSpawner : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Settings")]
        GameObject spawnedPrefab;

        [Header("References")]
        [SerializeField] Transform prefabParent;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnEggRaritySet;

        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent<GameObject> OnPrefabSpawned;

        private void Start()
        {
            SpawnPrefab();
        }

        private void OnEnable()
        {
            OnEggRaritySet.Subscribe(SpawnPrefab, this);
        }

        private void OnDisable()
        {
            OnEggRaritySet.Unsubscribe(SpawnPrefab, this);
        }

        void SpawnPrefab(string _ = default)
        {
            bool isFirstTimeSpawning = spawnedPrefab == null;
            GameObject prefab = Singleton.Database.Session.Egg.Prefab;
            if (prefab == null) return;

            if (!isFirstTimeSpawning) Singleton.Pooler.Despawn(spawnedPrefab);

            spawnedPrefab = Singleton.Pooler.Spawn(prefab, prefabParent.position, transform.rotation, prefabParent);
            if (isFirstTimeSpawning) OnPrefabSpawned.Invoke(spawnedPrefab); // only called the first time, otherwise the color changer will change again when rarity is upgraded.
        }
    }
}
