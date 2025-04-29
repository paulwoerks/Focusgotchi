using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.GridMap
{
    public class MonsterGrid : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] Vector2 size = new Vector2(10, 10);
        [SerializeField] Vector3 gridPosition = Vector3.zero;
        [SerializeField] float cellSize = 10;

        Grid<bool> grid;
        void Awake()
        {
            CreateGrid();
        }

        [Button("CreateGrid")]
        void CreateGrid()
        {
            if (debug) Debug.Log("Creating grid ...");
            grid = new((int)size.x, (int)size.y, cellSize, gridPosition, debug);
        }
    }
}
