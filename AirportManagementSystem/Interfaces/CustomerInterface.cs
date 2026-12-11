using AirportManagementSystem.Models;

namespace AirportManagementSystem.Interfaces;

internal class CustomerInterface
{
    private readonly Airport airport;
    private Person CurrentUser;
    public CustomerInterface(Airport airport)
    {
        this.airport = airport;
    }

    public void ShowMenu()
    {
        Console.WriteLine($"====== Seja bem-vindo, {CurrentUser.Name} ======");
        Console.WriteLine("1 - Ver voos");
        Console.WriteLine("2 - Comprar passagem");

        Console.WriteLine("0 - Sair");
        int option = Convert.ToInt32(Console.ReadLine());

        switch (option) 
        {
            case 1:
                Console.Clear();
                Console.WriteLine($"====== Voos disponíveis ======");
                ListFlights();
                Console.WriteLine("-----> Aperte qualquer tecla para continuar.");

                Console.ReadLine();
                ShowMenu();
                break;
            case 2:
                break;
            case 0:
                break;
            default:
                Console.WriteLine("-----> Selecione uma opção válida.");
                throw new ArgumentException("Entrada inválida.");
        }
    }

    public bool CreatePerson(string name)
    {
        if (name.IsWhiteSpace())
        {
            throw new ArgumentException("Insira um nome válido.");
        }

        Person newPerson = new Person(name);
        CurrentUser = newPerson;

        return true;
    }

    public void ListFlights()
    {
        List<Flight> flights = airport.Flights;
        if (flights.Count() > 0)
        {
            for (int i = 0; i < flights.Count(); i++)
            {
                Console.WriteLine($"{i} - {flights[i]}");
            }
        } else
        {
            Console.WriteLine("-----> Nenhum voo disponível.");
        }
    }



    //           
    //                
    //    
    //            } else
    //            {
    //                Console.WriteLine("-----> Insira seu nome de usuário! <------");
    //                Task.Delay(2500);
    //                Console.Clear();
    //                continue;
    //            }

    //            Task.Delay(2500);
    //Console.Clear();

    //Console.WriteLine($"=============================== Bem-vindo(a) ao Aeroporto, {currentUser.Name}! ===============================");
    //Console.WriteLine("-----> Selecione a opção desejada <-----");
    //Console.WriteLine("-----> 1 - Ver lista de voos.");
    //Console.WriteLine("-----> 2 - Criar voo.");


    //int option = Convert.ToInt32(Console.ReadLine());

    //switch (option)
    //{
    //    case 1:
    //        break;
    //    case 2:
    //        //Console.Clear();
    //        //Console.WriteLine("=============================== Garanta sua passagem ===============================");
    //        //Console.WriteLine("-----> Selecione uma das opções de destinos. <-----");

    //        //LocationEnum[] locations = Enum.GetValues<LocationEnum>();

    //        //for (int i = 0; i < locations.Length; i++)
    //        //{
    //        //    Console.WriteLine($"-----> {i + 1} - {locations[i]}.");
    //        //}

    //        //int placeNumber = Convert.ToInt32(Console.ReadLine());

    //        //Airport.GenerateFlight(locations[placeNumber - 1]);

    //        //Console.WriteLine();



    //        break;
    //    default:
    //        break;
    //}
}
