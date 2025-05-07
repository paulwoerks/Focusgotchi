using System.Collections.Generic;
using UnityEngine;

namespace Game.Characters.Pathfinding
{
    public class Node : MonoBehaviour
    {
        public Node cameFrom;
        public List<Node> connections = new();

        [Tooltip("How many moves it takes to get to each node")]
        public float gCost; // g
        [Tooltip("Estimate cost from current node to end node")]
        public float currentToEndCost; // h
        [Tooltip("gScore + hScore")]
        public float totalCost => gCost + currentToEndCost; // F

        private void OnDrawGizmos()
        {
            if (connections.Count == 0) return;
            Gizmos.color = Color.blue;
            foreach (Node connection in connections)
            {
                Gizmos.DrawLine(transform.position, connection.transform.position);
            }
        }
    }
}
