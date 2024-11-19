using System.Collections;
using UnityEngine;

namespace Game
{
    public enum MonsterMode { Posing, Patrolling }
    public class MonsterController : MonoBehaviour
    {
        [SerializeField] MonsterMode currentMode;
        Patroller patroller;
        Poser poser;

        void Awake()
        {
            patroller = GetComponent<Patroller>();
            poser = GetComponent<Poser>();
        }


        public void SetMode(MonsterMode mode)
        {
            currentMode = mode;
            switch (currentMode)
            {
                case MonsterMode.Patrolling:
                    patroller.SetPatrolling();
                    break;
                case MonsterMode.Posing:
                    patroller.StopPatrolling();
                    poser.SetPosing();
                    break;
            }
        }
    }
}
