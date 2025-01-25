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
        public void SetUI(Monster monster)
        {
            icon.sprite = monster.Info.Icon;
            count.SetText($"{monster.Count}/10");
        }
    }
}
