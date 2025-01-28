using UnityEngine;

namespace Game.UI
{
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    public class ImageTintController : MonoBehaviour
    {
        [Header("Tint Settings")]
        [SerializeField] private Color tintColor = Color.white; // Default to no tint
        [SerializeField, Range(0f, 1f)] private float tintIntensity = 1f;

        private Material material;

        private void Awake()
        {
            // Get the Image's material
            UnityEngine.UI.Image image = GetComponent<UnityEngine.UI.Image>();

            if (image.material != null)
            {
                // Create an instance of the material so it doesn't affect shared materials
                material = Instantiate(image.material);
                image.material = material;

                // Apply initial values
                ApplyTint();
            }
            else
            {
                Debug.LogWarning("No material found on the Image component.");
            }
        }

#if UNITY_EDITOR
        // Update values when changed in the Inspector (only in Editor)
        private void OnValidate()
        {
            if (material != null)
            {
                ApplyTint();
            }
        }
#endif

        // Apply the tint settings to the material
        private void ApplyTint()
        {
            material.SetColor("_TintColor", tintColor);
            material.SetFloat("_TintIntensity", tintIntensity);
        }

        // Public methods to dynamically update tint settings
        public void SetTintColor(Color newColor)
        {
            tintColor = newColor;
            ApplyTint();
        }

        public void SetTintIntensity(float newIntensity)
        {
            tintIntensity = Mathf.Clamp01(newIntensity);
            ApplyTint();
        }
    }
}
