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
        Pathfinder pathfinder;
        void Awake()
        {
            CreatePathfinder();
        }

        void OnEnable()
        {
            inputReader.PrimaryDownEvent += GeneratePath;
            inputReader.SecondaryDownEvent += ToggleIsWalkable;
        }

        void GeneratePath()
        {
            PathNode currentNode = GetNodeFromScreenPosition(inputReader.PrimaryPosition);
            if (currentNode == null) return;

            List<PathNode> path = pathfinder.FindPath(Vector2Int.zero, currentNode.gridPosition);
            DrawPath(path);
        }

        void ToggleIsWalkable()
        {
            PathNode currentNode = GetNodeFromScreenPosition(inputReader.SecondaryPosition);
            if (currentNode == null) return;
            currentNode.SetIsWalkable(!currentNode.isWalkable);
            if (debug) Debug.Log($"Set ({currentNode.gridPosition}) isWalkable = {currentNode.isWalkable}");

        }

        PathNode GetNodeFromScreenPosition(Vector2 screenPosition)
        {
            Vector3 worldPosition = inputReader.GetWorldPosition(screenPosition, Vector3.zero);
            PathNode nodeFound = pathfinder.GetNode(worldPosition);
            if (nodeFound == null && debug) Debug.LogWarning("Off the grid " + worldPosition);
            return nodeFound;
        }

        void DrawPath(List<PathNode> path)
        {
            if (path.IsNullOrEmpty())
            {
                if (debug) Debug.LogWarning("Path null or empty");
                return;
            }
            if (debug) Debug.Log("Drawing path from " + path[0].gridPosition + " to " + path[path.Count - 1].gridPosition);
            for (int i = 0; i < path.Count - 1; i++)
            {
                Debug.DrawLine(pathfinder.GetCellCenterWorldPosition(path[i].gridPosition), pathfinder.GetCellCenterWorldPosition(path[i + 1].gridPosition), Color.red, 5f);
            }
        }

        void CreatePathfinder()
        {
            pathfinder = new Pathfinder(size, cellSize, origin, debug);
        }
    }
}
