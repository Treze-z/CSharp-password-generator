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
            Console.WriteLine("Gerador de senhas");

            Console.Write("\nDigite o tamanho da senha desejada: ");
            if (!int.TryParse(Console.ReadLine(), out int tamanho) || tamanho <= 0) // o que esse TryParse com o ! e os pipes fazem? 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ta loco digita direito");
                return;  // o que esse return faz? 
            }

            string caracteres = "abcdefghjklmnpqrstuvwxyzçABCDEFGHJKLMNPQRSTUVWXYZLÇ0123456789!@#$%&*_";
            Random gerador = new Random();
            StringBuilder senha= new StringBuilder();
            for (int i = 0; i < tamanho; i++)
            {
                int indice = gerador.Next(caracteres.Length);
                senha.Append(caracteres[indice]); // o que esse append faz?
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\nSenha gerada: {senha}\n");
            Console.WriteLine("\nPressione ESC para sair.\n");

            while (Console.ReadKey(intercept: true).Key != ConsoleKey.Escape) // condição para fechar o programa somente com o ESC
            { 
                    
            }
        }
    }
}
