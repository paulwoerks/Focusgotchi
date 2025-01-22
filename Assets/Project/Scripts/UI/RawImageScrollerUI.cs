using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Scrolls a Raw Image texture in a certain direction
    /// </summary>
    public class RawImageScrollerUI : MonoBehaviour
    {
        float size;
        [SerializeField] Vector2 scrollDirection;
        RawImage rawImage;
        RectTransform rectTransform;

        void Awake()
        {
            rawImage = GetComponent<RawImage>();
            rectTransform = GetComponent<RectTransform>();
            size = rawImage.uvRect.height;
        }

        void Update()
        {
            Vector2 scrollPosition = new Vector2((rawImage.uvRect.position.x - scrollDirection.x * Time.deltaTime) % 1f, (rawImage.uvRect.position.y - scrollDirection.y * Time.deltaTime) % 1f);
            rawImage.uvRect = new Rect(scrollPosition, new Vector2(size * GetAspectRatio(), size));
        }

        float GetAspectRatio()
        {
            float width = rectTransform.rect.width;
            float height = rectTransform.rect.height;
            return width / height;
        }
    }
}
