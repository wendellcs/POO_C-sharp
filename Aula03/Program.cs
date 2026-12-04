namespace Aula03;

public class Program
{
    public static void Main()
    {
        // Arrays vs Collections

        // Ambos armazenam sequencia de valores do mesmo tipo, mas com comportamentos e custos diferentes.

        // -> Array tem o tamanho fixo na criação. Listas são dinâmicas.
        // -> Nas listas, posso manipular itens com os métodos: Add, Remove, Insert, Clear, Count, Contains, Find, etc.


        // Arrays 

        // Declaração de array
        // Em C# é necessário dizer o tipo do array.

        string[] fruits = { "Abacaxi", "Banana", "Uva", "Pêra", "Caju", "Manga" };

        // Declaração sem incializar
        // Quando inicio sem valores definidos, preciso dizer o tamanho do array.
        int[] numbers = new int[3];
        // Para atribuir os valores:
        numbers[0] = 10;
        numbers[1] = 20;
        numbers[2] = 30;

        // ForEach

        // Sintaxe foreach no C#, de resto é igual a qualquer outra linguagem.
        foreach (string fruit in fruits)
        {
            Console.Write(fruit + " - ");
        }

        // Collections ( listas )

        // Declaração com inicialização de valores
        List<string> productsInCart = new List<string>() { "RTX 5080TI", "Ryzen 9", "SSD 1TB", "RAM DDR5 32GB"};

        productsInCart.Add("Monitor OLED 240hz");

        productsInCart.Remove("Ryzen 9"); // Remove só a primeira ocorrência do item.

        Console.WriteLine(productsInCart.Count);

        // Declarar uma lista sem valor inicial
        List<int> numbersList = new List<int>();
    }
}