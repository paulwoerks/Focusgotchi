using UnityEngine;
using UnityEngine.Events;

namespace Game.Management.Pooling
{
    public class SpawnEventHandler : MonoBehaviour, ISpawnable, IDespawnable
    {
        [SerializeField] bool debug;
        [SerializeField] UnityEvent OnSpawnEvent;
        [SerializeField] UnityEvent OnDespawnEvent;

        public void OnSpawn()
        {
            if (debug) Debug.Log("OnSpawn " + gameObject.name);
            OnDespawnEvent?.Invoke();
        }

        public void OnDespawn()
        {
            if (debug) Debug.Log("OnDespawn " + gameObject.name);
            OnDespawnEvent?.Invoke();
        }
    }
}
