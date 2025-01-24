using UnityEngine;
using DG.Tweening;

namespace Game
{
    public class MaterialColorChanger : MonoBehaviour
    {
        [SerializeField] Color color;
        Color defaultColor;
        new Renderer renderer;

        void Start()
        {
            OnSetColor();
        }

        public void SetRenderer(GameObject gameObject)
        {
            renderer = gameObject.GetComponent<MaterialBlinker>().Renderer;
        }

        public void OnSetColor()
        {
            defaultColor = renderer.material.GetColor("_BaseColor");
            renderer.material.SetColor("_BaseColor", color);
        }

        public void ResetColor()
        {
            renderer.material.DOColor(defaultColor, 1.5f);
        }
    }
}
