namespace LabUtils
{
    /// <summary>
    /// A queue built from linked nodes. Items leave from the head and join at the tail,
    /// so both ends are O(1) and the queue never has to grow an array.
    /// </summary>
    /// <typeparam name="T">The type of value the queue holds</typeparam>
    public class LinkedQueue<T>
    {
        private SinglyLinkedNode<T>? _head;
        private SinglyLinkedNode<T>? _tail;

        //public auto-implemented property
        public int Count { get; private set; }

        /// <summary>
        /// Adds a value to the back of the queue. O(1)
        /// </summary>
        /// <param name="value">The value to add</param>
        public void Enqueue(T value)
        {
            SinglyLinkedNode<T> node = new SinglyLinkedNode<T>(value);

            if (_tail == null)
            {
                _head = node;
            }
            else
            {
                _tail.Next = node;
            }

            _tail = node;
            Count++;
        }

        /// <summary>
        /// Removes the value at the front of the queue. O(1)
        /// </summary>
        /// <returns>The value that was at the front</returns>
        public T Dequeue()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The queue is empty.");
            }

            T value = _head.Value;
            _head = _head.Next;

            //if the queue is now empty, there is no tail either
            if (_head == null)
            {
                _tail = null;
            }

            Count--;
            return value;
        }

        /// <summary>
        /// Looks at the value at the front without removing it. O(1)
        /// </summary>
        /// <returns>The value at the front</returns>
        public T Peek()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("The queue is empty.");
            }

            return _head.Value;
        }

        /// <summary>
        /// Creates a string representation of the queue, front first
        /// </summary>
        /// <returns>The values from front to back</returns>
        public override string ToString()
        {
            List<string> parts = new List<string>();
            for (SinglyLinkedNode<T>? current = _head; current != null; current = current.Next)
            {
                parts.Add($"{current.Value}");
            }

            return $"front [{string.Join(", ", parts)}] back";
        }
    }
}
