using System.Collections.Generic;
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

        Transform activeHolder, inactiveHolder;

        #region LifeCycle
        void Awake()
        {
            ServiceLocator.Instance.Register(this);
            Initiate();
        }

        void OnDestroy()
        {
            ServiceLocator.Instance.Unregister<Pooler>();
        }
        #endregion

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
            return pooledObject.gameObject;
        }

        ///<summary>
        ///Despawn existing List of Instance of Prefab.
        ///</summary>
        public void Despawn(List<GameObject> instances, bool destroy = true)
        {
            foreach (GameObject instance in instances)
            {
                Despawn(instance, destroy);
            }
        }

        ///<summary>
        ///Despawn existing Instance of Prefab.
        ///</summary>
        public void Despawn(GameObject instance, bool destroy = true)
        {
            if (pools.TryGetValue(instance?.name, out Pool pool))
            {
                if (instance.TryGetComponent<IDespawnable>(out IDespawnable IDespawn))
                    IDespawn.OnDespawn();

                pool.AddToPool(instance);
                instance.transform.SetParent(inactiveHolder);
                return;
            }
            else if (destroy)
            {
                Destroy(instance);
            }
        }
        #endregion

        #region Private
        void Initiate()
        {
            CreateHierarchyStructure();
            PreloadPoolObjects();
        }
        void CreateHierarchyStructure()
        {
            if (inactiveHolder == null)
            {
                inactiveHolder = new GameObject("[-]Cache").transform;
                inactiveHolder.SetParent(transform);
            }
            inactiveHolder.gameObject.SetActive(false);

            if (activeHolder == null)
            {
                activeHolder = new GameObject("[+]Active").transform;
                activeHolder.SetParent(transform);
            }
            activeHolder.gameObject.SetActive(true);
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

            return pools.TryGetValue(key, out Pool existingPool) ? existingPool : pools[key] = new Pool(prefabOfPool);
        }
        #endregion
    }
}