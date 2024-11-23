using UnityEngine;

namespace Game
{
    public class UpgradeSlotUI : MonoBehaviour
    {
        [SerializeField] bool debug;

        enum State { Preview = 0, Claimable = 1, NextToClaim = 2, Claimed = 3 }
        [SerializeField] State currentState;
        [SerializeField] GameObject[] icons;
        Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void Spawn()
        {
            SetClaimed();
        }

        public void SetPreview()
        {
            State nextState = State.Preview;
            currentState = nextState;

            SetIconActive((int)currentState);
            animator?.SetTrigger("Appear");
            if (debug) Debug.Log(currentState);
        }


        public void SetClaimed()
        {
            State nextState = State.Claimed;
            if (currentState.Equals(nextState)) return;
            currentState = nextState;

            SetIconActive((int)currentState);
            animator?.SetTrigger("Appear");
            if (debug) Debug.Log(currentState);
        }

        public void SetStateClaimable()
        {
            State nextState = State.Claimable;
            if (currentState.Equals(nextState)) return;
            currentState = nextState;
            SetIconActive((int)currentState);
            if (debug) Debug.Log(currentState);
        }

        public void SetNextToClaim()
        {
            State nextState = State.NextToClaim;
            if (currentState.Equals(nextState)) return;
            currentState = nextState;
            SetIconActive((int)currentState);
            animator?.SetTrigger("NextToClaim");
            if (debug) Debug.Log(currentState);
        }

        void SetIconActive(int activeIndex)
        {
            for (int i = 0; i < icons.Length; i++)
            {
                icons[i].SetActive(i == activeIndex);
            }
        }
    }
}
