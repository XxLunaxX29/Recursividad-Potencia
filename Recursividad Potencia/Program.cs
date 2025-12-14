using System;

class Program
{
    static void Main()
    {
        Console.Write("Base: ");
        int baseNumber = int.Parse(Console.ReadLine());

        Console.Write("Exponent: ");
        int exponent = int.Parse(Console.ReadLine());

        Console.WriteLine("Result: " + Power(baseNumber, exponent));
        Console.ReadKey();
    }

    static int Power(int b, int e)
    {
        if (e == 0)    
            return 1;

        return b * Power(b, e - 1); 
    }
}
