using System.Collections.Generic;
using UnityEngine;
using Game.GridMap;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Game.Pathfinding
{
    public class Pathfinder
    {
        private const int MOVE_STRAIGHT_COST = 10;
        private const int MOVE_DIAGONAL_COST = 14;
        private Grid<PathNode> grid;
        public List<PathNode> closedList;
        private PriorityQueue<PathNode> openList; // Priority Queue für die offenen Knoten
        public Pathfinder(Vector2Int size, float cellSize, Vector3 origin, bool debug = false)
        {
            grid = new Grid<PathNode>(size, cellSize, origin, (Grid<PathNode> g, Vector2Int gridPosition) => new PathNode(g, gridPosition), debug);
            openList = new PriorityQueue<PathNode>(); // Initialisieren der Priority Queue
        }
        public PathNode GetNode(Vector2Int gridPosition) => grid.GetGridObject(gridPosition.x, gridPosition.y);
        public PathNode GetNode(Vector3 worldPosition) => grid.GetGridObject(worldPosition);
        public Vector3 GetWorldPosition(Vector2Int gridPosition) => grid.GetWorldPosition(gridPosition.x, gridPosition.y);
        public List<PathNode> FindPath(Vector2Int startPosition, Vector2Int endPosition)
        {
            PathNode startNode = grid.GetGridObject(startPosition.x, startPosition.y);
            PathNode endNode = grid.GetGridObject(endPosition.x, endPosition.y);

            closedList = new();
            openList = new();
            openList.Enqueue(startNode, startNode.costTotal);

            Vector2Int gridSize = grid.GetGridSize();
            // Initialisiere alle Knoten im Grid
            for (int x = 0; x < gridSize.x; x++)
            {
                for (int z = 0; z < gridSize.y; z++)
                {
                    PathNode pathNode = grid.GetGridObject(x, z);
                    pathNode.costToNext = int.MaxValue;
                    pathNode.CalculateTotalCost();
                    pathNode.cameFromNode = null;
                }
            }

            startNode.costToNext = 0;
            startNode.costToEnd = CalculateDistanceCost(startNode.gridPosition, endNode.gridPosition);
            startNode.CalculateTotalCost();

            while (openList.Count > 0)
            {
                PathNode currentNode = openList.Dequeue(); // Dequeue gibt den Knoten mit den niedrigsten Kosten zurück

                if (currentNode == endNode) // Finaler Knoten erreicht
                {
                    return CalculatePath(endNode);
                }

                closedList.Add(currentNode);

                foreach (PathNode neighbourNode in currentNode.GetNeighbourList())
                {
                    if (closedList.Contains(neighbourNode)) continue;

                    int temporaryCostToNext = currentNode.costToNext + CalculateDistanceCost(currentNode.gridPosition, neighbourNode.gridPosition);
                    if (temporaryCostToNext < neighbourNode.costToNext)
                    {
                        neighbourNode.cameFromNode = currentNode;
                        neighbourNode.costToNext = temporaryCostToNext;
                        neighbourNode.costToEnd = CalculateDistanceCost(neighbourNode.gridPosition, endNode.gridPosition);
                        neighbourNode.CalculateTotalCost();

                        // Falls der Nachbarknoten noch nicht in der Queue ist, füge ihn hinzu, andernfalls aktualisiere die Priorität
                        if (!openList.Contains(neighbourNode))
                        {
                            openList.Enqueue(neighbourNode, neighbourNode.costTotal);
                        }
                        else
                        {
                            openList.UpdatePriority(neighbourNode, neighbourNode.costTotal); // Priorität aktualisieren
                        }
                    }
                }
            }

            Debug.LogError("No path found, out of nodes on openList");
            return null;
        }

        List<PathNode> CalculatePath(PathNode endNode)
        {
            List<PathNode> path = new() { endNode };
            PathNode currentNode = endNode;
            while (currentNode.cameFromNode != null)
            {
                path.Add(currentNode.cameFromNode);
                currentNode = currentNode.cameFromNode;
            }
            path.Reverse();
            return path;
        }

        int CalculateDistanceCost(Vector2Int from, Vector2Int to)
        {
            Vector2Int distance = new Vector2Int(Mathf.Abs(from.x - to.x), Mathf.Abs(from.y - to.y));
            int remaining = Mathf.Abs(distance.x - distance.y);
            return MOVE_DIAGONAL_COST * Mathf.Min(distance.x, distance.y) + MOVE_STRAIGHT_COST * remaining;
        }
    }
}