using Game.Services.Input;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.GridMap
{
    public class MonsterGrid : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] Vector2Int gridSize = new Vector2Int(10, 10);
        [SerializeField] Vector3 gridPosition = Vector3.zero;
        [SerializeField] float cellSize = 10;

        Grid<HeatMapGridObject> grid;

        [SerializeField] InputDataSO inputData;
        void Awake()
        {
            CreateGrid();
        }

        void OnEnable()
        {
            inputData.OnPrimaryUp += UpdateValue;
        }

        void OnDisable()
        {
            inputData.OnPrimaryUp -= UpdateValue;
        }

        [Button("CreateGrid")]
        void CreateGrid()
        {
            if (debug) Debug.Log("Creating grid ...");
            grid = new Grid<HeatMapGridObject>(gridSize, cellSize, gridPosition, (Grid<HeatMapGridObject> g, Vector2Int gridSize) => new HeatMapGridObject(g, this.gridSize), debug);
        }


        void UpdateValue()
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(inputData.PrimaryPosition);
            HeatMapGridObject obj = grid.GetGridObject(mouseWorldPos);

            if (debug) Debug.Log("(" + mouseWorldPos + "): " + obj != null);

            if (obj != null)
            {
                obj.AddValue(5);
            }
        }
    }

    public class HeatMapGridObject
    {
        private int min = 0;
        private int max = 100;

        public int value;
        private Vector2Int gridCoordinates;

        private Grid<HeatMapGridObject> grid;

        public HeatMapGridObject(Grid<HeatMapGridObject> grid, Vector2Int gridCoordinates)
        {
            this.gridCoordinates = gridCoordinates;
            this.grid = grid;
        }

        public void AddValue(int addValue)
        {
            value += addValue;
            Mathf.Clamp(value, min, max);
            grid.TriggerGridObjectChanged(gridCoordinates);
        }

        public float GetValueNormalized()
        {
            return (float)value / max;
        }

        public override string ToString()
        {
            return value.ToString();
        }
    }
}
