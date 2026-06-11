using System;

class Program
{
    static void Main()
    {
        double saldo, retiro;

        Console.Write("Saldo disponible: ");
        saldo = double.Parse(Console.ReadLine());

        Console.Write("Monto a retirar: ");
        retiro = double.Parse(Console.ReadLine());

        if (saldo >= retiro)
        {
            saldo -= retiro;
            Console.WriteLine("Retiro exitoso.");
            Console.WriteLine("Nuevo saldo: " + saldo);
        }
        else
        {
            Console.WriteLine("Fondos insuficientes.");
        }
    }
}