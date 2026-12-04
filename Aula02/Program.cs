using System.Reflection.Metadata;

namespace Aula02;

public class Program
{
    public static async Task Main()
    {
        bool rodando = true;

        while (rodando)
        {
            Console.WriteLine("--------- MENU ---------");
            Console.WriteLine("-> Selecione uma das opções abaixo: <-");
            Console.WriteLine("-> 1 - Cadastro de usuário");
            Console.WriteLine("-> 2 - Calculadora");
            Console.WriteLine("-> 3 - Contagem até X");

            Console.WriteLine("-> 8 - Limpar terminal");
            Console.WriteLine("-> 9 - Sair");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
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
                    break;

                case 2:
                    // Treinando: Operadores aritméticos
                    Console.WriteLine("--------- CALCULADORA ---------");

                    Console.WriteLine("-> Você verá os resultados das seguintes operações: +, -, *, / e % <-");

                    Console.WriteLine("-> Primeiro valor <-");
                    int firstNumber = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("-> Primeiro valor <-");
                    int secondNumber = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine(firstNumber + secondNumber);
                    Console.WriteLine(firstNumber - secondNumber);
                    Console.WriteLine(firstNumber * secondNumber);

                    if (secondNumber != 0)
                    {
                        Console.WriteLine(firstNumber / secondNumber);
                        Console.WriteLine(firstNumber % secondNumber);
                    }
                    else
                    {
                        Console.WriteLine("-> Não posso dividir por 0 <-");
                    }

                    Console.WriteLine("-> Limpando console... <-");

                    // Adiciona um delay de 4 segundos.
                    await Task.Delay(4000);
                    // Limpa o console
                    Console.Clear();

                    break;

                case 3:
                    Console.WriteLine("--------- CONTAGEM ATÉ X ---------");

                    Console.WriteLine("-> Selecione o tipo de contagem <-");
                    Console.WriteLine("-> 1 - Decrescente ");
                    Console.WriteLine("-> 2 - Crescente ");

                    int type = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("-> Agora digite o valor inicial <-");
                    int x = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("-> Agora digite o valor final <-");
                    int y = Convert.ToInt32(Console.ReadLine());

                    if (type == 1)
                    {
                        for (int i = x; i >= y; i--)
                        {
                            Console.Write(i + " - ");
                        }
                    } else if (type == 2)
                    {
                        for (int i = x; i <= y; i++)
                        {
                            Console.Write(i + " - ");
                        }
                    } else
                    {
                        Console.WriteLine("-> Valor inválido <-");
                    }

                    break;

                case 8:
                    Console.WriteLine("-> Limpando o terminal... <-");
                    await Task.Delay(2000);
                    Console.Clear();
                    break;
                case 9:
                    Console.WriteLine("-> Saindo... <-");
                    rodando = false;
                    break;

                default:
                    Console.WriteLine("-> Selecione uma opção existente <- ");
                    break;

            }
        }
    }
}