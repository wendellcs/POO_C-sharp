namespace Aula04;

// Importando packages

using System.IO;

public class Program
{
    public static void Main()
    {
        // Files 

        // Criando um arquivo
        string content = "Hello, World!";
        System.IO.File.WriteAllText("file.txt", content); // O System.IO pode ser ocultado deixando apenas o método File.WriteAllText();

        Console.WriteLine("Arquivo criado com sucesso!");

        // AppendAllText() -> Adiciona conteúdo no final do arquivo.
        // Dá pra criar vários tipos de arquivo. Ex.: .doc, .pdf, .txt, etc.

        // Ler arquivos

        //string fileContent = File.ReadAllText("caminho do arquivo");
    }
}