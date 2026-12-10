using AirportManagementSystem.Enums;
using AirportManagementSystem.Models;
namespace AirportManagementSystem.Interfaces;

internal class AdminInterface
{
    private readonly Airport airport;

    public AdminInterface(Airport airport)
    {
        this.airport = airport;
    }

    public void ShowMenu()
    {
        Console.WriteLine("====== ADMINISTRATOR ======");
        Console.WriteLine("1 - Criar voo");
        Console.WriteLine("2 - Listar voos");
        Console.WriteLine("3 - Cancelar voo");
        Console.WriteLine("0 - Sair");

        int option = Convert.ToInt32(Console.ReadLine());

        switch (option)
        {
            case 1:
                CreateFlightInterface();
                break;
            case 2:
                ListAllFlights();
                break;
            case 3:
                break;
            case 0:
                Console.WriteLine("-----> Encerrando aplicação <-----");
                break;
        }
    }

    private void CreateFlightInterface()
    {
        if (airport is null) throw new ArgumentNullException("Informação pendente: airport.");

        Console.WriteLine("=============================== Garanta sua passagem ===============================");

        Console.WriteLine("-----> Escolha um dos destinos abaixo. <-----");
        ListLocations();
        int optionLocation = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("-----> Escolha uma das companhias abaixo. <-----");
        ListAirlines();
        int optionAirline = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("-----> Ótimo! Estamos vendo um possível horário para o voo. <-----");
        (DateTime departureTime, DateTime arrivalTime) = airport.GenerateFlightTime();

        Console.WriteLine($"-> Data e horário de partida: {departureTime} - Data e horário de chegada: {arrivalTime}");

        Console.WriteLine("-----> Confirmar criação do voo? <-----");
        Console.WriteLine("-----> 1 - Sim");
        Console.WriteLine("-----> 2 - Não");

        int optionConfirmation = Convert.ToInt32(Console.ReadLine());
        if (optionConfirmation == 1)
        {
            AirlineEnum[] airlines = Enum.GetValues<AirlineEnum>();
            string airline = airlines[optionAirline - 1].ToString();

            List<string> locations = airport.Locations;
            string location = locations[optionLocation - 1];

            string flightNumber = airport.GenerateFlightNumber(airline);

            airport.GenerateFlight(airline, flightNumber,location ,departureTime, arrivalTime);

            Console.WriteLine("-----> Voo criado com sucesso! <-----");
            Console.WriteLine($"-----> Número do voo: {flightNumber}");
            Console.WriteLine("-----> Voltando ao menu... <-----");

            Thread.Sleep(4000);
            Console.Clear();
        } else if (optionConfirmation == 2)
        {
            Console.WriteLine("-----> Cancelando criação de voo... <-----");
            Thread.Sleep(2500);
            Console.Clear();
        } else
        {
            Console.WriteLine("-----> Opção inválida! Reiniciando criação... <-----");
            Task.Delay(2500);
            Console.Clear();
            CreateFlightInterface();
        }
    }

    private void ListAllFlights()
    {
        Console.WriteLine("=============================== Todos os voos ===============================");

    }
    private void CancelFlight()
    {
        Console.WriteLine("=============================== Cancelar voo ===============================");
        // Chama a listAll e baseado na opção, busco pelo nome na lista de voos e apago o certo.
    }

    public bool VerifyAdmin()
    {
        Console.WriteLine("-----> Nome de usuário: ");
        string? username = Console.ReadLine();
        Console.WriteLine("-----> Token de acesso: ");
        string? token = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(token))
        {
            Console.WriteLine($"-----> Olá, {username}! <------");
            Console.WriteLine("-----> Aguarde enquanto validamos suas informações <-----");

            bool ValidatedAdmin = airport.ValidateLocalAdmin(username, token);

            if (ValidatedAdmin)
            {
                return true;
            }

            return false;
        }
        else
        {
            throw new ArgumentException("-----> Insira todos os dados <-----");
        }
    }

    private void ListLocations()
    {
        List<string> locations = airport.Locations;
        for (int i = 0; i < locations.Count(); i++)
        {
            Console.WriteLine($"{i + 1} - {locations[i]}");
        }
    }

    private void ListAirlines()
    {
        AirlineEnum[] airlines = Enum.GetValues<AirlineEnum>();

        for (int i = 0; i < airlines.Count(); i++)
        {
            Console.WriteLine($"{i + 1} - {airlines[i]}");
        }
    }

}