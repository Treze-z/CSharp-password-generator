// agrupa os 3 resultados feitos pelo aes-gcm: ciphertext, nonce e tag de autenticação

namespace PasswordGenerator.Core
{
    public class EncryptedData
    {
        public byte[] Ciphertext // armazena senha criptografada
        {
            get;
        }
        public byte[] Nonce // armazena o nonce utilizado
        {
            get;
        }
        public byte[] Tag // armazena a tag de autenticação
        {
            get;
        }

        public EncryptedData(byte[] ciphertext, byte[] nonce, byte[] tag)
        {
            Ciphertext = ciphertext;
            Nonce = nonce;
            Tag = tag;
        }

    }
}
