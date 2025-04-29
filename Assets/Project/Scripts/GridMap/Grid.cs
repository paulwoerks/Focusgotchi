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

        private int width;
        private int height;
        private float cellSize;
        private Vector3 originPosition;
        private TGridObject[,] gridArray;

        public Grid(int width, int height, float cellSize, Vector3 originPosition, bool debug = false)
        {
            this.width = width;
            this.height = height;
            this.cellSize = cellSize;
            this.originPosition = originPosition;

            gridArray = new TGridObject[width, height];

            if (debug)
            {
                TextMeshPro[,] debugTextArray = new TextMeshPro[width, height];

                for (int x = 0; x < gridArray.GetLength(0); x++)
                {
                    for (int z = 0; z < gridArray.GetLength(1); z++)
                    {
                        debugTextArray[x, z] = WorldText.CreateText(gridArray[x, z].ToString(), null, GetWorldPosition(x, z) + new Vector3(cellSize, cellSize) * 0.5f, 15, Color.white, TextAlignmentOptions.Center);
                        Debug.DrawLine(GetWorldPosition(x, z), GetWorldPosition(x, z + 1), Color.white, 100f);
                        Debug.DrawLine(GetWorldPosition(x, z), GetWorldPosition(x + 1, z), Color.white, 100f);
                    }
                }
                Debug.DrawLine(GetWorldPosition(0, height), GetWorldPosition(width, height), Color.white, 100f);
                Debug.DrawLine(GetWorldPosition(width, 0), GetWorldPosition(width, height), Color.white, 100f);

                OnGridValueChanged += (object sender, OnGridValueChangedEventArgs eventArgs) =>
                {
                    debugTextArray[eventArgs.x, eventArgs.z].text = gridArray[eventArgs.x, eventArgs.z].ToString();
                };
            }
        }

        public int GetWidth()
        {
            return width;
        }

        public int GetHeight()
        {
            return height;
        }

        public float GetCellSize()
        {
            return cellSize;
        }

        public Vector3 GetWorldPosition(int x, int z)
        {
            float gridWidth = width * cellSize;
            float gridHeight = height * cellSize;

            // Verschiebe jede Position um die Hälfte des Grids
            return new Vector3(x * cellSize, 0, z * cellSize) - new Vector3(gridWidth, 0, gridHeight) * 0.5f;
        }

        private void GetXY(Vector3 worldPosition, out int x, out int z)
        {
            x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
            z = Mathf.FloorToInt((worldPosition - originPosition).z / cellSize);
        }

        public void SetValue(int x, int z, TGridObject value)
        {
            if (x >= 0 && z >= 0 && x < width && z < height)
            {
                gridArray[x, z] = value;
                if (OnGridValueChanged != null) OnGridValueChanged(this, new OnGridValueChangedEventArgs { x = x, z = z });
            }
        }

        public void SetValue(Vector3 worldPosition, TGridObject value)
        {
            int x, z;
            GetXY(worldPosition, out x, out z);
            SetValue(x, z, value);
        }

        public TGridObject GetValue(int x, int z)
        {
            if (x >= 0 && z >= 0 && x < width && z < height)
            {
                return gridArray[x, z];
            }
            else
            {
                return default;
            }
        }

        public TGridObject GetValue(Vector3 worldPosition)
        {
            int x, z;
            GetXY(worldPosition, out x, out z);
            return GetValue(x, z);
        }

    }

}