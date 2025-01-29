using UnityEngine;

namespace Game.Levels.Main
{
    public class MonsterColorChanger : MonoBehaviour
    {
        Color originalColor = default;
        Color originalEmissionColor = default;
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        [SerializeField] Renderer targetRenderer;
#pragma warning restore CS0108
        Texture originalTexture = null;

        void OnEnable()
        {
            if (targetRenderer == null)
            {
                gameObject.GetComponentInChildren<Renderer>();
            }
            if (originalColor == default)
            {
                originalColor = targetRenderer.material.GetColor("_BaseColor");
                originalEmissionColor = targetRenderer.material.GetColor("_EmissionColor");
            }
            if (originalTexture == null)
            {
                originalTexture = targetRenderer.material.GetTexture("_EmissionMap");
            }
        }

        void OnDisable()
        {
            SetColor(originalColor);
            SetTexture(originalTexture);
        }

        public void SetColor(Color color)
        {
            targetRenderer.material.SetColor("_BaseColor", color);
            targetRenderer.material.SetColor("_EmissionColor", Color.black);
        }
        public void SetTexture(Texture texture)
        {
            targetRenderer.material.SetTexture("_EmissionMap", texture);
        }
    }
}
