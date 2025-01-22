using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game.Management;

namespace Game
{
    public class Poser : MonoBehaviour
    {
        [SerializeField] string flexAnimation = "Flex";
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
                animator.SetTrigger(flexAnimation);

                if (fxPrefab != null) fx = Singleton.Pooler.Spawn(fxPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                if (fx != null)
                {
                    Singleton.Pooler.Despawn(fx);
                }
            }
        }
    }
}
