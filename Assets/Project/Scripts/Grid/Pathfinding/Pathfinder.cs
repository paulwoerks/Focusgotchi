using System.Collections.Generic;
using UnityEngine;
using Game.GridMap;
using PlasticPipe.PlasticProtocol.Messages;

namespace Game.Pathfinding
{
    public class Pathfinder
    {
        private const int MOVE_STRAIGHT_COST = 10;
        private const int MOVE_DIAGONAL_COST = 14;
        private Grid<PathNode> grid;
        private HashSet<PathNode> closedSet = new();
        private PriorityQueue<PathNode> openList = new(); // Priority Queue für die offenen Knoten
        public Pathfinder(Vector2Int size, float cellSize, Vector3 origin, bool debug = false)
        {
            grid = new Grid<PathNode>(size, cellSize, origin, (Grid<PathNode> g, Vector2Int gridPosition) => new PathNode(g, gridPosition), debug);
            if (debug)
            {
                GridDebugger<PathNode> gridDebugger = new(grid);
            }
        }
        public Vector2Int GetGridSize() => grid.GetGridSize();
        public float GetCellSize() => grid.GetCellSize();
        public PathNode GetNode(Vector2Int gridPosition) => grid.GetGridObject(gridPosition.x, gridPosition.y);
        public PathNode GetNode(Vector3 worldPosition) => grid.GetGridObject(worldPosition);
        public Vector3 GetWorldPosition(Vector2Int gridPosition) => grid.GetWorldPosition(gridPosition);
        public Vector3 GetCellCenterWorldPosition(Vector2Int gridPosition) => grid.GetCellCenterWorldPosition(gridPosition);

        public List<Vector3> FindPath(Vector3 startWorldPosition, Vector3 endWorldPosition)
        {
            grid.GetXY(startWorldPosition, out int startX, out int startY);
            grid.GetXY(endWorldPosition, out int endX, out int endY);
            List<PathNode> path = FindPath(new Vector2Int(startX, startY), new Vector2Int(endX, endY));

            if (path == null)
            {
                Debug.LogError("Path == null");
                return null;
            }

            List<Vector3> vectorPath = new();
            foreach (PathNode pathNode in path)
            {
                vectorPath.Add(GetCellCenterWorldPosition(pathNode.gridPosition));
            }
            return vectorPath;
        }
        public List<PathNode> FindPath(Vector2Int startPosition, Vector2Int endPosition)
        {
            PathNode startNode = grid.GetGridObject(startPosition.x, startPosition.y);
            PathNode endNode = grid.GetGridObject(endPosition.x, endPosition.y);

            if (startNode == null)
            {
                Debug.LogError($"StartNode not found at {startPosition}");
                return null;
            }
            if (endNode == null)
            {
                Debug.LogError($"EndNode not found at {endPosition}");
                return null;
            }
            closedSet = new();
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

                closedSet.Add(currentNode);

                foreach (PathNode neighbourNode in currentNode.GetNeighbourList())
                {
                    if (closedSet.Contains(neighbourNode)) continue;
                    if (!neighbourNode.isWalkable)
                    {
                        closedSet.Add(neighbourNode);
                        continue;
                    }

                    int temporaryCostToNext = currentNode.costToNext + CalculateDistanceCost(currentNode.gridPosition, neighbourNode.gridPosition);
                    if (temporaryCostToNext < neighbourNode.costToNext)
                    {
                        neighbourNode.cameFromNode = currentNode;
                        neighbourNode.costToNext = temporaryCostToNext;
                        neighbourNode.costToEnd = CalculateDistanceCost(neighbourNode.gridPosition, endNode.gridPosition);
                        neighbourNode.CalculateTotalCost();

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