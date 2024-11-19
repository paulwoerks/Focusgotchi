using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game.Management;

namespace Game
{
    public class Poser : MonoBehaviour
    {
        [SerializeField] string flexAnimation = "Flex";
        [SerializeField] GameObject flexFX;
        Animator animator;
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void SetPosing()
        {
            animator.SetTrigger(flexAnimation);

            if (flexFX != null)
            {
                Singleton.Pooler.Spawn(flexFX, transform.position, Quaternion.identity);
            }
        }
    }
}
