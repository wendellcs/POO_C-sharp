using AirportManagementSystem.Enums;

namespace AirportManagementSystem.Models;

internal class Airport
{
    public List<string> Locations { get; private set; } = new List<string>();
    public List<Flight> Flights { get; private set; } = new List<Flight>(); 
    private static readonly Random random = new Random();

    public void GenerateFlight(string airline, string flightNumber, string location, DateTime departureTime, DateTime arrivalTime)
    {
        Flight Flight = new Flight(flightNumber, airline , location, departureTime, arrivalTime);
    }

    public string GenerateFlightNumber(string airline)
    {
        string prefix = airline.ToString().Substring(0, 3).ToUpper();
        string flightNumber = $"{prefix}-";

        for (int i = 0; i < 5; i++)
        {
            flightNumber += random.Next(0, 10).ToString();
        }

        return flightNumber;
    }

    public (DateTime departureTime, DateTime arrivalTime) GenerateFlightTime()
    {
        DateTime startDate = DateTime.Now;

        DateTime departureTime = startDate.Date.AddDays(random.Next(1, 31)).AddHours(random.Next(0, 24)).AddMinutes(random.Next(0, 60));
        DateTime arrivalTime = departureTime.AddHours(random.Next(2, 7));

        return (departureTime, arrivalTime);
    }
}
