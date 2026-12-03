using System.Reflection.Metadata;

namespace Aula02;

public class Program
{
    public static async Task Main()
    {
        

        while (true)
        {
            Console.WriteLine("--------- MENU ---------");
            Console.WriteLine("-> Selecione uma das opções abaixo: <-");
            Console.WriteLine("-> 1 - Cadastro de usuário");
            Console.WriteLine("-> 2 - Calculadora");
            Console.WriteLine("-> 9 - Sair");

            int option = Convert.ToInt32(Console.ReadLine());

            if (option == 1)
            {
                // Treinado: Input e Output
                Console.WriteLine("--------- CADASTRO DE USUÁRIO ---------");

                Console.WriteLine("Digite seu nome: ");
                string name = Console.ReadLine();

                Console.WriteLine("---------------------------------------");

                // Convert.ToInt32 converte para inteiro
                Console.WriteLine("Digite sua idade: ");
                int age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Nome do usuário: " + name);
                Console.WriteLine($"Idade do usuário: {age}");

                Console.WriteLine("-> Limpando console... <-");

                // Adiciona um delay de 4 segundos.
                await Task.Delay(4000);
                // Limpa o console
                Console.Clear();
            }
            else if (option == 2) {
                // Treinado: Operadores aritméticos
                Console.WriteLine("--------- CALCULADORA ---------");

            } 
            else if (option == 9)
            {
                Console.WriteLine("-> Saindo... <-");
                break;
            }
            else
            {
                Console.WriteLine("-> Selecione uma opção existente <- ");
            }
        }
    }
}