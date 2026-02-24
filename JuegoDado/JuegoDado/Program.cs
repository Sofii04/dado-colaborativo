using System;
namespace JuegoDado
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("JUEGO DE DADOS");
            Console.WriteLine("Presione ENTER para lanzar el dado.");
            // (Integrante 2)
            Console.ReadKey();
            Random rnd = new Random();
            int resultado = rnd.Next(1, 7);
            Console.WriteLine($"Resultado del dado: {resultado}");
            // (Integrante 3)
            // (Integrante 4)
            Console.WriteLine("Fin del turno.");
        }
    }
}