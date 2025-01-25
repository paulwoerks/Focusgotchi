using UnityEngine;

namespace Game.UI
{
    public class MonsterStageUI : MonoBehaviour
    {
        [SerializeField] GameObject[] stars;
        public void SetStage(int stage)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].SetActive(i <= stage);
            }
        }
    }
}
