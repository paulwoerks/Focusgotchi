using System.Collections.Generic;
using System.Linq;
using Game.Events;
using UnityEngine;

namespace Game.Services.Pooling
{
    ///<summary>
    ///Pools Objects dynamically
    ///</summary>
    public class Pooler : MonoBehaviour
    {
        [Tooltip("Pools that preload on Awake.")]
        [SerializeField] Pool[] preloadedPools = new Pool[] { };

        Dictionary<string, Pool> pools = new();
        List<GameObject> activeInstances = new();

        [SerializeField] Transform activeHolder, inactiveHolder;
        [SerializeField] PoolerSO poolChannel;
        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnUnloadScene;

        void Awake()
        {
            poolChannel.SetPooler(this);
            PreloadPoolObjects();
        }

        void OnEnable()
        {
            OnUnloadScene.Subscribe(DespawnAll, this);
        }

        void OnDisable()
        {
            OnUnloadScene.Unsubscribe(DespawnAll, this);
        }

        #region Public
        ///<summary>
        ///Spawn Instance of a Prefab. (Optional) Set the parent.
        ///</summary>
        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            Transform pooledObject = GetPool(prefab).GetFromPool().transform;

            parent ??= activeHolder;

            pooledObject.SetPositionAndRotation(position, rotation);
            pooledObject.SetParent(parent, true);

            if (pooledObject.TryGetComponent<ISpawnable>(out ISpawnable ISpawn))
            {
                ISpawn.OnSpawn();
            }
            GameObject instance = pooledObject.gameObject;
            activeInstances.Add(instance);
            return instance;
        }

        ///<summary>
        ///Despawn existing Instance of Prefab.
        ///</summary>
        public void Despawn(GameObject instance)
        {
            if (pools.TryGetValue(instance?.name, out Pool pool))
            {
                if (instance.TryGetComponent<IDespawnable>(out IDespawnable IDespawn))
                    IDespawn.OnDespawn();
                pool.AddToPool(instance);
                activeInstances.Remove(instance);
                instance.transform.SetParent(inactiveHolder);
            }
        }
        #endregion

        #region Private
        void DespawnAll()
        {
            foreach (GameObject instance in activeInstances.ToList())
            {
                Despawn(instance);
            }
        }
        void PreloadPoolObjects()
        {
            if (preloadedPools.Length == 0) return;

            foreach (Pool pool in preloadedPools)
            {
                pool.Preload();
                pools.Add($"{pool.Prefab.name}(Clone)", pool);
            }
        }

        Pool GetPool(GameObject prefabOfPool)
        {
            string key = $"{prefabOfPool.name}(Clone)";
            return pools.TryGetValue($"{prefabOfPool.name}(Clone)", out Pool existingPool) ? existingPool : pools[key] = new Pool(prefabOfPool);
        }
        #endregion
    }
}