using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game.Data.Anchors
{
    [CreateAssetMenu(menuName = "Data/Anchors/Group")]
    public class GameObjectGroupSO : ScriptableObject
    {
        [SerializeField] bool debug;
        [SerializeField] List<GameObject> group = new();

        public List<GameObject> Group => group;

        public int Count => group.Count;

        public event Action<GameObject> OnAdded;
        public event Action<GameObject> OnRemoved;

        private void OnEnable()
        {
            Clear(); // To Reset after game stopped
        }

        public void Clear()
        {
            group.Clear();
        }


        public void Add(GameObject instance)
        {
            if (group.Contains(instance))
            {
                if (debug)
                    Debug.LogWarning($"Failed to add Member. Group already contains {instance}.");
                return;
            }
            group.Add(instance);
            OnAdded?.Invoke(instance);
        }

        public void Remove(GameObject instance)
        {
            if (!group.Contains(instance))
            {
                if (debug)
                    Debug.LogWarning($"Cant remove {instance}, it was not a member of the group.");
                return;
            }
            group.Remove(instance);
            OnRemoved?.Invoke(instance);
        }
    }
}
