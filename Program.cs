using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab4SP optimized benchmark running...");

        Stopwatch sw = Stopwatch.StartNew();
        long result = 0;
        for (int i = 0; i < 40; i++)
        {
            result += FibonacciIterative(i);
        }
        sw.Stop();

        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");
    }

    static long FibonacciIterative(int n)
    {
        if (n <= 1) return n;
        long prev = 0, curr = 1;
        for (int i = 2; i <= n; i++)
        {
            long next = prev + curr;
            prev = curr;
            curr = next;
        }
        return curr;
    }
}

