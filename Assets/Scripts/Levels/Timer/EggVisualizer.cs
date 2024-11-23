using UnityEngine;
using Game.Management;
using DG.Tweening;

namespace Game
{
    public class EggVisualizer : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] bool setOnAwake;
        [SerializeField] bool setBreedColor;
        [SerializeField] Color breedMaterialColor;
        Color originalColor;

        [Header("References")]
        [SerializeField] FocusSO focusObject;
        [SerializeField] GameObject fallbackVisual;
        [SerializeField] Transform animator;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnEggRaritySet;

        GameObject visual;
        new Renderer renderer;

        private void Awake()
        {
            if (setOnAwake) SetVisual();
        }

        private void OnEnable()
        {
            OnEggRaritySet.Subscribe(SetVisual, this);
        }

        private void OnDisable()
        {
            OnEggRaritySet.Unsubscribe(SetVisual, this);
        }

        void Start()
        {
            if (setBreedColor)
            {
                originalColor = renderer.material.GetColor("_BaseColor");
                renderer.material.SetColor("_BaseColor", breedMaterialColor);
            }
        }

        void SetVisual(string _ = default)
        {
            DespawnVisual();

            GameObject prefab = focusObject.Egg.visual != null ? focusObject.Egg.visual : fallbackVisual;

            visual = Singleton.Pooler.Spawn(prefab, animator.position, transform.rotation, animator);
            renderer = visual.GetComponent<MaterialBlinker>().renderer;
        }

        public void ResetEggColor()
        {
            renderer.material.DOColor(originalColor, 1.5f);
        }

        void DespawnVisual()
        {
            if (visual != null) Singleton.Pooler.Despawn(visual);
        }
    }
}
