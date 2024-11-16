using UnityEngine;
using Game.Management;

namespace Game
{
    public class EggVisualizer : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] bool setOnAwake;

        [Header("References")]
        [SerializeField] EggSO egg;
        [SerializeField] GameObject fallbackVisual;
        [SerializeField] Transform animator;
        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnEggTypeSet;

        GameObject visual;

        private void Awake()
        {
            if (setOnAwake) SetVisual();
        }

        private void OnEnable()
        {
            OnEggTypeSet.Subscribe(SetVisual, this);
        }

        private void OnDisable()
        {
            OnEggTypeSet.Unsubscribe(SetVisual, this);
        }

        void SetVisual(string _ = default)
        {
            DespawnVisual();

            GameObject prefab = egg.Type.visual != null ? egg.Type.visual : fallbackVisual;

            visual = Singleton.Pooler.Spawn(prefab, animator.position, transform.rotation, animator);
        }

        void DespawnVisual()
        {
            if (visual != null) Singleton.Pooler.Despawn(visual);
        }
    }
}
