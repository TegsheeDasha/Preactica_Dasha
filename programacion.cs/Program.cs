internal class Program
{
    static void Main(string[] args)
    {
        // ejersocio 1

        /*int trafficLight = 1;

        if (trafficLight == 3)
        {
            Console.WriteLine("Green");
        }
        else if (trafficLight == 1)
        {
            Console.WriteLine("El color és groc (yellow)");
        }
        else if (trafficLight == 2)
        {
            Console.WriteLine("Yellow");
        }
        else
        {
            Console.WriteLine("Valor no vàlid");
        }*/


        // ejersocio 2

        /*int hora;

        System.Console.WriteLine("Que hora és?");
        hora = Convert.ToInt32(Console.ReadLine());
        
            if (hora < 11) {
            Console.WriteLine("Manana");
        } 
        else if ((hora < 19) && (hora > 12))
        {
            Console.WriteLine("Tarde");
        }
        else
        {
            Console.WriteLine("Noche");
        }*/


        // ejersocio 3
        
        Console.WriteLine("Introdueix la teva temperatura corporal en °C:");
        double temperatura = Convert.ToDouble(Console.ReadLine());

        if (temperatura < 36)
        {
            Console.WriteLine("Temperatura baixa");
        }
        else if (temperatura <= 37.5)
        {
            Console.WriteLine("Temperatura normal");
        }
        else
        {
            Console.WriteLine("Temperatura alta");
        }
    }
}

