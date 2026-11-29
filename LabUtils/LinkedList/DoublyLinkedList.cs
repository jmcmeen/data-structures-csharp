using System.Collections;

namespace LabUtils
{
    /// <summary>
    /// One node of a DoublyLinkedList: a value and links to the nodes before and after it
    /// </summary>
    /// <typeparam name="T">The type of value the node holds</typeparam>
    public class DoublyLinkedNode<T>
    {
        //public auto-implemented properties
        public T Value { get; set; }
        public DoublyLinkedNode<T>? Next { get; set; }
        public DoublyLinkedNode<T>? Previous { get; set; }

        //the list this node is in, or null once it has been removed. The list checks it, so
        //a node from another list (or one already removed) can't corrupt its links
        public DoublyLinkedList<T>? List { get; internal set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="value">The value to hold</param>
        public DoublyLinkedNode(T value)
        {
            Value = value;
        }
    }

    /// <summary>
    /// A doubly linked list built from scratch. Each node knows the node before it as well
    /// as the one after it, so the list can be walked both ways, and a node can be removed
    /// without searching for the node before it.
    /// </summary>
    /// <typeparam name="T">The type of value the list holds</typeparam>
    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        //Head and Tail, so we can add at either end in O(1)
        public DoublyLinkedNode<T>? Head { get; private set; }
        public DoublyLinkedNode<T>? Tail { get; private set; }
        public int Count { get; private set; }

        /// <summary>
        /// Adds a value to the front of the list. O(1)
        /// </summary>
        /// <param name="value">The value to add</param>
        /// <returns>The new node</returns>
        public DoublyLinkedNode<T> AddFirst(T value)
        {
            DoublyLinkedNode<T> node = new DoublyLinkedNode<T>(value) { List = this };

            if (Head == null)
            {
                Head = Tail = node;
            }
            else
            {
                node.Next = Head;
                Head.Previous = node;
                Head = node;
            }

            Count++;
            return node;
        }

        /// <summary>
        /// Adds a value to the end of the list. O(1)
        /// </summary>
        /// <param name="value">The value to add</param>
        /// <returns>The new node</returns>
        public DoublyLinkedNode<T> AddLast(T value)
        {
            DoublyLinkedNode<T> node = new DoublyLinkedNode<T>(value) { List = this };

            if (Tail == null)
            {
                Head = Tail = node;
            }
            else
            {
                node.Previous = Tail;
                Tail.Next = node;
                Tail = node;
            }

            Count++;
            return node;
        }

        /// <summary>
        /// Adds a value right after a node we already have. O(1): four links change
        /// </summary>
        /// <param name="node">The node to add after</param>
        /// <param name="value">The value to add</param>
        /// <returns>The new node</returns>
        public DoublyLinkedNode<T> AddAfter(DoublyLinkedNode<T> node, T value)
        {
            CheckOwner(node);

            if (node == Tail)
            {
                return AddLast(value);
            }

            DoublyLinkedNode<T> newNode = new DoublyLinkedNode<T>(value) { List = this };
            newNode.Previous = node;
            newNode.Next = node.Next;
            node.Next!.Previous = newNode;
            node.Next = newNode;
            Count++;
            return newNode;
        }

        /// <summary>
        /// Finds the first node holding a value. O(n)
        /// </summary>
        /// <param name="value">The value to look for</param>
        /// <returns>The node, or null if the value isn't there</returns>
        public DoublyLinkedNode<T>? Find(T value)
        {
            for (DoublyLinkedNode<T>? current = Head; current != null; current = current.Next)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                {
                    return current;
                }
            }

            return null;
        }

        /// <summary>
        /// Removes a node we already have. O(1): its neighbors are linked to each other
        /// </summary>
        /// <param name="node">The node to remove</param>
        public void Remove(DoublyLinkedNode<T> node)
        {
            CheckOwner(node);

            if (node.Previous == null)
            {
                Head = node.Next;
            }
            else
            {
                node.Previous.Next = node.Next;
            }

            if (node.Next == null)
            {
                Tail = node.Previous;
            }
            else
            {
                node.Next.Previous = node.Previous;
            }

            //clear the removed node's links so it can't be used to reach the list any more.
            //(So if you remove nodes while walking the list, save node.Next before calling Remove)
            node.Next = null;
            node.Previous = null;
            node.List = null;
            Count--;
        }

        /// <summary>
        /// Throws if a node isn't in this list: it belongs to another list, or was removed
        /// </summary>
        /// <param name="node">The node to check</param>
        private void CheckOwner(DoublyLinkedNode<T> node)
        {
            if (node.List != this)
            {
                throw new InvalidOperationException("The node is not in this list.");
            }
        }

        /// <summary>
        /// Walks the list from tail to head by following the Previous links
        /// </summary>
        /// <returns>The values, last to first</returns>
        public IEnumerable<T> Backwards()
        {
            for (DoublyLinkedNode<T>? current = Tail; current != null; current = current.Previous)
            {
                yield return current.Value;
            }
        }

        /// <summary>
        /// Walks the list from head to tail, so foreach works on it
        /// </summary>
        /// <returns>An enumerator over the values</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (DoublyLinkedNode<T>? current = Head; current != null; current = current.Next)
            {
                yield return current.Value;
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
        /// Creates a string representation of the list, showing links both ways
        /// </summary>
        /// <returns>The values joined by double arrows</returns>
        public override string ToString()
        {
            if (Count == 0)
            {
                return "empty";
            }

            return "null <- " + string.Join(" <-> ", this) + " -> null";
        }
    }
}
