using System.Collections;

namespace LabUtils
{
    /// <summary>
    /// One node of a SinglyLinkedList: a value and a link to the next node
    /// </summary>
    /// <typeparam name="T">The type of value the node holds</typeparam>
    public class SinglyLinkedNode<T>
    {
        //public auto-implemented properties
        public T Value { get; set; }
        public SinglyLinkedNode<T>? Next { get; set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="value">The value to hold</param>
        public SinglyLinkedNode(T value)
        {
            Value = value;
        }
    }

    /// <summary>
    /// A singly linked list built from scratch. Each node knows only the node after it,
    /// so the list can be walked forwards but not backwards.
    /// </summary>
    /// <typeparam name="T">The type of value the list holds</typeparam>
    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        //the first and last nodes. Keeping Tail lets us add to the end without walking the list
        public SinglyLinkedNode<T>? Head { get; private set; }
        public SinglyLinkedNode<T>? Tail { get; private set; }
        public int Count { get; private set; }

        /// <summary>
        /// Adds a value to the front of the list. O(1)
        /// </summary>
        /// <param name="value">The value to add</param>
        public void AddFirst(T value)
        {
            SinglyLinkedNode<T> node = new SinglyLinkedNode<T>(value);
            node.Next = Head;
            Head = node;

            //if the list was empty, the new node is also the last one
            Tail ??= node;
            Count++;
        }

        /// <summary>
        /// Adds a value to the end of the list. O(1), thanks to Tail
        /// </summary>
        /// <param name="value">The value to add</param>
        public void AddLast(T value)
        {
            SinglyLinkedNode<T> node = new SinglyLinkedNode<T>(value);

            if (Tail == null)
            {
                Head = node;
            }
            else
            {
                Tail.Next = node;
            }

            Tail = node;
            Count++;
        }

        /// <summary>
        /// Inserts a value at an index, shifting nothing: only links change. O(n) to find the spot
        /// </summary>
        /// <param name="index">Where the new value should end up</param>
        /// <param name="value">The value to insert</param>
        public void Insert(int index, T value)
        {
            if (index < 0 || index > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (index == 0)
            {
                AddFirst(value);
                return;
            }

            if (index == Count)
            {
                AddLast(value);
                return;
            }

            //walk to the node just before the spot
            SinglyLinkedNode<T> previous = Head!;
            for (int i = 0; i < index - 1; i++)
            {
                previous = previous.Next!;
            }

            SinglyLinkedNode<T> node = new SinglyLinkedNode<T>(value);
            node.Next = previous.Next;
            previous.Next = node;
            Count++;
        }

        /// <summary>
        /// Removes the first node holding a value. O(n) to find it
        /// </summary>
        /// <param name="value">The value to remove</param>
        /// <returns>True if a node was removed</returns>
        public bool Remove(T value)
        {
            SinglyLinkedNode<T>? previous = null;
            SinglyLinkedNode<T>? current = Head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                {
                    //unlink current by making the node before it skip over it
                    if (previous == null)
                    {
                        Head = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }

                    //if we removed the last node, the one before it is the new last node
                    if (current == Tail)
                    {
                        Tail = previous;
                    }

                    Count--;
                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        /// <summary>
        /// Checks whether the list holds a value. O(n)
        /// </summary>
        /// <param name="value">The value to look for</param>
        /// <returns>True if the value is in the list</returns>
        public bool Contains(T value)
        {
            foreach (T item in this)
            {
                if (EqualityComparer<T>.Default.Equals(item, value))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the value at an index by walking from the head. O(n): unlike an array,
        /// a linked list has no way to jump straight to an index
        /// </summary>
        /// <param name="index">The index to read</param>
        /// <returns>The value at that index</returns>
        public T Get(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            SinglyLinkedNode<T> current = Head!;
            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current.Value;
        }

        /// <summary>
        /// Reverses the list in place by turning every Next link around. O(n)
        /// </summary>
        public void Reverse()
        {
            SinglyLinkedNode<T>? previous = null;
            SinglyLinkedNode<T>? current = Head;
            Tail = Head;

            while (current != null)
            {
                SinglyLinkedNode<T>? next = current.Next;
                current.Next = previous;
                previous = current;
                current = next;
            }

            Head = previous;
        }

        /// <summary>
        /// Walks the list from head to tail, so foreach works on it
        /// </summary>
        /// <returns>An enumerator over the values</returns>
        public IEnumerator<T> GetEnumerator()
        {
            SinglyLinkedNode<T>? current = Head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        /// <summary>
        /// The non-generic version of GetEnumerator, required by IEnumerable
        /// </summary>
        /// <returns>An enumerator over the values</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Creates a string representation of the list, showing the links
        /// </summary>
        /// <returns>The values joined by arrows</returns>
        public override string ToString()
        {
            if (Count == 0)
            {
                return "null";
            }

            return string.Join(" -> ", this) + " -> null";
        }
    }
}
