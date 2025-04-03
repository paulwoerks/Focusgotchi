using UnityEngine;
using Game.Services;

namespace Game.Characters
{
    public class Poser : MonoBehaviour
    {
        [SerializeField] AnimationClip enterAnimation;
        [SerializeField] GameObject fxPrefab;
        GameObject fx;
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

                if (fxPrefab != null) fx = ServiceRegistry.Pooler.Spawn(fxPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                if (fx != null)
                {
                    ServiceRegistry.Pooler.Despawn(fx);
                }
            }
        }
    }
}
