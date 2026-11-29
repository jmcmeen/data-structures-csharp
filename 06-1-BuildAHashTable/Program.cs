using LabUtils;

namespace _06_1_BuildAHashTable
{
    /// <summary>
    /// A program to demonstrate hash tables built from scratch (see LabUtils/HashTable)
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //Dictionary<TKey, TValue> and HashSet<T>, used in the other chapter 06 examples,
            //are hash tables. A hash table finds a key in about the same time however many
            //keys it holds. The trick: a hash function turns the key into a number, and that
            //number says which slot (bucket) of an array the key lives in.

            /*------------------hash codes and buckets-------------------*/
            //Every .NET object has GetHashCode. Equal keys always get the same hash code.
            //(String hash codes change every time the program runs, so your numbers will differ)
            string[] fruits = { "apple", "banana", "cherry", "date", "elderberry", "fig" };
            Console.WriteLine("key          hash code     bucket (of 8)");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"{fruit,-12} {fruit.GetHashCode(),12}  {ChainedHashTable<string, int>.BucketFor(fruit, 8),5}");
            }
            Console.WriteLine();

            //With more keys than buckets, some keys must share a bucket. That's a collision,
            //and every hash table needs a plan for it. Here are the two classic plans.

            /*------------------chaining-------------------*/
            //Each bucket keeps a list of the pairs that landed in it
            ChainedHashTable<string, int> calories = new ChainedHashTable<string, int>(4);
            calories.Put("apple", 95);
            calories.Put("banana", 105);
            calories.Put("cherry", 50);
            Console.WriteLine($"chained: {calories.Count} pairs in {calories.BucketCount} buckets, load factor {calories.LoadFactor:F2}");
            Console.WriteLine($"bucket sizes: {string.Join(" ", calories.BucketSizes())}");

            //Adding a fourth pair would push the load factor past 0.75, so the table doubles
            //its buckets and moves every pair to its new bucket
            calories.Put("date", 20);
            Console.WriteLine($"after one more Put: {calories.BucketCount} buckets, load factor {calories.LoadFactor:F2}");
            Console.WriteLine($"bucket sizes: {string.Join(" ", calories.BucketSizes())}");

            //Put with a key that's already there replaces its value
            calories.Put("apple", 80);
            if (calories.TryGet("apple", out int appleCalories))
            {
                Console.WriteLine($"apple: {appleCalories} calories");
            }

            Console.WriteLine($"Remove(\"banana\"): {calories.Remove("banana")}, TryGet(\"banana\"): {calories.TryGet("banana", out _)}\n");

            /*------------------linear probing-------------------*/
            //Every slot holds one pair. If a key's slot is taken, it tries the next one along.
            //Small int keys are easy to follow: an int's hash code is the int itself,
            //so in 8 slots, 3 goes to slot 3, and 11 (11 % 8 = 3) also wants slot 3
            ProbingHashTable<int, string> rooms = new ProbingHashTable<int, string>(8);
            rooms.Put(3, "Ada");
            rooms.Put(11, "Grace"); //slot 3 is taken, so it probes to slot 4
            rooms.Put(4, "Alan");   //slot 4 is taken now, so it probes to slot 5
            Console.WriteLine($"probing slots: [{string.Join(" ", rooms.Slots())}], extra probes: {rooms.Probes}");

            //Removing leaves a marker (x). If slot 3 just became empty, a search for 11
            //would stop there and never find Grace in slot 4
            rooms.Remove(3);
            Console.WriteLine($"after Remove(3):  [{string.Join(" ", rooms.Slots())}]");
            Console.WriteLine($"TryGet(11) still works: {rooms.TryGet(11, out string? guest)} ({guest})\n");

            /*------------------why it's worth it-------------------*/
            //Finding a value in a list means checking items one by one. A hash table goes
            //straight to the right bucket
            const int ITEMS = 20_000;
            List<int> list = new List<int>();
            ChainedHashTable<int, int> table = new ChainedHashTable<int, int>();
            for (int i = 0; i < ITEMS; i++)
            {
                list.Add(i);
                table.Put(i, i);
            }

            System.Diagnostics.Stopwatch timer = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < ITEMS; i++)
            {
                list.Contains(i);
            }
            Console.WriteLine($"{ITEMS} lookups in a List<int>: {timer.ElapsedMilliseconds} ms");

            timer.Restart();
            for (int i = 0; i < ITEMS; i++)
            {
                table.TryGet(i, out _);
            }
            Console.WriteLine($"{ITEMS} lookups in our hash table: {timer.ElapsedMilliseconds} ms");
        }
    }
}