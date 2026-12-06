namespace AirportManagementSystem.Models;

internal class Passenger
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Ticket? OwnedTickect { get; private set; }

    public Passenger(string name)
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
}
