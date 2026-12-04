namespace Cart;

public class Program
{
    public static void Main()
    {
        List<Product> products = new List<Product>();
        Cart myCart = new Cart();
        bool isSystemRunning = true;

        while (isSystemRunning)
        {
            Console.WriteLine("\n------------ CARRINHO DE COMPRAS ------------");

            Console.WriteLine("-> O que deseja fazer? <-");
            Console.WriteLine("-> 1 - Ver carrinho");
            Console.WriteLine("-> 2 - Adicionar novo item");
            Console.WriteLine("-> 3 - Remover item");

            Console.WriteLine("-> 9 - Sair");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.Clear();

                    Console.WriteLine("-> Essa é a sua lista atual: <-");

                    if (myCart.CartItems.Count == 0)
                    {
                        Console.WriteLine("-> Seu carrinho está vazio!");
                    } else
                    {
                        ListProducts(myCart);
                    }
                    
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("-> Adicionando novo produto <-");

                    Console.WriteLine("-> Digite o nome do produto <-");
                    string? productName = Console.ReadLine();

                    Console.WriteLine("-> Digite o preço do produto <-");
                    decimal productPrice = Convert.ToDecimal(Console.ReadLine());

                    if (productName is not null)
                    {
                        Product newProduct = new Product(productName, productPrice);

                        myCart.AddProductToCart(newProduct);
                        Console.WriteLine($"-> {newProduct.Name} foi adicionado ao carrinho! <-");
                    }

                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("-> Removendo item <-");
                    Console.WriteLine("-> Itens no carrinho: <-");
                    ListProducts(myCart);

                    Console.WriteLine("-> Insira o digito correspondente ao produto que dejesa remover. <-");
                    int productIndex = Convert.ToInt32(Console.ReadLine());

                    if (productIndex >= 0 && productIndex < myCart.CartItems.Count)
                    {
                        Product? productToBeRemoved = myCart.CartItems[productIndex];

                        if (productToBeRemoved is not null)
                        {
                            myCart.RemoveProductFromCart(productToBeRemoved.GetProductId());
                        } else
                        {
                            Console.WriteLine("-> Produto não encontrado.");
                        }
                    }
                    break;

                case 9:
                    Console.Clear();
                    Console.WriteLine("-> Saindo... <-");
                    isSystemRunning = false;
                    break;

                default:
                    Console.Clear();
                    Console.WriteLine("-> Por favor, selecione uma opção válida. <-");
                    break;
            }
          
        }
    }

    public static void ListProducts(Cart myCart)
    {
        int x = 0;
        foreach (Product product in myCart.CartItems)
        {
            Console.WriteLine($"-> {x} -  {product.Name} | {product.Price}");
            x++;
        }
    }
}