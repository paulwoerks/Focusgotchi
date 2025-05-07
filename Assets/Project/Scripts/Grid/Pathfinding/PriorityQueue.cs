using System;
using System.Collections.Generic;

namespace Game.GridMap
{
    // Min-Heap Priority Queue (generic)
    public class PriorityQueue<T>
    {
        private readonly List<(T item, int priority)> heap = new();

        public int Count => heap.Count;

        public void Enqueue(T item, int priority)
        {
            heap.Add((item, priority));
            HeapifyUp(heap.Count - 1);
        }

        public T Dequeue()
        {
            if (heap.Count == 0) throw new InvalidOperationException("Queue is empty");
            T item = heap[0].item;
            heap[0] = heap[^1];
            heap.RemoveAt(heap.Count - 1);
            HeapifyDown(0);
            return item;
        }

        public bool Contains(T item)
        {
            return heap.Exists(x => EqualityComparer<T>.Default.Equals(x.item, item));
        }

        public void UpdatePriority(T item, int newPriority)
        {
            for (int i = 0; i < heap.Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(heap[i].item, item))
                {
                    heap[i] = (item, newPriority);
                    HeapifyUp(i);
                    HeapifyDown(i);
                    return;
                }
            }
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (heap[index].priority >= heap[parentIndex].priority) break;
                (heap[index], heap[parentIndex]) = (heap[parentIndex], heap[index]);
                index = parentIndex;
            }
        }

        private void HeapifyDown(int index)
        {
            int lastIndex = heap.Count - 1;
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int smallest = index;

                if (leftChild <= lastIndex && heap[leftChild].priority < heap[smallest].priority)
                    smallest = leftChild;
                if (rightChild <= lastIndex && heap[rightChild].priority < heap[smallest].priority)
                    smallest = rightChild;

                if (smallest == index) break;

                (heap[index], heap[smallest]) = (heap[smallest], heap[index]);
                index = smallest;
            }
        }
    }
}