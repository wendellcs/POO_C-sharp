// namespace -> Endereço do projeto / nome do projeto
namespace Aula01;

// Tudo precisa estar dentro de classes

// Sintaxe básica do C#
public class Program
{
    public static void Main()
    {
        // Variáveis de string
        string myName = "João";
        char letter = 'A';

        // Variáveis numéricas
        int number = 20;
        float moneyFloat = 100.40f;
        double money = 50.20;

        // Tipo numérico; Alta precisão.
        decimal m = 19.90m;
        
        // Booleano
        bool isTrue = false;

        // Constantes
        const string cpf = "123.456.789-10";

        // A própria linguagem atribui o tipo àquela variável. Não pode ter seu tipo alterado após sua criação.
        var variable = "Name";

        // Variável dinâmica, pode ter seu tipo alterado após usa criação.
        dynamic variable2 = 20;  
    }
}
