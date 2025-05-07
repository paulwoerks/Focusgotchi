using System;
using UnityEngine;
using Game.UI;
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

            ShowGrid(debug);

            OnGridValueChanged += (object sender, OnGridValueChangedEventArgs eventArgs) =>
            {
                //
            };
        }

        public void ShowGrid(bool debug)
        {
            if (!debug) return;
            TextMeshPro[,] debugTextArray = new TextMeshPro[gridSize.x, gridSize.y];

            float duration = 60f;

            for (int x = 0; x < gridSize.x; x++)
            {
                for (int z = 0; z < gridSize.y; z++)
                {
                    debugTextArray[x, z] = WorldText.CreateText(gridArray[x, z]?.ToString(), null, GetWorldPosition(x, z) + (new Vector3(cellSize, 0, cellSize) * 0.5f), 10, Color.white, TextAlignmentOptions.Center);
                    Debug.DrawLine(GetWorldPosition(x, z), GetWorldPosition(x, z + 1), Color.white, duration);
                    Debug.DrawLine(GetWorldPosition(x, z), GetWorldPosition(x + 1, z), Color.white, duration);
                }
            }
            Debug.DrawLine(GetWorldPosition(0, gridSize.y), GetWorldPosition(gridSize.x, gridSize.y), Color.white, duration);
            Debug.DrawLine(GetWorldPosition(gridSize.x, 0), GetWorldPosition(gridSize.x, gridSize.y), Color.white, duration);

            OnGridValueChanged += (object sender, OnGridValueChangedEventArgs eventArgs) => debugTextArray[eventArgs.x, eventArgs.z].text = gridArray[eventArgs.x, eventArgs.z]?.ToString();
        }

        public Vector2Int GetGridSize() => gridSize;

        public float GetCellSize() => cellSize;

        public Vector3 GetWorldPosition(int x, int z)
        {
            Vector3 gridOffset = new Vector3(gridSize.x * cellSize, 0, gridSize.y * cellSize) * 0.5f;
            return new Vector3(x * cellSize, 0, z * cellSize) - gridOffset;
        }

        private void GetXY(Vector3 worldPosition, out int x, out int z)
        {
            x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
            z = Mathf.FloorToInt((worldPosition - originPosition).z / cellSize);
        }

        public void SetGridObject(Vector2Int gridCoordinates, TGridObject value)
        {
            if (gridCoordinates.x >= 0 && gridCoordinates.y >= 0 && gridCoordinates.x < gridSize.x && gridCoordinates.y < gridSize.y)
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
            if (x >= 0 && z >= 0 && x < gridSize.x && z < gridSize.y) return gridArray[x, z];
            return default;
        }

        public TGridObject GetGridObject(Vector3 worldPosition)
        {
            GetXY(worldPosition, out int x, out int z);
            return GetGridObject(x, z);
        }
    }
}