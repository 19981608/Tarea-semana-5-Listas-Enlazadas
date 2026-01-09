using System;

class Program
{
    static void Main()
    {
        string opcion;

        do
        {
            Console.Write("Ingrese una palabra: ");
            string palabra = Console.ReadLine() ?? "";

            palabra = palabra.ToLower();

            char[] letras = palabra.ToCharArray();
            Array.Reverse(letras);
            string palabraInvertida = new string(letras);

            if (palabra == palabraInvertida)
            {
                Console.WriteLine("La palabra es un palíndromo.");
            }
            else
            {
                Console.WriteLine("La palabra NO es un palíndromo.");
            }

            Console.Write("\n¿Desea ingresar otra palabra? (S/N): ");
            opcion = (Console.ReadLine() ?? "").ToUpper();

            Console.WriteLine();

        } while (opcion == "S");
    }
}
