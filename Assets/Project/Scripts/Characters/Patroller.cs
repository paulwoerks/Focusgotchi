using System.Collections;
using UnityEngine;

namespace Game.Characters
{
    public class Patroller : MonoBehaviour
    {
        string moveBool = "IsMoving";
        bool isPatrolling;
        bool isIdle;
        Coroutine idleRoutine;
        Animator animator;
        float moveSpeed = 2f;
        float rotationSpeed = 5f;
        Vector2 walkingRange = new Vector2(5f, 5f);
        Vector2 minMaxIdleTime = new Vector2(2f, 10f);
        Vector3 destination;

        #region Life Cyle
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void OnDisable()
        {
            StopAllCoroutines();
            isPatrolling = false;
            idleRoutine = null;
        }

        void Update()
        {
            if (!isPatrolling) return;
            if (!isIdle)
            {
                WalkToDestination();
            }
            HandleRotation();
        }
        #endregion

        public void SetPatrolling(bool isPatrolling)
        {
            this.isPatrolling = isPatrolling;

            if (isPatrolling) SetIdle();
            else
            {
                if (idleRoutine == null) return;

                StopCoroutine(idleRoutine);
                idleRoutine = null;
            }
        }

        void WalkToDestination()
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            if (Vector3.Distance(transform.position, destination) < 1f)
                SetIdle();
        }

        void HandleRotation()
        {
            Vector3 targetDirection = (destination - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        void SetIdle()
        {
            if (idleRoutine != null) return;
            isIdle = true;
            animator.SetBool(moveBool, false);
            if (gameObject.activeSelf && gameObject.activeInHierarchy) idleRoutine = StartCoroutine(IdleTimer());

            destination = transform.position + new Vector3(-1f, 0f, Random.Range(0.5f, 3f));
        }

        void SetWalking()
        {
            destination = PickDestination();
            isIdle = false;
            animator.SetBool(moveBool, true);
        }

        Vector3 PickDestination()
        {
            return new Vector3(Random.Range(-walkingRange.x, walkingRange.x), transform.position.y, Random.Range(-walkingRange.y, walkingRange.y));
        }

        IEnumerator IdleTimer()
        {
            float idleTime = Random.Range(minMaxIdleTime.x, minMaxIdleTime.y);
            yield return new WaitForSeconds(idleTime);
            SetWalking();
            idleRoutine = null;
        }
    }
}
