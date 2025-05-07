using System.Collections.Generic;
using UnityEngine;

namespace Game.Characters.Pathfinding
{
    // https://www.youtube.com/watch?v=UHnOW-OimLQ&t
    public class AStarManager : MonoBehaviour
    {
        public static AStarManager instance;
        private Node[] allNodes;

        private readonly List<Node> openSet = new();
        private readonly HashSet<Node> openSetLookup = new();

        void Awake()
        {
            instance = this;
        }

        void Start()
        {
            allNodes = FindObjectsOfType<Node>();
        }

        void ResetNodes()
        {
            for (int i = 0; i < allNodes.Length; i++)
            {
                Node node = allNodes[i];
                node.gCost = float.MaxValue;
                node.cameFrom = null;
            }
        }

        public List<Node> GeneratePath(Node start, Node end)
        {
            ResetNodes();

            start.gCost = 0;
            start.currentToEndCost = Vector2.Distance(start.transform.position, end.transform.position);

            openSet.Clear();
            openSetLookup.Clear();
            openSet.Add(start);
            openSetLookup.Add(start);

            Node currentNode = null;

            while (openSet.Count > 0)
            {
                currentNode = GetLowestTotalCostNode();
                openSet.Remove(currentNode);
                openSetLookup.Remove(currentNode);

                if (currentNode == end) return GetTrackedBackPath(currentNode, start, end); // return early if end node found in 1 move

                Vector3 currentPosition = currentNode.transform.position;

                for (int i = 0; i < currentNode.connections.Count; i++)
                {
                    Node neighbor = currentNode.connections[i];
                    float tentativeG = currentNode.gCost + Vector2.Distance(currentPosition, neighbor.transform.position);

                    if (tentativeG < neighbor.gCost)
                    {
                        neighbor.cameFrom = currentNode;
                        neighbor.gCost = tentativeG;
                        neighbor.currentToEndCost = Vector2.Distance(neighbor.transform.position, end.transform.position);

                        if (!openSetLookup.Contains(neighbor))
                        {
                            openSet.Add(neighbor);
                            openSetLookup.Add(neighbor);
                        }
                    }
                }
            }
            return null;
        }

        List<Node> GetTrackedBackPath(Node current, Node start, Node end)
        {
            List<Node> path = new() { end };
            while (current != start) // tracking path back
            {
                current = current.cameFrom;
                path.Add(current);
            }
            path.Reverse();
            return path;
        }

        Node GetLowestTotalCostNode()
        {
            Node lowestNode = openSet[0];
            float lowest = lowestNode.totalCost;

            for (int i = 1; i < openSet.Count; i++)
            {
                float cost = openSet[i].totalCost;
                if (cost < lowest)
                {
                    lowestNode = openSet[i];
                    lowest = cost;
                }
            }
            return lowestNode;
        }
    }
}
