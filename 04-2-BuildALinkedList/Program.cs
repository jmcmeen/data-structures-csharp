using LabUtils;

namespace _04_2_BuildALinkedList
{
    /// <summary>
    /// A program to demonstrate linked lists built from scratch (see LabUtils/LinkedList)
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //In 04-1-Lists we used .NET's LinkedList<T>. Here we use our own, so we can see
            //how it works inside. A linked list is a chain of nodes: each node holds a value
            //and a link (a reference) to the next node. The list only has to remember the
            //first node (the head); everything else is reached by following the links.

            /*------------------singly linked list-------------------*/
            SinglyLinkedList<string> list = new SinglyLinkedList<string>();
            list.AddLast("B");
            list.AddLast("C");
            list.AddFirst("A");
            Console.WriteLine($"after AddLast B, AddLast C, AddFirst A: {list}");

            //Insert walks to the spot, then changes two links. Nothing is shifted
            list.Insert(2, "B2");
            Console.WriteLine($"after Insert(2, \"B2\"): {list}");

            list.Remove("A");
            Console.WriteLine($"after Remove(\"A\"): {list}");

            //There is no index inside a linked list: Get(2) has to walk past the first two nodes
            Console.WriteLine($"Get(2): {list.Get(2)}, Count: {list.Count}, Contains(\"C\"): {list.Contains("C")}");

            //Reversing only turns the links around; no values move
            list.Reverse();
            Console.WriteLine($"after Reverse(): {list}");

            //Because SinglyLinkedList implements IEnumerable<T>, foreach works on it
            Console.Write("foreach: ");
            foreach (string s in list)
            {
                Console.Write($"{s} ");
            }
            Console.WriteLine("\n");

            /*------------------doubly linked list-------------------*/
            //Each node also links back to the node before it. That costs one more reference
            //per node, but it lets us walk backwards, and remove a node without first
            //searching for the node in front of it.
            DoublyLinkedList<int> numbers = new DoublyLinkedList<int>();
            for (int i = 1; i <= 5; i++)
            {
                numbers.AddLast(i * 10);
            }
            Console.WriteLine($"numbers: {numbers}");

            DoublyLinkedNode<int>? thirty = numbers.Find(30);
            if (thirty != null)
            {
                //Once we have the node, adding next to it or removing it is O(1)
                numbers.AddAfter(thirty, 35);
                Console.WriteLine($"after AddAfter(30, 35): {numbers}");

                numbers.Remove(thirty);
                Console.WriteLine($"after removing the 30 node: {numbers}");

                //The removed node no longer belongs to the list, so using it again is an error
                try
                {
                    numbers.Remove(thirty);
                }
                catch (InvalidOperationException e)
                {
                    Console.WriteLine($"removing it again: {e.Message}");
                }
            }

            Console.WriteLine($"backwards: {string.Join(", ", numbers.Backwards())}\n");

            /*------------------why not always use a List<T>?-------------------*/
            //Adding to the front of a List<T> shifts every element over by one. Adding to the
            //front of a linked list changes two links, however long the list is.
            //But reading by index is the other way round: List<T> jumps straight there,
            //while the linked list has to walk. (Times vary by machine; run it a few times)
            const int ITEMS = 50_000;
            System.Diagnostics.Stopwatch timer = System.Diagnostics.Stopwatch.StartNew();
            List<int> arrayList = new List<int>();
            for (int i = 0; i < ITEMS; i++)
            {
                arrayList.Insert(0, i);
            }
            Console.WriteLine($"{ITEMS} inserts at the front of a List<T>: {timer.ElapsedMilliseconds} ms");

            timer.Restart();
            SinglyLinkedList<int> linked = new SinglyLinkedList<int>();
            for (int i = 0; i < ITEMS; i++)
            {
                linked.AddFirst(i);
            }
            Console.WriteLine($"{ITEMS} inserts at the front of our linked list: {timer.ElapsedMilliseconds} ms");
        }
    }
}