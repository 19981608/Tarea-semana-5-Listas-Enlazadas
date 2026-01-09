using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> vector1 = new List<int> { 1, 2, 3 };
        List<int> vector2 = new List<int> { -1, 0, 2 };

        int productoEscalar = 0;

        for (int i = 0; i < vector1.Count; i++)
        {
            productoEscalar += vector1[i] * vector2[i];
        }

        Console.WriteLine("Vector 1: (" + string.Join(", ", vector1) + ")");
        Console.WriteLine("Vector 2: (" + string.Join(", ", vector2) + ")");
        Console.WriteLine("El producto escalar es: " + productoEscalar);
    }
}
