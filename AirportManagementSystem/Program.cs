using AirportManagementSystem.Interfaces;
using AirportManagementSystem.Models;

namespace AirportManagementSystem;

// Fazer 2 tipos de interface: Do usuário e a do Admin do aeroporto.
// 2 tipos de acesso: usuários entram apenas com o nome, admins precisam de uma senha ( ter admins fixos em uma lista ).
// Usar Thread.Sleep(2500); no lugar de Task.Delay()
public class Program
{

    public static void Main()
    {
        bool isRunning = true;

        Airport airport = new Airport();

        while (isRunning)
        {
            Console.WriteLine("=============================== Bem-vindo(a) ao gerenciamento do Aeroporto! ===============================");
            Console.WriteLine("-----> Selecione uma das duas opções abaixo <-----");
            Console.WriteLine("--> 1 - Sou cliente.");
            Console.WriteLine("--> 2 - Sou um admin.");
            Console.WriteLine("--> 0 - Sair.");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.WriteLine("-----> Seja bem-vindo! <------");
                    Console.WriteLine("-----> Insira seu nome para continuar: ");
                    string? name = Console.ReadLine();

                    if (!name.IsWhiteSpace())
                    {
                        Console.WriteLine($"-----> Olá, {name}! <------");
                        Console.WriteLine($"-----> Carregando interface... <------");
                        Thread.Sleep(2000);
                    } else
                    {
                        Console.WriteLine("-----> Informação inválida <----- ");
                    }
                    break;

                case 2:
                    Console.WriteLine("-----> Olá, Admin. <----- ");
                    Console.WriteLine("-----> Carregando interface... <----- ");

                    Thread.Sleep(2000);
                    Console.Clear();
                    AdminInterface adminInterface = new AdminInterface(airport);

                    bool validatedAdmin = adminInterface.VerifyAdmin();

                    if (validatedAdmin)
                    {
                        Console.WriteLine("-----> Seja bem-vindo! <-----");
                        Thread.Sleep(2500);
                        Console.Clear();

                        adminInterface.ShowMenu();
                    } else
                    {
                        Console.WriteLine("-----> Dados incorretos! <-----");
                        Thread.Sleep(2500);
                        Console.Clear();
                    }
                    break;
                case 0:
                    Console.WriteLine("-----> Saindo... <------");

                    Thread.Sleep(2500);
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("-----> Essa opção não existe! <------");

                    Thread.Sleep(2500);
                    Console.Clear();
                    continue;
            }


        }
    }
}