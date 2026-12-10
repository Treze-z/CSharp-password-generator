using Microsoft.Data.Sqlite;
using PasswordGenerator.Core;
using System;
using System.Security.Cryptography;
using System.Text;

// tem using sobrando, apagar depois
// SqliteConnection faz conexão com o banco 
// SqliteCommand representa um comando SQL para ser executado
// ExecuteNonQuery() executa comando que altera dados, como insert


namespace GeradorSenhas
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Password Generator");
            PasswordGeneratorService generator = new PasswordGeneratorService();



            string masterPasswordTest = "Teste-Cofre-FM-2026!";
            string passwordToTest = "SenhaTemporaria123";

            DatabaseService database = new DatabaseService();
            PasswordEncryptionService encryptionService = new PasswordEncryptionService();
            KeyDerivationService keyDerivationService = new KeyDerivationService();

            // 1. Gerar uma nova DEK e um Salt
            byte[] originalDEK = encryptionService.GenerateDataKey();
            byte[] salt = keyDerivationService.GenerateSalt();

            // 2. Derivar a chave de proteção
            byte[] protectionKey = keyDerivationService.DeriveKey(
                masterPasswordTest,
                salt
            );

            // 3. Criptografar a DEK
            EncryptedData encryptedDEK = encryptionService.EncryptData(
                protectionKey,
                originalDEK
            );

            // 4. Salvar o novo Vault
            database.SaveVault(
                "Argon2id",
                salt,
                encryptedDEK,
                19456,
                3,
                1
            );

            // 5. Recuperar o Vault do SQLite
            VaultData? loadedVault = database.LoadVault();

            if (loadedVault is null)
            {
                Console.WriteLine("Vault não encontrado.");
            }
            else
            {
                // 6. Derivar novamente a chave de proteção
                byte[] recoveredProtectionKey = keyDerivationService.DeriveKey(
                    masterPasswordTest,
                    loadedVault.Salt
                );

                // 7. Recuperar a DEK
                byte[] recoveredDEK = encryptionService.DecryptData(
                    recoveredProtectionKey,
                    loadedVault.EncryptedDEK
                );

                bool dekMatches = CryptographicOperations.FixedTimeEquals(
                    originalDEK,
                    recoveredDEK
                );

                Console.WriteLine($"Vault recuperado: {loadedVault.KdfAlgorithm}");
                Console.WriteLine($"DEK recuperada: {dekMatches}");

                if (dekMatches)
                {
                    // 8. Preparar uma credencial de teste
                    string siteNameTest = "Site de teste " + Guid.NewGuid().ToString("N");
                    string usernameTest = "usuario.teste";

                    byte[] passwordBytes = Encoding.UTF8.GetBytes(passwordToTest);

                    // 9. Criptografar a senha
                    EncryptedData encryptedPassword = encryptionService.EncryptData(
                        recoveredDEK,
                        passwordBytes
                    );

                    // 10. Salvar a credencial
                    database.SavePassword(
                        siteNameTest,
                        usernameTest,
                        encryptedPassword,
                        "Registro temporário de teste"
                    );

                    // 11. Recuperar todas as credenciais
                    List<PasswordData> loadedPasswords = database.LoadPasswords();

                    bool passwordFound = false;

                    foreach (PasswordData savedPassword in loadedPasswords)
                    {
                        if (savedPassword.SiteName == siteNameTest &&
                            savedPassword.Username == usernameTest)
                        {
                            // 12. Descriptografar a senha recuperada
                            byte[] decryptedBytes = encryptionService.DecryptData(
                                recoveredDEK,
                                savedPassword.EncryptedPassword
                            );

                            string recoveredPassword = Encoding.UTF8.GetString(decryptedBytes);

                            bool passwordMatches = recoveredPassword == passwordToTest;

                            Console.WriteLine($"Senha recuperada: {passwordMatches}");

                            passwordFound = true;
                            break;
                        }
                    }

                    if (!passwordFound)
                    {
                        Console.WriteLine("Credencial de teste não encontrada.");
                    }
                }
            }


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

                string senha = generator.GeneratePassword(tamanho, true, true, true, true); // chama o gerador através de metodo da biblioteca 

                Console.WriteLine("\n Please enter the website or app name:");
                string sitename = Console.ReadLine();

                Console.WriteLine("\n Please enter your username or email:");
                string username = Console.ReadLine();

                DatabaseService callConnection = new DatabaseService();
                using (SqliteConnection madeConnection = callConnection.GetConnection())
                {
                   SqliteCommand command = new SqliteCommand ("INSERT INTO Passwords (site_name, username, password)" +
                       "VALUES (@site_name, @username, @password)", madeConnection);
                    command.Parameters.AddWithValue("@site_name", sitename);
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", senha);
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
