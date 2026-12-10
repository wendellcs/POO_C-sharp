using AirportManagementSystem.Enums;

namespace AirportManagementSystem.Models;

internal class Flight
{
    public Guid Id { get; private set; }
    public string FlightNumber { get; private set; } = string.Empty;
    public string Airline { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }

    public Flight(string flightNumber, string airline, string location, DateTime departureTime, DateTime arrivalTime)
    {
        // Fazer verificações aqui antes de criar o voo

        Id = Guid.NewGuid();
        Airline = airline;
        FlightNumber = flightNumber;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        Location = location;
    }
}

