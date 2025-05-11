using System.Collections.Generic;
using UnityEngine;
using Game.GridMap;

namespace Game.Pathfinding
{
    public class PathNode
    {
        private Grid<PathNode> grid;
        public Vector2Int gridPosition;

        public int costToNext;
        public int costToEnd;
        public int costTotal { get; private set; }
        public bool isWalkable { get; private set; }
        public PathNode cameFromNode;

        private List<PathNode> neighbourList = null;

        public PathNode(Grid<PathNode> grid, Vector2Int gridPosition)
        {
            this.grid = grid;
            this.gridPosition = gridPosition;
            isWalkable = true;
        }

        public void CalculateTotalCost() => costTotal = costToNext + costToEnd;
        public void SetIsWalkable(bool isWalkable)
        {
            this.isWalkable = isWalkable;
            grid.TriggerGridObjectChanged(gridPosition);
        }
        private static readonly Vector2Int[] neighbourDirections = new Vector2Int[] {
            new( 0,  1), // Up
            new( 1,  0), // Right
            new( 0, -1), // Down
            new(-1,  0), // Left
            new( 1,  1), // Up-Right
            new( 1, -1), // Down-Right
            new(-1,  1), // Up-Left
            new(-1, -1), // Down-Left
        };

        public List<PathNode> GetNeighbourList()
        {
            if (neighbourList != null) return neighbourList;
            neighbourList = new();

            Vector2Int pos = gridPosition;
            Vector2Int gridSize = grid.GetGridSize();

            foreach (Vector2Int offset in neighbourDirections)
            {
                Vector2Int neighbourPos = pos + offset;

                if (neighbourPos.x >= 0 && neighbourPos.x < gridSize.x &&
                    neighbourPos.y >= 0 && neighbourPos.y < gridSize.y)
                {
                    PathNode neighbour = grid.GetGridObject(neighbourPos.x, neighbourPos.y);
                    if (neighbour != null) neighbourList.Add(neighbour);
                }
            }

            return neighbourList;
        }
        public override string ToString() => $"{gridPosition.x}, {gridPosition.y}";
    }
}
