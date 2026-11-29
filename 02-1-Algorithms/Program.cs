namespace _02_1_Algorithms
{
    /// <summary>
    /// A program to demonstrate algorithms and how their running time grows (Big O)
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //An algorithm is a list of steps that solves a problem. Two algorithms can
            //solve the same problem but take very different numbers of steps. Big O
            //notation describes how the number of steps grows as the input grows.

            /*------------------O(1): constant time-------------------*/
            //Getting an element by its index takes one step, however big the array is
            int[] small = CreateSortedArray(10);
            int[] large = CreateSortedArray(1_000_000);
            Console.WriteLine($"small[5] = {small[5]}, large[500000] = {large[500000]} (1 step each)\n");

            /*------------------O(n): linear time-------------------*/
            //Linear search checks each element in turn. In the worst case it looks at all n of them
            Console.WriteLine("Linear search, looking for the last element:");
            foreach (int size in new[] { 10, 1_000, 1_000_000 })
            {
                int[] numbers = CreateSortedArray(size);
                int steps;
                int index = LinearSearch(numbers, numbers[^1], out steps);
                Console.WriteLine($"  n = {size,9}: found at index {index,7} in {steps,9} steps");
            }
            Console.WriteLine();

            /*------------------O(log n): logarithmic time-------------------*/
            //Binary search only works on sorted data. Each step halves the part of the
            //array left to search, so a million elements need only about 20 steps
            Console.WriteLine("Binary search, looking for the last element:");
            foreach (int size in new[] { 10, 1_000, 1_000_000 })
            {
                int[] numbers = CreateSortedArray(size);
                int steps;
                int index = BinarySearch(numbers, numbers[^1], out steps);
                Console.WriteLine($"  n = {size,9}: found at index {index,7} in {steps,9} steps");
            }
            Console.WriteLine();

            /*------------------O(n^2): quadratic time-------------------*/
            //Comparing every element with every other element takes n * (n - 1) / 2 steps,
            //which is about n * n / 2. That is still O(n^2), because Big O ignores constant
            //factors like the 1/2: what matters is that 10 times the input takes about
            //100 times as many steps.
            //(Our arrays happen to be sorted, where checking neighbors would be enough.
            //Comparing every pair is the way to check data that isn't sorted.)
            Console.WriteLine("Checking for duplicates by comparing every pair:");
            foreach (int size in new[] { 10, 100, 1_000 })
            {
                int[] numbers = CreateSortedArray(size);
                int steps;
                bool duplicates = HasDuplicates(numbers, out steps);
                Console.WriteLine($"  n = {size,9}: duplicates = {duplicates,-5} in {steps,9} steps");
            }
        }

        /// <summary>
        /// Creates an array of even numbers in ascending order: 0, 2, 4, ...
        /// </summary>
        /// <param name="size">How many elements the array holds</param>
        /// <returns>The sorted array</returns>
        static int[] CreateSortedArray(int size)
        {
            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                numbers[i] = i * 2;
            }

            return numbers;
        }

        /// <summary>
        /// Searches an array one element at a time. O(n)
        /// </summary>
        /// <param name="numbers">The array to search</param>
        /// <param name="target">The value to look for</param>
        /// <param name="steps">How many elements were checked</param>
        /// <returns>The index of target, or -1 if it isn't there</returns>
        static int LinearSearch(int[] numbers, int target, out int steps)
        {
            steps = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                steps++;
                if (numbers[i] == target)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Searches a sorted array by repeatedly halving it. O(log n)
        /// </summary>
        /// <param name="numbers">The sorted array to search</param>
        /// <param name="target">The value to look for</param>
        /// <param name="steps">How many elements were checked</param>
        /// <returns>The index of target, or -1 if it isn't there</returns>
        static int BinarySearch(int[] numbers, int target, out int steps)
        {
            steps = 0;
            int low = 0;
            int high = numbers.Length - 1;

            while (low <= high)
            {
                steps++;
                int middle = low + (high - low) / 2;

                if (numbers[middle] == target)
                {
                    return middle;
                }
                else if (numbers[middle] < target)
                {
                    //the target must be in the upper half
                    low = middle + 1;
                }
                else
                {
                    //the target must be in the lower half
                    high = middle - 1;
                }
            }

            return -1;
        }

        /// <summary>
        /// Checks whether any value appears twice by comparing every pair. O(n^2)
        /// </summary>
        /// <param name="numbers">The array to check</param>
        /// <param name="steps">How many comparisons were made</param>
        /// <returns>True if some value appears more than once</returns>
        static bool HasDuplicates(int[] numbers, out int steps)
        {
            steps = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    steps++;
                    if (numbers[i] == numbers[j])
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}