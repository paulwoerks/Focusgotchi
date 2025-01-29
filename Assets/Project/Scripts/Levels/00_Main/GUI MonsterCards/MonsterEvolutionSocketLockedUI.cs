using Game.Data;
using Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterEvolutionSocketLockedUI : MonoBehaviour, IMonsterSettable
    {
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] Image monsterIcon;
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
            monsterIcon.sprite = monster.Info.Icon;
            stageUI.SetStage(monster.Info.Stage);
        }

        public void SetActive(bool isActive)
        {
            selected.SetActive(isActive);
        }
    }
}
