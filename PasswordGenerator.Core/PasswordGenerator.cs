using System;
using System.Security.Cryptography;
using System.Text;

namespace PasswordGenerator.Core
{
    public class PasswordGeneratorService
    {
        public string GeneratePassword (int parametro, bool includeLowercase, bool includeUppercase, bool includeNumbers, bool includeSpecialCharacters)
        {
            if (parametro < 10 || parametro > 64)
            {
                throw new ArgumentOutOfRangeException(nameof(parametro), "Password length must be between 10 and 64 characters.");
            }
            string uppercase = "";
            string lowercase = "";
            string numbers = "";
            string specialcar = "";
            string caracteres = "";
            if (includeLowercase)
            {
                lowercase = "abcdefghjklmnpqrstuvwxyz";
                caracteres += lowercase;
            }
            if (includeUppercase)
            {
                uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
                caracteres += uppercase;
            }
            if (includeNumbers)
            {
                numbers = "0123456789";
                caracteres += numbers;
            }
            if (includeSpecialCharacters)
            {
                specialcar = "!@#$%&*_";
                caracteres += specialcar;
            }
            if (caracteres == "")
            {
                throw new ArgumentException("Please check at least one box to generate your PS.");
            }
            StringBuilder senha = new StringBuilder();
            if (includeLowercase)
            {
                int indice = RandomNumberGenerator.GetInt32(lowercase.Length);
                senha.Append(lowercase[indice]);
            }
            if (includeUppercase)
            {
                int indice = RandomNumberGenerator.GetInt32(uppercase.Length);
                senha.Append(uppercase[indice]);
            }
            if (includeNumbers)
            {
                int indice = RandomNumberGenerator.GetInt32(numbers.Length);
                senha.Append(numbers[indice]);
            }
            if (includeSpecialCharacters)
            {
                int indice = RandomNumberGenerator.GetInt32(specialcar.Length);
                senha.Append(specialcar[indice]);
            }
            for (int i = senha.Length; i < parametro; i++)
            {
                int indice = RandomNumberGenerator.GetInt32(caracteres.Length);
                senha.Append(caracteres[indice]);
            }
            for (int i = senha.Length - 1; i > 0; i--)
            {
                int randomIndex = RandomNumberGenerator.GetInt32(i + 1);
                char tempCharacter = senha[i];
                senha[i] = senha[randomIndex];
                senha[randomIndex] = tempCharacter;
            }
            return senha.ToString();
        }
    }
}
