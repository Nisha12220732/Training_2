using System;

class Program
{
    static void SwapRef(ref int a, ref int b)
    {
        int t = a;
        a = b;
        b = t;
    }

    static void SwapOut(int a, int b, out int x, out int y)
    {
        x = b;
        y = a;
    }

    static void Main()
    {
        int a = 10, b = 20;

        // Using ref
        SwapRef(ref a, ref b);
        Console.WriteLine("Ref Swap: a = " + a + ", b = " + b);

        // Using out
        SwapOut(a, b, out a, out b);
        Console.WriteLine("Out Swap: a = " + a + ", b = " + b);
    }
}
