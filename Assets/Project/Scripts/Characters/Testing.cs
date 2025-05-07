using UnityEngine;
using Game.Pathfinding;
using Game.Services.Input;
using System.Collections.Generic;
using Sirenix.Utilities;

namespace Game.Characters
{
    public class Testing : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] InputReader inputReader;
        [SerializeField] Vector3 origin = Vector3.zero;
        [SerializeField] float cellSize = 1f;
        [SerializeField] Vector2Int size = new(10, 10);
        Pathfinder pathFinder;
        void Awake()
        {
            CreatePath();
        }

        void OnEnable()
        {
            inputReader.PrimaryDownEvent += OnPrimaryDown;
        }

        void OnPrimaryDown()
        {
            Vector2 screenPos2D = inputReader.PrimaryPosition;

            Vector3 pointerWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPos2D.x, screenPos2D.y, Camera.main.nearClipPlane));
            PathNode currentNode = pathFinder.GetNode(pointerWorldPosition);
            if (currentNode == null)
            {
                if (debug) Debug.LogWarning("Off the grid " + pointerWorldPosition);
                return;
            }
            List<PathNode> path = pathFinder.FindPath(Vector2Int.zero, currentNode.gridPosition);
            if (!path.IsNullOrEmpty())
            {
                if (debug) Debug.Log("Drawing path");
                for (int i = 0; i < path.Count - 1; i++)
                {
                    Debug.DrawLine(pathFinder.GetWorldPosition(path[i].gridPosition), pathFinder.GetWorldPosition(path[i + 1].gridPosition));
                }
            }
            else
            {
                if (debug) Debug.LogWarning("Path null or empty");
            }
        }

        void CreatePath()
        {
            pathFinder = new Pathfinder(size, cellSize, origin, debug);
        }
    }
}
