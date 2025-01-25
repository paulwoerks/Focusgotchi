using Game.Data;
using UnityEngine;
using TMPro;
using Game.UI;

namespace Game.Levels.Main
{
    public class MonsterDetailUI : MonoBehaviour
    {
        [Header("Data Sources")]
        [SerializeField] MonsterCollectionSO monsters;

        [Header("References")]
        [SerializeField] Camera cam;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI rarityText;
        [SerializeField] MonsterStageUI stageUI;

        /// <summary>
        /// called from EventListener on Start (OnMonsterUISelected)
        /// </summary>
        /// <param name="udid"></param>
        public void SetUI(string udid)
        {
            Monster monster = monsters.GetMonster(udid);
            MonsterPresetSO info = monster.Info;

            cam.backgroundColor = info.Rarity.Color;
            nameText.SetText(info.Name);
            rarityText.SetText(info.Rarity.Name);
            stageUI.SetStage(info.Stage);
        }
    }
}
