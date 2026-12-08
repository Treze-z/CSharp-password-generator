using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PasswordGenerator.Core
{
    public class PasswordGeneratorService
    {
        public string GeneratePassword (int parametro)
        {
            string caracteres = "abcdefghjklmnpqrstuvwxyzçABCDEFGHJKLMNPQRSTUVWXYZLÇ0123456789!@#$%&*_";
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
