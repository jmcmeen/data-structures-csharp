namespace LabUtils
{
    /// <summary>
    /// A stack built from linked nodes. The top of the stack is the head of the chain,
    /// so Push and Pop only change the first link and never need to grow an array.
    /// </summary>
    /// <typeparam name="T">The type of value the stack holds</typeparam>
    public class LinkedStack<T>
    {
        private SinglyLinkedNode<T>? _top;

        //public auto-implemented property
        public int Count { get; private set; }

        /// <summary>
        /// Puts a value on top of the stack. O(1)
        /// </summary>
        /// <param name="value">The value to push</param>
        public void Push(T value)
        {
            SinglyLinkedNode<T> node = new SinglyLinkedNode<T>(value);
            node.Next = _top;
            _top = node;
            Count++;
        }

        /// <summary>
        /// Takes the value off the top of the stack. O(1)
        /// </summary>
        /// <returns>The value that was on top</returns>
        public T Pop()
        {
            if (_top == null)
            {
                throw new InvalidOperationException("The stack is empty.");
            }

            T value = _top.Value;
            _top = _top.Next;
            Count--;
            return value;
        }

        /// <summary>
        /// Looks at the value on top without removing it. O(1)
        /// </summary>
        /// <returns>The value on top</returns>
        public T Peek()
        {
            if (_top == null)
            {
                throw new InvalidOperationException("The stack is empty.");
            }

            return _top.Value;
        }

        /// <summary>
        /// Creates a string representation of the stack, top first
        /// </summary>
        /// <returns>The values from top to bottom</returns>
        public override string ToString()
        {
            List<string> parts = new List<string>();
            for (SinglyLinkedNode<T>? current = _top; current != null; current = current.Next)
            {
                parts.Add($"{current.Value}");
            }

            return $"top [{string.Join(", ", parts)}] bottom";
        }
    }
}
