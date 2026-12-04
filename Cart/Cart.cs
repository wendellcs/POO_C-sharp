namespace Cart;

public class Cart
{
    public List<Product> CartItems { get; private set; } = new ();

    public void AddProductToCart(Product product)
    {
        CartItems.Add(product);
        Console.WriteLine($"-> O produto {product.Name} foi adicionado ao carrinho! <-");
    }

    public void RemoveProductFromCart(long id)
    {
        Product? removedProduct = CartItems.Find(product => product.GetProductId() == id); // Poderia usar 'var' no lugar do '?'.

        if (removedProduct is not null)
        {
            CartItems.Remove(removedProduct);
            Console.WriteLine($"-> {removedProduct.Name} foi removido com sucesso! <-");
        }
    }
}
