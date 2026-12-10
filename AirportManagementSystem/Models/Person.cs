namespace AirportManagementSystem.Models;

internal class Person
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Ticket? OwnedTickect { get; private set; }
    public bool IsAdmin { get; private set; } = false;
    public string Username { get; private set; } = string.Empty;
    public string AdminToken { get; private set; } = string.Empty;
    public Guid AirportAdminToken { get; private set; }

    public Person(string name)
    {
        // strin.IsNullOrWhiteSpace() -> Verifica se a string é null, está vazia "" e se tem apenas espaços "   ".
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("O nome do passageiro é obrigatório");
            throw new ArgumentException("O nome do passageiro é obrigatório");
        }

        // Guid.NewGuid() -> Cria um Id único. Globally Unique Identifier ( GUID ).
        Id = Guid.NewGuid();
        Name = name;
    }

    public void UpdateTicketStatus(Ticket ticket)
    {
        OwnedTickect = ticket;
    }

    public bool SetAsAdmin(string username, string token, Guid airportAdminToken)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(airportAdminToken.ToString()))
        {
            Console.WriteLine("Username ou token não informado.");
            throw new ArgumentException("Username ou token não informado.");
        }

        Username = username;
        AdminToken = token;
        AirportAdminToken = airportAdminToken;
        IsAdmin = true;

        return true;
    }
}
