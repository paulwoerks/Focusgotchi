using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterFamilyUI : MonoBehaviour
    {
        [SerializeField] Image icon;
        [SerializeField] TextMeshProUGUI count;
        [SerializeField] GameObject lockedIcon;
        [SerializeField] Image frame;
        [SerializeField] Sprite[] frames;
        [SerializeField] Color[] colors;
        [SerializeField] Image[] stars;
        public void SetUI(Monster monster)
        {
            icon.sprite = monster.Info.Icon;
            count.gameObject.SetActive(monster.IsUnlocked);
            lockedIcon.SetActive(!monster.IsUnlocked);

            int variant = monster.IsUnlocked ? 0 : 1;
            frame.sprite = frames[variant];

            //frame.color = colors[variant];
            foreach (Image star in stars)
            {
                star.color = colors[variant];
            }
            icon.color = colors[variant];

            if (monster.IsUnlocked) count.SetText($"{monster.Count}/10");
        }
    }
}
