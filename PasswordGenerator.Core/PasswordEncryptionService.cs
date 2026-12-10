using System;
using System.Text;
using System.Security.Cryptography;

// cuida da criptografia e descriptografia das senhas com AES-GCM

namespace PasswordGenerator.Core
{
    public class PasswordEncryptionService
    {
        public byte[] GenerateDataKey()
        {
            return RandomNumberGenerator.GetBytes(32);
        }

        public byte[] GenerateNonce()
        {
            return RandomNumberGenerator.GetBytes(12);
        }

        public EncryptedData EncryptPassword(byte[] dataKey, string password)
        {
            byte[] passwordConverted = Encoding.UTF8.GetBytes(password);
            byte[] newNonce = GenerateNonce();
            byte[] cipherByte = new byte[passwordConverted.Length];
            byte[] tagByte = new byte[16];
            using AesGcm aesgcm = new AesGcm(dataKey, 16);
            aesgcm.Encrypt(newNonce, passwordConverted, cipherByte, tagByte);
            return new EncryptedData(cipherByte, newNonce, tagByte);
        }

        public string DecryptPassword(byte[] dataKey, EncryptedData encryptedData)
        {
            byte[] decryptArray = new byte[encryptedData.Ciphertext.Length];
            using AesGcm aesgcm = new AesGcm(dataKey, 16);
            aesgcm.Decrypt(encryptedData.Nonce, encryptedData.Ciphertext, encryptedData.Tag, decryptArray);
            return Encoding.UTF8.GetString(decryptArray);
        }

    }

}
