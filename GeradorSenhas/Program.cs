using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeradorSenhas
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Password Generator");

            int tamanho;

            while (true) // adicionado um loop para validar o input e retornar caso não seja válido
            {
                Console.Write("\nPlease enter the desired password length: ");

                if (!int.TryParse(Console.ReadLine(), out tamanho) || tamanho < 10)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please enter a valid number. Minimum length: 10 characters.");
                    continue;
                }
            break;
            }
            string caracteres = "abcdefghjklmnpqrstuvwxyzçABCDEFGHJKLMNPQRSTUVWXYZLÇ0123456789!@#$%&*_";
            Random gerador = new Random();
            StringBuilder senha= new StringBuilder();
            for (int i = 0; i < tamanho; i++)
            {
                int indice = gerador.Next(caracteres.Length);
                senha.Append(caracteres[indice]); 
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\nPassword: {senha}\n");
            Console.WriteLine("\nPress ESC to exit.\n");

            while (Console.ReadKey(intercept: true).Key != ConsoleKey.Escape) // condição para fechar o programa somente com o ESC
            { 
                    
            }
        }
    }
}
 