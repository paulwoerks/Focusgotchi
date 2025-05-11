using System.Collections;
using System.Collections.Generic;
using Game.Pathfinding;
using UnityEngine;

namespace Game.Characters
{
    public class Patroller : MonoBehaviour
    {
        enum State { Patrolling, Idle }

        [Header("Info")]
        [SerializeField] State currentState;

        [Header("Settings")]
        [SerializeField] Vector2 idleTime = new Vector2(2f, 10f);

        float moveSpeed = 1.5f;
        float rotationSpeed = 2f;
        string moveBool = "IsMoving";

        Coroutine idleRoutine;
        Animator animator;
        Vector2 walkableAreaSize;

        Pathfinder pathfinder;
        List<Vector3> pathVectorList;
        PathNode currentCell;
        Vector3 targetCellPosition;
        int currentPathIndex;

        #region Unity Lifecycle
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Start()
        {
            SetPatrolling();
        }

        void OnEnable()
        {
            if (pathfinder != null)
            {
                currentCell = pathfinder.GetNode(transform.position);
                currentCell?.SetIsWalkable(false);
            }
        }

        void OnDisable()
        {
            StopAllCoroutines();
            idleRoutine = null;
            currentCell?.SetIsWalkable(true);
        }

        void Update()
        {
            HandleMovement();
        }
        #endregion

        public void SetPathfinder(Pathfinder pathfinder)
        {
            this.pathfinder = pathfinder;
            walkableAreaSize = (Vector2)pathfinder.GetGridSize() / 2f * pathfinder.GetCellSize();
            currentCell = pathfinder.GetNode(transform.position);
            currentCell?.SetIsWalkable(false);
        }

        public void SetIdleTime(Vector2 idleTime)
        {
            this.idleTime = idleTime;
        }

        void SetDestination(Vector3 destination)
        {
            currentPathIndex = 0;
            pathVectorList = pathfinder.FindPath(transform.position, destination);

            if (pathVectorList == null || pathVectorList.Count < 2)
            {
                SetIdle(); // Zu kurzer oder kein Pfad
                return;
            }

            // Entferne Startpunkt
            pathVectorList.RemoveAt(0);

            currentPathIndex = 0;
            targetCellPosition = pathVectorList[currentPathIndex];

            currentCell?.SetIsWalkable(true); // Alte Zelle freigeben
            currentCell = pathfinder.GetNode(targetCellPosition);
            currentCell?.SetIsWalkable(false);
        }

        void HandleMovement()
        {
            if (currentState != State.Patrolling || pathVectorList == null) return;

            float distance = Vector3.Distance(transform.position, targetCellPosition);
            bool hasReachedCell = distance <= 0.5f;

            if (hasReachedCell)
            {
                currentPathIndex++;

                if (currentPathIndex < pathVectorList.Count)
                {
                    currentCell?.SetIsWalkable(true);
                    targetCellPosition = pathVectorList[currentPathIndex];
                    currentCell = pathfinder.GetNode(targetCellPosition);
                    currentCell?.SetIsWalkable(false);
                }
                else
                {
                    SetIdle();
                }
            }
            else
            {
                Vector3 moveDirection = (targetCellPosition - transform.position).normalized;
                transform.position += transform.forward * moveSpeed * Time.deltaTime;

                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        void StopMoving()
        {
            pathVectorList = null;
        }

        void StopIdle()
        {
            if (idleRoutine != null)
            {
                StopCoroutine(idleRoutine);
                idleRoutine = null;
            }
        }

        public void SetPatrolling()
        {
            StopIdle();
            currentState = State.Patrolling;
            SetDestination(PickDestination());
            animator.SetBool(moveBool, true);
        }

        void SetIdle()
        {
            StopMoving();
            currentState = State.Idle;
            animator.SetBool(moveBool, false);

            currentCell?.SetIsWalkable(true); // Zielzelle wieder freigeben

            if (gameObject.activeSelf && gameObject.activeInHierarchy)
            {
                idleRoutine = StartCoroutine(IdleTimer());
            }
        }

        Vector3 PickDestination()
        {
            return new Vector3(
                Random.Range(-walkableAreaSize.x, walkableAreaSize.x),
                transform.position.y,
                Random.Range(-walkableAreaSize.y, walkableAreaSize.y)
            );
        }

        IEnumerator IdleTimer()
        {
            float idleTime = Random.Range(this.idleTime.x, this.idleTime.y);
            yield return new WaitForSeconds(idleTime);
            SetPatrolling();
        }
    }
}