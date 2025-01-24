using UnityEngine;
using Game.Management;
using Game.Data;
using UnityEngine.Events;

namespace Game.Levels
{
    public class EggPrefabHandler : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Settings")]
        GameObject eggVisual;

        [Header("References")]
        [SerializeField] EggSO egg;
        [SerializeField] Transform animator;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnEggRaritySet;

        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent<GameObject> OnVisualSet;

        private void Awake()
        {
            SetVisual();
        }

        private void OnEnable()
        {
            OnEggRaritySet.Subscribe(SetVisual, this);
        }

        private void OnDisable()
        {
            OnEggRaritySet.Unsubscribe(SetVisual, this);
        }

        void SetVisual(string _ = default)
        {
            DespawnVisual();

            GameObject prefab = egg.EggType.Visual;

            eggVisual = Singleton.Pooler.Spawn(prefab, animator.position, transform.rotation, animator);
            OnVisualSet.Invoke(eggVisual);
        }

        void DespawnVisual()
        {
            if (eggVisual != null) Singleton.Pooler.Despawn(eggVisual);
        }
    }
}
