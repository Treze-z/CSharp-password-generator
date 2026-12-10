using System.Security.Cryptography;
using System.Text;
using TopSecret.Cryptography;

namespace PasswordGenerator.Core
{
    public class KeyDerivationService
    {
        public byte[] GenerateSalt() // gera um salt aleatório de 16 bytes
        {
            return RandomNumberGenerator.GetBytes(16);
        }
        public byte[] DeriveKey(string masterPassword, byte[] salt) // deriva uma chave de proteção de 32 bytes usando Argon2id
        {
            byte[] masterConverter = Encoding.UTF8.GetBytes(masterPassword);
            using Argon2id argon2 = new Argon2id(masterConverter);
            argon2.Salt = salt;
            argon2.MemorySize = 19456;
            argon2.Iterations = 3;
            argon2.DegreeOfParallelism = 1;
            return argon2.GetBytes(32);
        }

    }


}
