namespace AirportManagementSystem.Models;

internal class Airport
{
    public Guid AirportId { get; private set; }
    public List<Person> AdminList = new List<Person>();
    public List<string> Locations { get; private set; } = new List<string>() { "Minas Gerais", "Amazonas", "Bahia", "Paraná", "Goiás", "Ceará", "Pará", "Santa Catarina", "Rio de Janeiro", "São Paulo" };
    public List<Flight> Flights { get; private set; } = new List<Flight>();
    private static readonly Random random = new Random();

    public Airport()
    {
        AirportId = Guid.NewGuid();

        Person fixedAdmin = new Person("Peter");
        bool wasAdminCreated = fixedAdmin.SetAsAdmin("peter-dc", "exemplo", AirportId);

        if (wasAdminCreated)
        {
            AdminList.Add(fixedAdmin);
        }
    }

    public void GenerateFlight(string airline, string flightNumber, string location, DateTime departureTime, DateTime arrivalTime)
    {
        Flight Flight = new Flight(flightNumber, airline, location, departureTime, arrivalTime);
        Flights.Add(Flight);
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
    public bool ValidateLocalAdmin(string username, string token)
    {
        if (username.IsWhiteSpace() || token.IsWhiteSpace())
        {
            throw new ArgumentException("Informações inválidas");
        }

        foreach (Person admin in AdminList)
        {
            // Em casos de vários aeroportos diferentes, também validaria se ele é admin aqui.
            if (admin.Username == username && admin.AdminToken == token && admin.AirportAdminToken == AirportId)
            {
                return true;
            }
        }

        return false;
    }

    public void DeleteFlight(Guid id)
    {
        List<Flight> flights = Flights.FindAll(flight => flight.Id != id);
        Flights = flights;
    }
}
