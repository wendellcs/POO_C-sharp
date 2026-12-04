namespace Cart;

public class Product
{
    private long Id { get; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public Product (string name, decimal price)
    {
        Id = Convert.ToInt32(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000);
        Name = name;
        Price = price;
    }

    public long GetProductId()
    {
        return Id;
    }
}
