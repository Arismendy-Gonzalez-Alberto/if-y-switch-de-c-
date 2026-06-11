using System;

class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Ingrese un número: ");
        numero = int.Parse(Console.ReadLine());

        if (numero % 2 == 0)
            Console.WriteLine("Número Par");
        else
            Console.WriteLine("Número Impar");
    }
}