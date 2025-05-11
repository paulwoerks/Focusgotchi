using UnityEngine;
using TMPro;
using Game.UI;

namespace Game.GridMap
{
    public class GridDebugger<TGridObject>
    {
        private TextMeshPro[,] debugTextArray;

        public GridDebugger(Grid<TGridObject> grid)
        {
            Vector2Int gridSize = grid.GetGridSize();
            float cellSize = grid.GetCellSize();

            debugTextArray = new TextMeshPro[gridSize.x, gridSize.y];
            float duration = 60f;

            for (int x = 0; x < gridSize.x; x++)
            {
                for (int z = 0; z < gridSize.y; z++)
                {
                    Vector2Int pos = new Vector2Int(x, z);
                    Vector3 worldPos = grid.GetCellCenterWorldPosition(pos);

                    TGridObject gridObj = grid.GetGridObject(x, z);
                    string label = gridObj?.ToString() ?? "";

                    Color color = Color.white;
                    if (gridObj != null)
                    {
                        var prop = gridObj.GetType().GetProperty("IsWalkable");
                        if (prop != null && prop.PropertyType == typeof(bool))
                        {
                            bool isWalkable = (bool)prop.GetValue(gridObj);
                            color = isWalkable ? Color.green : Color.red;
                        }
                    }

                    debugTextArray[x, z] = WorldText.CreateText(
                        label,
                        null,
                        worldPos,
                        10,
                        color,
                        TextAlignmentOptions.Center
                    );

                    // Debug-Linien
                    Debug.DrawLine(grid.GetWorldPosition(pos), grid.GetWorldPosition(pos + Vector2Int.up), Color.white, duration);
                    Debug.DrawLine(grid.GetWorldPosition(pos), grid.GetWorldPosition(pos + Vector2Int.right), Color.white, duration);
                }
            }

            // Randlinien
            Debug.DrawLine(grid.GetWorldPosition(new Vector2Int(0, gridSize.y)), grid.GetWorldPosition(gridSize), Color.white, duration);
            Debug.DrawLine(grid.GetWorldPosition(new Vector2Int(gridSize.x, 0)), grid.GetWorldPosition(gridSize), Color.white, duration);

            // Automatisches Updaten
            grid.OnGridValueChanged += (sender, args) =>
            {
                TGridObject updatedObj = grid.GetGridObject(args.x, args.z);
                debugTextArray[args.x, args.z].text = updatedObj?.ToString();

                if (updatedObj != null)
                {
                    var prop = updatedObj.GetType().GetProperty("IsWalkable");
                    if (prop != null && prop.PropertyType == typeof(bool))
                    {
                        bool isWalkable = (bool)prop.GetValue(updatedObj);
                        debugTextArray[args.x, args.z].color = isWalkable ? Color.green : Color.red;
                    }
                }
            };
        }
    }
}