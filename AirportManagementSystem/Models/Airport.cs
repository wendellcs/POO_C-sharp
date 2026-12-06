using AirportManagementSystem.Enums;
using System.Reflection.Metadata;

namespace AirportManagementSystem.Models;

internal class Airport
{
    public List<Flight> Flights { get; private set; } = new List<Flight>(); 
    private static readonly Random random = new Random();

    public Airport()
    {
       

    }

    private static void GenerateFlight()
    {
        (DateTime departureTime, DateTime arrivalTime) = GenerateFlightTime();
        (string airline, string flightNumber) = GenerateFlightInfo();

        LocationEnum[] locations = Enum.GetValues<LocationEnum>();
        LocationEnum location = locations[random.Next(0, locations.Length)];

        Flight Flight = new Flight(flightNumber, airline , location, departureTime, arrivalTime);
    }

    private static (string airline, string flightNumber) GenerateFlightInfo()
    {
        AirlineEnum[] airlines = Enum.GetValues<AirlineEnum>();
        AirlineEnum airline = airlines[random.Next(0, airlines.Length)];

        string prefix = airline.ToString().Substring(0, 3).ToUpper();
        string flightNumber = $"{prefix}-";

        for (int i = 0; i < 5; i++)
        {
            flightNumber += random.Next(0, 10).ToString();
        }

        return (airline.ToString(), flightNumber);
    }

    public static (DateTime departureTime, DateTime arrivalTime) GenerateFlightTime()
    {
        DateTime startDate = DateTime.Now;

        DateTime departureTime = startDate.Date.AddDays(random.Next(1, 31)).AddHours(random.Next(0, 24)).AddMinutes(random.Next(0, 60));
        DateTime arrivalTime = departureTime.AddHours(random.Next(2, 7));

        return (departureTime, arrivalTime);
    }
}
