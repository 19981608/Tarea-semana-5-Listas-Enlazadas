using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> precios = new List<int> { 50, 75, 46, 22, 80, 65, 8 };

        int menor = precios[0];
        int mayor = precios[0];

        foreach (int precio in precios)
        {
            if (precio < menor)
            {
                menor = precio;
            }

            if (precio > mayor)
            {
                mayor = precio;
            }
        }

        Console.WriteLine("Lista de precios:");
        foreach (int precio in precios)
        {
            Console.Write(precio + " ");
        }

        Console.WriteLine("\n\nEl menor precio es: " + menor);
        Console.WriteLine("El mayor precio es: " + mayor);
    }
}
