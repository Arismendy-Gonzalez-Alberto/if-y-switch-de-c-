using System;

class Program
{
    static void Main()
    {
        char rol;

        Console.Write("Ingrese el rol (A,E,U,L): ");
        rol = char.Parse(Console.ReadLine().ToUpper());

        switch (rol)
        {
            case 'A':
                Console.WriteLine("Administrador");
                break;

            case 'E':
                Console.WriteLine("Editor");
                break;

            case 'U':
                Console.WriteLine("Autor");
                break;

            case 'L':
                Console.WriteLine("Lector");
                break;

            default:
                Console.WriteLine("Invitado");
                break;
        }
    }
}