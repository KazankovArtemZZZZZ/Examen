using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = 10;

        Console.WriteLine($"До обмена: a = {a}, b = {b}");

        (a, b) = (b, a);

        Console.WriteLine($"После обмена: a = {a}, b = {b}");
    }
}
