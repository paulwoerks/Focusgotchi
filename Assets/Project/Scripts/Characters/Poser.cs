using UnityEngine;
using Game.Services;
using Game.Services.Pooling;

namespace Game.Characters
{
    public class Poser : MonoBehaviour
    {
        [SerializeField] AnimationClip enterAnimation;
        Animator animator;
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void OnDisable()
        {
            SetPosing(false);
        }

        public void SetPosing(bool isPosing)
        {
            if (isPosing)
            {
                animator.Play(enterAnimation.name);
            }
        }
    }
}
