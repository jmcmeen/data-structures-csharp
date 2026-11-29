namespace LabUtils
{
    /// <summary>
    /// A queue built on a circular array. Items leave from the front and join at the back.
    /// Instead of shifting everything forward when the front item leaves, the front index
    /// moves forward and wraps around to the start of the array when it reaches the end.
    /// </summary>
    /// <typeparam name="T">The type of value the queue holds</typeparam>
    public class ArrayQueue<T>
    {
        private T[] _items;
        private int _front;

        //public auto-implemented property
        public int Count { get; private set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="capacity">How many items fit before the array has to grow</param>
        public ArrayQueue(int capacity = 4)
        {
            _items = new T[Math.Max(1, capacity)];
        }

        /// <summary>
        /// Adds a value to the back of the queue. O(1), except when the array is full and
        /// has to be copied into one twice as big
        /// </summary>
        /// <param name="value">The value to add</param>
        public void Enqueue(T value)
        {
            if (Count == _items.Length)
            {
                Grow();
            }

            //the back is Count places after the front, wrapping around with %
            int back = (_front + Count) % _items.Length;
            _items[back] = value;
            Count++;
        }

        /// <summary>
        /// Removes the value at the front of the queue. O(1)
        /// </summary>
        /// <returns>The value that was at the front</returns>
        public T Dequeue()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("The queue is empty.");
            }

            T value = _items[_front];
            _items[_front] = default!;
            _front = (_front + 1) % _items.Length;
            Count--;
            return value;
        }

        /// <summary>
        /// Looks at the value at the front without removing it. O(1)
        /// </summary>
        /// <returns>The value at the front</returns>
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("The queue is empty.");
            }

            return _items[_front];
        }

        /// <summary>
        /// Copies the items, in queue order, into an array twice as big. The front moves
        /// back to index 0, so the items no longer wrap around.
        /// </summary>
        private void Grow()
        {
            T[] bigger = new T[_items.Length * 2];
            for (int i = 0; i < Count; i++)
            {
                bigger[i] = _items[(_front + i) % _items.Length];
            }

            _items = bigger;
            _front = 0;
        }

        /// <summary>
        /// Creates a string representation of the queue, front first
        /// </summary>
        /// <returns>The values from front to back</returns>
        public override string ToString()
        {
            List<string> parts = new List<string>();
            for (int i = 0; i < Count; i++)
            {
                parts.Add($"{_items[(_front + i) % _items.Length]}");
            }

            return $"front [{string.Join(", ", parts)}] back";
        }
    }
}
