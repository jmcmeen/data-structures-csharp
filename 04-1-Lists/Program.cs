namespace _04_1_Lists
{
    /// <summary>
    /// A program to demonstrate List and LinkedList
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //An array has a fixed size. A List<T> grows and shrinks as you add and remove
            //elements. Inside, it keeps an array, and when that array is full it copies
            //everything into a new one twice the size. An empty List starts with no room at
            //all; the first Add makes room for 4, and it doubles from there.

            /*------------------List<T> basics-------------------*/
            List<string> fruits = new List<string>();
            fruits.Add("apple");
            fruits.Add("banana");
            fruits.Add("cherry");
            PrintList("after Add", fruits);

            //Insert puts an element at an index and shifts the rest to the right
            fruits.Insert(1, "blueberry");
            PrintList("after Insert(1, \"blueberry\")", fruits);

            //Remove takes out the first matching element and shifts the rest to the left
            fruits.Remove("banana");
            PrintList("after Remove(\"banana\")", fruits);

            //RemoveAt removes by index
            fruits.RemoveAt(0);
            PrintList("after RemoveAt(0)", fruits);

            //Lists are indexed just like arrays
            fruits[0] = "blackberry";
            PrintList("after fruits[0] = \"blackberry\"", fruits);

            //Searching
            Console.WriteLine($"Contains(\"cherry\"): {fruits.Contains("cherry")}");
            Console.WriteLine($"IndexOf(\"cherry\"): {fruits.IndexOf("cherry")}");
            Console.WriteLine($"IndexOf(\"kiwi\"): {fruits.IndexOf("kiwi")} (not found)\n");

            //Sorting
            fruits.AddRange(new[] { "mango", "date", "apricot" });
            fruits.Sort();
            PrintList("after AddRange and Sort", fruits);

            /*------------------Count and Capacity-------------------*/
            //Count is how many elements the list holds. Capacity is how many fit in the
            //array inside before it has to grow
            List<int> numbers = new List<int>();
            int lastCapacity = -1;

            for (int i = 0; i < 100; i++)
            {
                numbers.Add(i);

                if (numbers.Capacity != lastCapacity)
                {
                    Console.WriteLine($"Count = {numbers.Count,3}, Capacity = {numbers.Capacity,3}");
                    lastCapacity = numbers.Capacity;
                }
            }
            Console.WriteLine();

            /*------------------LinkedList<T>-------------------*/
            //A LinkedList<T> stores each element in its own node, which points to the next
            //and previous nodes. Adding or removing at either end, or next to a node you
            //already have, is fast because nothing has to shift. But there is no index:
            //to reach the 500th element you have to walk past the first 499.
            LinkedList<string> playlist = new LinkedList<string>();
            playlist.AddLast("Song B");
            playlist.AddLast("Song C");
            playlist.AddFirst("Song A");
            PrintList("playlist", playlist);

            //Find returns the node holding a value. Find itself walks the list from the start,
            //but once you have the node, AddAfter is instant: nothing has to shift
            LinkedListNode<string>? node = playlist.Find("Song B");
            if (node != null)
            {
                playlist.AddAfter(node, "Song B (remix)");
            }
            PrintList("after AddAfter", playlist);

            playlist.RemoveFirst();
            PrintList("after RemoveFirst", playlist);

            //Walk the list backwards by following the Previous links
            Console.Write("backwards: ");
            for (LinkedListNode<string>? current = playlist.Last; current != null; current = current.Previous)
            {
                Console.Write($"{current.Value}  ");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Prints a label and every element of a collection on one line
        /// </summary>
        /// <param name="label">What to print before the elements</param>
        /// <param name="items">The elements to print</param>
        static void PrintList(string label, IEnumerable<string> items)
        {
            Console.WriteLine($"{label}: {string.Join(", ", items)}");
        }
    }
}