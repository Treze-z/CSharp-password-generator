using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PasswordGenerator.Core
{
    public class PasswordGeneratorService
    {
        public string GeneratePassword (int parametro, bool includeLowercase, bool includeUppercase, bool includeNumbers, bool includeSpecialCharacters)
        {
            string caracteres = "";
            if (includeLowercase)
            {
                caracteres += "abcdefghjklmnpqrstuvwxyzç";
            }
            if (includeUppercase)
            {
                caracteres += "ABCDEFGHJKLMNPQRSTUVWXYZÇ";
            }
            if (includeNumbers)
            {
                caracteres += "0123456789";
            }
            if (includeSpecialCharacters)
            {
                caracteres += "!@#$%&*_";
            }
            if (caracteres == "")
            {
                throw new ArgumentException("Please check at least one box to generate your PS.");
            }
            StringBuilder senha = new StringBuilder();
            for (int i = 0; i < parametro; i++)
            {
                int indice = RandomNumberGenerator.GetInt32(caracteres.Length);
                senha.Append(caracteres[indice]);
            }
            return senha.ToString();
        }
    }
}
