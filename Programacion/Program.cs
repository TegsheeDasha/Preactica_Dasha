using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World! ");

        int numeroUsariO;

        System.Console.WriteLine("Dame un numero");
        numeroUsariO = Convert.ToInt32(Console.ReadLine());

        if (numeroUsariO < 20)
        {
            System.Console.WriteLine("El numero es menor que 20");
        }
        System.Console.WriteLine("fin del programa");
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        int numeroUsariO;

        Console.WriteLine("Dame un numero:");
        numeroUsariO = Convert.ToInt32(Console.ReadLine());

        if (numeroUsariO < 20)
        {
            Console.WriteLine("El numero es menor que 20");
        }

        Console.WriteLine("Fin del programa");
    }
}

