// Nome / Endereço do projeto
namespace Aula01;

public class Program
{
    public static void Main()
    {
        // Tipos de variáveis

        string myName = "Nome";
        char letter = 'A';

        // Tipos numéricos

        int age = 20;
        double price = 20.00;
        float price2 = 50.00f;

        // Booleano 

        bool isTrue = false;

        // Criar variáveis com o 'var' faz com que seja atribuido um tipo dependendo do conteúdo da variável, após a criação, o tipo não pode mais ser alterado
        var name = "João"; // Posso mudar o valor, mas não o tipo.

        dynamic surname = "Silva"; // Posso alterar o tipo e o valor.

        const string word = "fish"; // Não pode ter nem o valor, nem o tipo alterado.
    }
} 