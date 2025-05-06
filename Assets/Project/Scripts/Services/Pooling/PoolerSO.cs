using UnityEngine;

namespace Game.Services.Pooling
{
    /// <summary>Event with a Poolable object</summary>
    [CreateAssetMenu(fileName = "Pool Channel SO", menuName = "Events/Custom/Pool Channel")]
    public class PoolerSO : ScriptableObject
    {
        Pooler pooler;

        public bool HasPooler => pooler != null;

        ///<summary>Trigger the event</summary>
        public GameObject Spawn(GameObject prefab, Vector3 atPosition, Quaternion rotation, Transform parent = null)
        {
            if (!HasPooler)
            {
                Debug.LogError($"Failed to spawn {prefab.gameObject.name}. No pooler registered.");
                return null;
            }
            return pooler.Spawn(prefab, atPosition, rotation, parent);
        }
        public void Despawn(GameObject instance) => pooler.Despawn(instance);

        public void SetPooler(Pooler pooler) => this.pooler = pooler;
    }
}
