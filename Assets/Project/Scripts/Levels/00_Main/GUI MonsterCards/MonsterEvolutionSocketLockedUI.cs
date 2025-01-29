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
        [SerializeField] Material sepiaMaterial;

        public void SetMonster(Monster monster)
        {
            monsterIcon.sprite = monster.Info.Icon;
            stageUI.SetStage(monster.Info.Stage);
        }

        public void SetActive(bool isActive)
        {
            if (isActive)
            {
                monsterIcon.material = null;
            }
            else
            {
                monsterIcon.material = sepiaMaterial;
            }
        }
    }
}
