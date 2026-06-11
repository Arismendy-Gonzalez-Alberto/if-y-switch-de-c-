using System;

class Program
{
    static void Main()
    {
        double n1, n2;
        char operador;

        Console.Write("Primer número: ");
        n1 = double.Parse(Console.ReadLine());

        Console.Write("Segundo número: ");
        n2 = double.Parse(Console.ReadLine());

        Console.Write("Operación (+,-,*,/): ");
        operador = char.Parse(Console.ReadLine());

        switch (operador)
        {
            case '+':
                Console.WriteLine("Resultado: " + (n1 + n2));
                break;

            case '-':
                Console.WriteLine("Resultado: " + (n1 - n2));
                break;

            case '*':
                Console.WriteLine("Resultado: " + (n1 * n2));
                break;

            case '/':
                if (n2 != 0)
                    Console.WriteLine("Resultado: " + (n1 / n2));
                else
                    Console.WriteLine("No se puede dividir entre cero.");
                break;

            default:
                Console.WriteLine("Operación inválida.");
                break;
        }
    }
}