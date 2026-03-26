using System;
using Unity.Collections;

namespace Assets.Scripts.Systems.PathFinding.DOTS_PathFinding
{
    /// <summary>
    /// A simple min-heap implementation using Unity's Native Collections.
    /// This is used as a priority queue for the A* open list to efficiently find the node with the lowest F-cost.
    /// </summary>
    public struct NativeMinHeap : IDisposable
    {
        private NativeList<int> _items;
        private NativeArray<Node> _pathNodeArray;

        /// <summary>
        /// Initializes a new instance of the <see cref="NativeMinHeap"/> struct.
        /// </summary>
        /// <param name="allocator">The allocator to use for the internal NativeList.</param>
        /// <param name="pathNodeArray">A reference to the array of nodes, used for comparing F-costs.</param>
        public NativeMinHeap(Allocator allocator, NativeArray<Node> pathNodeArray)
        {
            _items = new NativeList<int>(allocator);
            _pathNodeArray = pathNodeArray;
        }

        /// <summary>
        /// Gets the number of items currently in the heap.
        /// </summary>
        public readonly int Count => _items.Length;

        /// <summary>
        /// Adds an item to the heap and maintains the min-heap property.
        /// </summary>
        /// <param name="itemIndex">The index of the node to add.</param>
        public void Enqueue(int itemIndex)
        {
            _items.Add(itemIndex);
            HeapifyUp(_items.Length - 1);
        }

        /// <summary>
        /// Removes and returns the item with the lowest F-cost from the heap.
        /// </summary>
        /// <returns>The index of the node with the lowest F-cost.</returns>
        public int Dequeue()
        {
            if (_items.Length == 0)
                throw new InvalidOperationException("Heap is empty");

            int item = _items[0];
            _items[0] = _items[_items.Length - 1];
            _items.RemoveAt(_items.Length - 1);

            if (_items.Length > 0)
                HeapifyDown(0);

            return item;
        }

        /// <summary>
        /// Restores the min-heap property by moving an element up the tree.
        /// This is called after adding a new item to the end of the list.
        /// </summary>
        /// <param name="index">The index of the element to move up.</param>
        private void HeapifyUp(int index)
        {
            if (index == 0) return;
            int parentIndex = (index - 1) / 2;

            if (_pathNodeArray[_items[index]].FCost < _pathNodeArray[_items[parentIndex]].FCost)
            {
                Swap(index, parentIndex);
                HeapifyUp(parentIndex);
            }
        }

        /// <summary>
        /// Restores the min-heap property by moving an element down the tree.
        /// This is called after removing the root element.
        /// </summary>
        /// <param name="index">The index of the element to move down.</param>
        private void HeapifyDown(int index)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int smallest = index;

            if (leftChild < _items.Length && _pathNodeArray[_items[leftChild]].FCost < _pathNodeArray[_items[smallest]].FCost)
            {
                smallest = leftChild;
            }
            if (rightChild < _items.Length && _pathNodeArray[_items[rightChild]].FCost < _pathNodeArray[_items[smallest]].FCost)
            {
                smallest = rightChild;
            }

            if (smallest != index)
            {
                Swap(index, smallest);
                HeapifyDown(smallest);
            }
        }

        /// <summary>
        /// Swaps two elements in the internal items list.
        /// </summary>
        /// <param name="indexA">The first index to swap.</param>
        /// <param name="indexB">The second index to swap.</param>
        private void Swap(int indexA, int indexB)
        {
            (_items[indexB], _items[indexA]) = (_items[indexA], _items[indexB]);
        }

        /// <summary>
        /// Disposes of the internal NativeList.
        /// </summary>
        public void Dispose()
        {
            _items.Dispose();
        }
    }
}