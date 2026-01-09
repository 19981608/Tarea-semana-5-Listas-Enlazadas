using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Ingrese números separados por comas (o escriba SALIR para terminar):");
            string? entrada = Console.ReadLine();

            if (entrada == null || entrada.ToUpper() == "SALIR")
            {
                Console.WriteLine("Programa finalizado.");
                break;
            }

            List<double> numeros = entrada
                .Split(',')
                .Select(n => double.Parse(n.Trim()))
                .ToList();

            double media = numeros.Average();

            double sumaCuadrados = numeros
                .Select(n => Math.Pow(n - media, 2))
                .Sum();

            double desviacion = Math.Sqrt(sumaCuadrados / numeros.Count);

            Console.WriteLine($"Media: {media:F2}");
            Console.WriteLine($"Desviación típica: {desviacion:F2}");
            Console.WriteLine("----------------------------------");
        }
    }
}
