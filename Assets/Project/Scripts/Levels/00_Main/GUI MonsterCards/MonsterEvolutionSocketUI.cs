using Game.Data;
using Game.UI;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterEvolutionSocketUI : MonoBehaviour, IMonsterSettable, ISelectable
    {
        [SerializeField] SelectionState state;
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] Image monsterIcon;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] GameObject selected;
        string monsterName;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnSetMonsterSelected;

        public void SetMonsterActive()
        {
            OnSetMonsterSelected?.Invoke(monsterName);
        }
        public void SetMonster(Monster monster)
        {
            monsterName = monster.Name;
            stageUI.SetStage(monster.Info.Stage);
            countText.SetText($"{monster.Count}/9");
            monsterIcon.sprite = monster.Info.Icon;
        }

        public void SetState(SelectionState state)
        {
            this.state = state;
            switch (state)
            {
                case SelectionState.Unselected:
                    selected?.SetActive(false);
                    break;
                case SelectionState.Selected:
                    selected?.SetActive(true);
                    break;
                default:
                    selected?.SetActive(false);
                    break;
            }
        }
    }
}
