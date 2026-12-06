using AirportManagementSystem.Enums;
using AirportManagementSystem.Models;

namespace AirportManagementSystem;

public class Program
{
    public static void Main()
    {
        bool rodando = true;
        Airport Airport = new Airport();

        Airport.GenerateFlightTime();

        //while (rodando)
        //{
        //    Console.WriteLine("=============================== Aeroporto ===============================");
        //    Console.WriteLine("-----> Selecione a opção desejada <-----");
        //    Console.WriteLine("-----> 1 - Ver lista de voos.");
        //    Console.WriteLine("-----> 2 - Comprar passagem.");


        //    int option = Convert.ToInt32(Console.ReadLine());

        //    switch (option)
        //    {
        //        case 1:
        //            break;
        //        case 2:
        //            Console.Clear();
        //            Console.WriteLine("=============================== Garanta sua passagem ===============================");
        //            Console.WriteLine("-----> Preencha as informações abaixo. <-----");
        //            Console.WriteLine("-----> Digite seu nome: ");
        //            string? name = Console.ReadLine();

        //            if (name.IsWhiteSpace())
        //            {
        //                Console.WriteLine("Insira seu nome para continuar.");
        //                throw new ArgumentException("Insira seu nome para continuar.");
        //            }
        //            Console.WriteLine("-----> Selecione uma das opções de destinos. <-----");

        //            Console.WriteLine("-----> 1 - São Paulo.");
        //            Console.WriteLine("-----> 2 - Rio de Janeiro.");
        //            Console.WriteLine("-----> 3 - Brasilia.");
        //            Console.WriteLine("-----> 4 - Minas Gerais.");
        //            Console.WriteLine("-----> 5 - Amazonas.");

        //            int placeNumber = Convert.ToInt32(Console.ReadLine());




        //            break;
        //        default:
        //            break;
        //    }
        //}
    }
}