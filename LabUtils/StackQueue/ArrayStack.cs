namespace LabUtils
{
    /// <summary>
    /// A stack built on an array. The top of the stack is the last used slot, so Push and
    /// Pop only touch the end of the array and nothing has to shift.
    /// </summary>
    /// <typeparam name="T">The type of value the stack holds</typeparam>
    public class ArrayStack<T>
    {
        private T[] _items;

        //public auto-implemented property
        public int Count { get; private set; }

        /// <summary>
        /// How many items fit in the array right now
        /// </summary>
        public int Capacity => _items.Length;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="capacity">How many items fit before the array has to grow</param>
        public ArrayStack(int capacity = 4)
        {
            _items = new T[Math.Max(1, capacity)];
        }

        /// <summary>
        /// Puts a value on top of the stack. Amortized O(1): usually one step, and when the
        /// array is full it is copied into one twice as big (O(n)), which happens rarely enough
        /// that the average stays constant
        /// </summary>
        /// <param name="value">The value to push</param>
        public void Push(T value)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }

            _items[Count] = value;
            Count++;
        }

        /// <summary>
        /// Takes the value off the top of the stack. O(1)
        /// </summary>
        /// <returns>The value that was on top</returns>
        public T Pop()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("The stack is empty.");
            }

            Count--;
            T value = _items[Count];

            //clear the slot so the array doesn't keep the object alive
            _items[Count] = default!;
            return value;
        }

        /// <summary>
        /// Looks at the value on top without removing it. O(1)
        /// </summary>
        /// <returns>The value on top</returns>
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("The stack is empty.");
            }

            return _items[Count - 1];
        }

        /// <summary>
        /// Creates a string representation of the stack, top first
        /// </summary>
        /// <returns>The values from top to bottom</returns>
        public override string ToString()
        {
            List<string> parts = new List<string>();
            for (int i = Count - 1; i >= 0; i--)
            {
                parts.Add($"{_items[i]}");
            }

            return $"top [{string.Join(", ", parts)}] bottom";
        }
    }
}
