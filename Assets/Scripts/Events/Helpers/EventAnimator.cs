using UnityEngine;

namespace Game.Events.Helpers
{
    public class EventAnimator : MonoBehaviour
    {
        [System.Serializable]
        public class EventAnimation
        {
            [Header("Animation to play")]
            [SerializeField] string playAnimation;
            [Header("Listening to ...")]
            public VoidEventSO OnEvent;
            Animator animator;

            public void SetAnimator(Animator animator) => this.animator = animator;

            public void Play() => animator.Play(playAnimation);
        }

        [SerializeField] EventAnimation[] eventAnimations;
        Animator animator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            foreach (EventAnimation eventAnimation in eventAnimations)
            {
                eventAnimation.SetAnimator(animator);
            }
        }

        private void OnEnable()
        {
            foreach (EventAnimation eventAnimation in eventAnimations)
            {
                eventAnimation.OnEvent.Subscribe(eventAnimation.Play, this);
            }
        }

        private void OnDisable()
        {
            foreach (EventAnimation eventAnimation in eventAnimations)
            {
                eventAnimation.OnEvent.Unsubscribe(eventAnimation.Play, this);
            }
        }
    }
}
