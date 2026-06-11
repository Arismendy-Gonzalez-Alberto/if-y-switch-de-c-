using System;

class Program
{
    static void Main()
    {
        int opcion;

        Console.WriteLine("1. Café");
        Console.WriteLine("2. Té");
        Console.WriteLine("3. Chocolate");
        Console.WriteLine("4. Capuchino");

        Console.Write("Seleccione una opción: ");
        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.WriteLine("Precio: RD$75");
                break;

            case 2:
                Console.WriteLine("Precio: RD$60");
                break;

            case 3:
                Console.WriteLine("Precio: RD$80");
                break;

            case 4:
                Console.WriteLine("Precio: RD$100");
                break;

            default:
                Console.WriteLine("Opción no disponible.");
                break;
        }
    }
}