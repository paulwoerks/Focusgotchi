using Game.Data;
using UnityEngine;
using TMPro;
using Game.UI;
using Game.Management;

namespace Game.Levels.Main
{
    public class MonsterDetailUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Camera cam;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI rarityText;
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] MonsterFamilyUI[] familyUI;

        /// <summary>
        /// called from EventListener on Start (OnMonsterUISelected)
        /// </summary>
        /// <param name="udid"></param>
        public void SetUI(string udid)
        {
            Monster monster = Singleton.Database.Monsters.GetMonster(udid);
            MonsterPresetSO info = monster.Info;

            cam.backgroundColor = info.Rarity.Color;
            nameText.SetText(info.Name);
            rarityText.SetText(info.Rarity.Name);
            stageUI.SetStage(info.Stage);

            for (int i = 0; i < 3; i++)
            {
                Monster familyMember = Singleton.Database.Monsters.GetMonster(monster.Info.Family.Monsters[i].Name);
                familyUI[i].SetUI(familyMember);
            }
        }
    }
}
