using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace GeradorSenhas
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Password Generator");

            while (true)
            {

                int tamanho;

                while (true) // adicionado um loop para validar o input e repetir a solicitação até receber um valor válido
                {
                    Console.Write("\nPlease enter the desired password length: ");

                    if (!int.TryParse(Console.ReadLine(), out tamanho) || tamanho < 10 || tamanho > 64)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Please enter a valid number.\n(Password length must be between 10 and 64 characters.)");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        continue;
                    }
                    break;
                }
                string caracteres = "abcdefghjklmnpqrstuvwxyzçABCDEFGHJKLMNPQRSTUVWXYZLÇ0123456789!@#$%&*_";
                Random gerador = new Random();
                StringBuilder senha = new StringBuilder();
                for (int i = 0; i < tamanho; i++)
                {
                    int indice = gerador.Next(caracteres.Length);
                    senha.Append(caracteres[indice]);
                }

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"\nPassword: {senha}\n");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("\nWould you like to generate another password? (Y/N)\n");

                ConsoleKey answer = Console.ReadKey(intercept: true).Key; // lê a tecla pressionada pelo usuário sem exibir na tela
                while (answer != ConsoleKey.Y && answer != ConsoleKey.N) // adiciona uma validação para aceitar apenas 'Y' ou 'N'
                {
                   Console.ForegroundColor = ConsoleColor.Red;
                   Console.WriteLine("\nInvalid option. Please enter 'Y' or 'N'.");
                   answer = Console.ReadKey(intercept: true).Key;
                }
                  if (answer == ConsoleKey.Y)
                  {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    continue;
                  }
                  else if (answer == ConsoleKey.N)
                  {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("\nThank you for using the Password Generator!");
                    Thread.Sleep(3000);
                    break;
                  }
            } 
        }
    }
}
 