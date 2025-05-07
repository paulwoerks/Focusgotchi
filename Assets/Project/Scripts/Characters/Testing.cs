using UnityEngine;
using Game.Pathfinding;
using Game.Services.Input;

namespace Game.Characters
{
    public class Testing : MonoBehaviour
    {
        [SerializeField] InputDataSO inputData;
        [SerializeField] bool debug;
        [SerializeField] Vector3 origin = Vector3.zero;
        [SerializeField] float cellSize = 1f;
        [SerializeField] Vector2Int size = new(10, 10);
        Pathfinder pathFinder;
        void Awake()
        {
            CreatePath();
        }

        void CreatePath()
        {
            pathFinder = new Pathfinder(size, cellSize, origin, debug);
        }

        void
    }
}
