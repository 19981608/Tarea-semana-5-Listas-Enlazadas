using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Ingrese una palabra (o escriba 'salir' para terminar): ");
            string palabra = Console.ReadLine();

            if (palabra.ToLower() == "salir")
            {
                break;
            }

            int a = 0, e = 0, i = 0, o = 0, u = 0;

            foreach (char letra in palabra.ToLower())
            {
                switch (letra)
                {
                    case 'a': a++; break;
                    case 'e': e++; break;
                    case 'i': i++; break;
                    case 'o': o++; break;
                    case 'u': u++; break;
                }
            }

            Console.WriteLine($"a: {a}");
            Console.WriteLine($"e: {e}");
            Console.WriteLine($"i: {i}");
            Console.WriteLine($"o: {o}");
            Console.WriteLine($"u: {u}");
            Console.WriteLine(); // línea en blanco
        }
    }
}



