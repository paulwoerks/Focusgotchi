using System;
using UnityEngine;
using TMPro;

namespace Game.GridMap
{
    public class Grid<TGridObject>
    {
        public event EventHandler<OnGridValueChangedEventArgs> OnGridValueChanged;

        public class OnGridValueChangedEventArgs : EventArgs
        {
            public int x;
            public int z;
        }

        private Vector2Int gridSize;
        private float cellSize;
        private Vector3 originPosition;
        private TGridObject[,] gridArray;
        private TextMeshPro[,] debugTextArray;

        public Grid(Vector2Int gridSize, float cellSize, Vector3 originPosition, Func<Grid<TGridObject>, Vector2Int, TGridObject> createGridObject, bool debug = false)
        {
            this.gridSize = gridSize;
            this.cellSize = cellSize;
            this.originPosition = originPosition;

            gridArray = new TGridObject[gridSize.x, gridSize.y];

            for (int x = 0; x < gridSize.x; x++)
            {
                for (int z = 0; z < gridSize.y; z++)
                {
                    gridArray[x, z] = createGridObject(this, new Vector2Int(x, z));
                }
            }
        }



        public Vector2Int GetGridSize() => gridSize;

        public float GetCellSize() => cellSize;

        public Vector3 GetWorldPosition(Vector2Int gridPosition)
        {
            Vector3 gridOffset = new Vector3(gridSize.x * cellSize, 0, gridSize.y * cellSize) * 0.5f;
            return originPosition + new Vector3(gridPosition.x * cellSize, 0, gridPosition.y * cellSize) - gridOffset;
        }

        public Vector3 GetCellCenterWorldPosition(Vector2Int gridPosition)
        {
            Vector3 bottomLeft = GetWorldPosition(gridPosition);
            return bottomLeft + new Vector3(cellSize, 0, cellSize) * 0.5f;
        }

        public void GetXY(Vector3 worldPosition, out int x, out int z)
        {
            Vector3 gridOffset = new Vector3(gridSize.x * cellSize, 0, gridSize.y * cellSize) * 0.5f;
            Vector3 adjustedPosition = worldPosition - originPosition + gridOffset;

            x = Mathf.FloorToInt(adjustedPosition.x / cellSize);
            z = Mathf.FloorToInt(adjustedPosition.z / cellSize);
        }

        public void SetGridObject(Vector2Int gridCoordinates, TGridObject value)
        {
            if (IsInBounds(gridCoordinates))
            {
                gridArray[gridCoordinates.x, gridCoordinates.y] = value;
                TriggerGridObjectChanged(gridCoordinates);
            }
        }

        public void TriggerGridObjectChanged(Vector2Int gridCoordinates)
        {
            OnGridValueChanged?.Invoke(this, new OnGridValueChangedEventArgs { x = gridCoordinates.x, z = gridCoordinates.y });
        }

        public void SetGridObject(Vector3 worldPosition, TGridObject value)
        {
            GetXY(worldPosition, out int x, out int z);
            SetGridObject(new Vector2Int(x, z), value);
        }

        public TGridObject GetGridObject(int x, int z)
        {
            if (IsInBounds(x, z))
                return gridArray[x, z];
            return default;
        }

        public TGridObject GetGridObject(Vector3 worldPosition)
        {
            GetXY(worldPosition, out int x, out int z);
            return GetGridObject(x, z);
        }

        private bool IsInBounds(int x, int z) => x >= 0 && z >= 0 && x < gridSize.x && z < gridSize.y;

        private bool IsInBounds(Vector2Int coords) => IsInBounds(coords.x, coords.y);
    }
}