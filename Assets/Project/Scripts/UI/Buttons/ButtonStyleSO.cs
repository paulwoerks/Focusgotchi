using UnityEngine;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "Default Button", menuName = "UI/Button Style")]
    public class ButtonStyleSO : ScriptableObject
    {
        [SerializeField] Sprite defaultSprite;
        [SerializeField] Sprite inactiveSprite;

        public Sprite Default => defaultSprite;
        public Sprite Inactive => inactiveSprite;
    }
}
