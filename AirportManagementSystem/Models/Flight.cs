using AirportManagementSystem.Enums;

namespace AirportManagementSystem.Models;

internal class Flight
{
    public Guid Id { get; private set; }
    public string FlightNumber { get; private set; } = string.Empty;
    public string Airline { get; private set; }
    LocationEnum Location { get; } 
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }

    public Flight(string flightNumber, string airline, LocationEnum location, DateTime departureTime, DateTime arrivalTime)
    {
        Id = Guid.NewGuid();
        Airline = airline;
        FlightNumber = flightNumber;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        Location = location;
    }
}

