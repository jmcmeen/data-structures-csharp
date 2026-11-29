using LabUtils;

namespace _05_1_BuildAStackAndQueue
{
    /// <summary>
    /// A program to demonstrate stacks and queues built from scratch (see LabUtils/StackQueue)
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //A stack is last in, first out (LIFO): like a stack of plates, you take the one
            //you put down last. A queue is first in, first out (FIFO): like a line at a store,
            //the first to arrive is the first served. The other chapter 05 examples use .NET's
            //Stack<T> and Queue<T>. Here we build each one two ways: on an array, and from
            //linked nodes (the SinglyLinkedNode from 04-2-BuildALinkedList).

            /*------------------array stack-------------------*/
            ArrayStack<string> plates = new ArrayStack<string>(2);
            plates.Push("red plate");
            plates.Push("green plate");
            Console.WriteLine($"Capacity: {plates.Capacity}");
            plates.Push("blue plate"); //the array was full, so it doubles to 4
            Console.WriteLine($"ArrayStack: {plates}, Capacity: {plates.Capacity}");
            Console.WriteLine($"Peek: {plates.Peek()}");
            Console.WriteLine($"Pop: {plates.Pop()}");
            Console.WriteLine($"after Pop: {plates}, Count: {plates.Count}\n");

            /*------------------linked stack-------------------*/
            //A stack is perfect for undoing: the last thing done is the first undone
            LinkedStack<string> undo = new LinkedStack<string>();
            undo.Push("type 'Hello'");
            undo.Push("make it bold");
            undo.Push("type ' World'");
            Console.WriteLine($"LinkedStack: {undo}");
            while (undo.Count > 0)
            {
                Console.WriteLine($"  undo: {undo.Pop()}");
            }
            Console.WriteLine();

            //A classic stack problem: are the brackets in an expression balanced?
            foreach (string expression in new[] { "(a + b) * [c - d]", "{[(])}", "((x)", ")(" })
            {
                Console.WriteLine($"\"{expression}\" balanced? {IsBalanced(expression)}");
            }
            Console.WriteLine();

            /*------------------array queue-------------------*/
            //ToString shows the queue in order; Slots shows the array as it is really stored,
            //so we can watch the front move forward and the back wrap around
            ArrayQueue<int> tickets = new ArrayQueue<int>(4);
            tickets.Enqueue(1);
            tickets.Enqueue(2);
            tickets.Enqueue(3);
            Console.WriteLine($"ArrayQueue: {tickets}");
            Console.WriteLine($"  slots: {tickets.Slots()}");
            Console.WriteLine($"Dequeue: {tickets.Dequeue()}, Dequeue: {tickets.Dequeue()}");
            Console.WriteLine($"  slots: {tickets.Slots()}");
            tickets.Enqueue(4);
            tickets.Enqueue(5); //this one wraps around into the slot ticket 1 left
            tickets.Enqueue(6);
            Console.WriteLine($"after wrapping around: {tickets}, Count: {tickets.Count}");
            Console.WriteLine($"  slots: {tickets.Slots()}\n");

            /*------------------linked queue-------------------*/
            LinkedQueue<string> line = new LinkedQueue<string>();
            line.Enqueue("Ada");
            line.Enqueue("Grace");
            line.Enqueue("Alan");
            Console.WriteLine($"LinkedQueue: {line}");
            while (line.Count > 0)
            {
                Console.WriteLine($"  now serving {line.Dequeue()}");
            }

            //Popping or dequeuing when there's nothing there is an error
            try
            {
                line.Dequeue();
            }
            catch (InvalidOperationException e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        /// <summary>
        /// Checks that every opening bracket has a matching closing bracket, in the right order.
        /// Each opening bracket is pushed; each closing bracket must match the one on top.
        /// </summary>
        /// <param name="expression">The text to check</param>
        /// <returns>True if the brackets are balanced</returns>
        static bool IsBalanced(string expression)
        {
            LinkedStack<char> open = new LinkedStack<char>();

            foreach (char c in expression)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    open.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (open.Count == 0)
                    {
                        return false;
                    }

                    char expected = c == ')' ? '(' : c == ']' ? '[' : '{';
                    if (open.Pop() != expected)
                    {
                        return false;
                    }
                }
            }

            //anything left on the stack was never closed
            return open.Count == 0;
        }
    }
}