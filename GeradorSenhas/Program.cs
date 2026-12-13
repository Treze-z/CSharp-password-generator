using PasswordGenerator.Core;
using System;
using System.Security.Cryptography;
using System.Text;
using TextCopy;

namespace GeradorSenhas
{
    internal class Program
    {
        static string ReadMasterPassword()
        {
            StringBuilder receiveMain = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo pressedKey = Console.ReadKey(intercept: true);
                if (pressedKey.Key == ConsoleKey.Enter)
                {
                    break;
                }
                else if (pressedKey.Key == ConsoleKey.Backspace)
                {
                    if (receiveMain.Length > 0)
                    {
                        receiveMain.Remove(receiveMain.Length - 1, 1);
                    }
                }
                else if (!char.IsControl(pressedKey.KeyChar))
                {
                    receiveMain.Append(pressedKey.KeyChar);
                }
            }
            return receiveMain.ToString();
        }

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Password Generator");
            PasswordGeneratorService generator = new PasswordGeneratorService();

            DatabaseService database = new DatabaseService();
            database.InitializeDatabase();
            PasswordEncryptionService encryptionService = new PasswordEncryptionService();
            KeyDerivationService keyDerivationService = new KeyDerivationService();
            VaultData? storage = database.LoadVault();
            byte[] dek;

            if (storage == null) // criação de um novo vault
            {
                string masterPassword;
                while (true)
                {
                    Console.WriteLine("Please enter your master password.\n");
                    masterPassword = ReadMasterPassword();
                    if (string.IsNullOrWhiteSpace(masterPassword))
                    {
                        Console.WriteLine("Please enter a valid password.\n");
                        continue;
                    }
                    Console.WriteLine("Please confirm your master password.\n");
                    string confirmPassword = ReadMasterPassword();
                    if (!string.Equals(masterPassword, confirmPassword, StringComparison.Ordinal))
                    {
                        Console.WriteLine("Passwords do not match. Please try again.\n");
                        continue;
                    }
                    break;
                }
                dek = encryptionService.GenerateDataKey();
                byte[] salt = keyDerivationService.GenerateSalt();
                byte[] protectionKey = keyDerivationService.DeriveKey(masterPassword, salt, 19456, 3, 1);
                EncryptedData dekCrypt = encryptionService.EncryptData(protectionKey, dek);
                database.SaveVault("Argon2id", salt, dekCrypt, 19456, 3, 1);
            }
            else // debloqueio de um vault existente
            {
                if (!string.Equals(storage.KdfAlgorithm, "Argon2id", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Unsupported key derivation algorithm.");
                    return;
                }
                string masterPassword;
                while (true)
                {
                    Console.WriteLine("Please enter your master password.\n");
                    masterPassword = ReadMasterPassword();
                    if (string.IsNullOrWhiteSpace(masterPassword))
                    {
                        Console.WriteLine("Please enter a valid password.\n");
                        continue;
                    }
                    byte[] recoveryKey = keyDerivationService.DeriveKey(masterPassword, storage.Salt, storage.MemorySize, storage.Iterations, storage.DegreeOfParallelism);
                    try
                    {
                        dek = encryptionService.DecryptData(recoveryKey, storage.EncryptedDEK);
                    }
                    catch (CryptographicException)
                    {
                        Console.WriteLine("Unable to unlock the vault. Please check your master password and try again.\n");
                        continue;
                    }
                    break;
                }
            }

            while (true)
            {
                int mainMenuChoice;

                Console.WriteLine("\nPassword Generator - Main Menu\n" +
                ("1. Manage Saved Credentials\n") +
                ("2. Generate New Password\n") +
                ("3. Exit\n"));

                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out mainMenuChoice) == false)
                    {
                        Console.WriteLine("Please choose a valid option.");
                        continue;
                    }

                    if (mainMenuChoice < 1 || mainMenuChoice > 3)
                    {
                        Console.WriteLine("Please choose a valid option.");
                        continue;
                    }

                    break;
                }

                switch (mainMenuChoice)
                {
                    case 1:
                        {
                            List<PasswordData> completeList = database.LoadPasswords(); // lista completa
                            List<PasswordData> searchResults = new List<PasswordData>(); // lista com pesquisa
                            string? searchTerm;
                            bool foundMatch = false;


                            Console.Write("Search (Press Enter to show all): ");
                            searchTerm = Console.ReadLine() ?? "";
                            foreach (PasswordData credential in completeList)
                            {
                                if (credential.SiteName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || credential.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                                {
                                    searchResults.Add(credential);
                                    Console.WriteLine($"ID: {credential.Id} | Site: {credential.SiteName} | Username: {credential.Username} | Notes: {credential.Notes}");
                                    foundMatch = true;
                                }
                            }
                            if (!foundMatch)
                            {
                                Console.Write("No credentials found matching your search.");
                            }
                            else
                            {
                                int selectedId;
                                bool foundCredential = false;
                                PasswordData? selectedCredential = null;

                                while (true)  // procura do input com a lista - ID
                                {
                                    Console.Write("Please Enter the password's ID: ");
                                    if (int.TryParse(Console.ReadLine(), out selectedId) == false)
                                    {
                                        Console.Write("Please Enter a valid ID.\n");
                                        continue;
                                    }
                                    foreach (PasswordData credential in searchResults)
                                    {
                                        if (credential.Id == selectedId)
                                        {
                                            selectedCredential = credential;
                                            foundCredential = true;
                                            break;
                                        }
                                    }
                                    if (!foundCredential)
                                    {
                                        Console.Write("No ID found.\n");
                                        continue;
                                    }
                                    break;
                                }

                                if (selectedCredential != null) // ação de credencial selecionada
                                {
                                    int actionChoice;

                                    while (true)
                                    {
                                        Console.WriteLine("Please Enter the number.\n" +
                                        ("1. Copy Password\n") +
                                        ("2. Edit Credential\n") +
                                        ("3. Delete Credential\n"));
                                        if (int.TryParse(Console.ReadLine(), out actionChoice) == false)
                                        {
                                            Console.Write("Please choose a valid option.");
                                            continue;
                                        }
                                        if (actionChoice < 1 || actionChoice > 3)
                                        {
                                            Console.Write("Please choose a valid option.");
                                            continue;
                                        }
                                        break;
                                    }
                                    switch (actionChoice)
                                    {
                                        case 1:
                                            {
                                                try
                                                {
                                                    byte[] decryptCredencial = encryptionService.DecryptData(dek, selectedCredential.EncryptedPassword);
                                                    string stringCredential = Encoding.UTF8.GetString(decryptCredencial);
                                                    ClipboardService.SetText(stringCredential);
                                                    Console.Write("Password copied to clipboard!");
                                                }
                                                catch (CryptographicException)
                                                {
                                                    Console.WriteLine("Unable to verify credential integrity. Password was not copied.");
                                                }
                                                break;
                                            }
                                        case 2:
                                            {
                                                string updatedSiteName = selectedCredential.SiteName;
                                                string updatedUsername = selectedCredential.Username;
                                                EncryptedData updatedEncryptedPassword = selectedCredential.EncryptedPassword;
                                                string? updatedNotes = selectedCredential.Notes;
                                                int editChoice;
                                                while (true)
                                                {
                                                    Console.WriteLine("Menu - Please Enter the number.\n" +
                                                    ("1.Edit Site/App\n") +
                                                    ("2.Edit Username/Email\n") +
                                                    ("3.Edit Password\n") +
                                                    ("4.Edit Notes\n"));
                                                    if (int.TryParse(Console.ReadLine(), out editChoice) == false)
                                                    {
                                                        Console.Write("Please Enter a valid input.\n");
                                                        continue;
                                                    }
                                                    if (editChoice < 1 || editChoice > 4)
                                                    {
                                                        Console.Write("Please Enter a valid input.\n");
                                                        continue;
                                                    }
                                                    break;

                                                }
                                                switch (editChoice)
                                                {
                                                    case 1:
                                                        {
                                                            while (true)
                                                            {
                                                                Console.Write("Please insert a new name: ");
                                                                string? newSiteName = Console.ReadLine();
                                                                if (string.IsNullOrWhiteSpace(newSiteName))
                                                                {
                                                                    Console.Write("Name is required.");
                                                                    continue;
                                                                }
                                                                updatedSiteName = newSiteName;
                                                                break;
                                                            }
                                                            break;
                                                        }
                                                    case 2:
                                                        {
                                                            while (true)
                                                            {
                                                                Console.Write("Please insert a username or e-mail: ");
                                                                string? newUsername = Console.ReadLine();
                                                                if (string.IsNullOrWhiteSpace(newUsername))
                                                                {
                                                                    Console.Write("New user or e-mail is required.");
                                                                    continue;
                                                                }
                                                                updatedUsername = newUsername;
                                                                break;
                                                            }
                                                            break;
                                                        }

                                                    case 3:
                                                        {
                                                            while (true)
                                                            {
                                                                Console.Write("Please insert a password: ");
                                                                string? newPassword = Console.ReadLine();
                                                                if (string.IsNullOrWhiteSpace(newPassword))
                                                                {
                                                                    Console.Write("A new password is required.");
                                                                    continue;
                                                                }
                                                                byte[] byteNewPassword = Encoding.UTF8.GetBytes(newPassword);
                                                                updatedEncryptedPassword = encryptionService.EncryptData(dek, byteNewPassword);
                                                                break;
                                                            }
                                                            break;
                                                        }
                                                    case 4:
                                                        {
                                                            Console.Write("Please insert some note: ");
                                                            string? newNotes = Console.ReadLine();
                                                            if (string.IsNullOrWhiteSpace(newNotes))
                                                            {
                                                                updatedNotes = null;
                                                            }
                                                            else
                                                            {
                                                                updatedNotes = newNotes;
                                                            }
                                                            break;
                                                        }
                                                }
                                                database.UpdatePassword(selectedId, updatedSiteName, updatedUsername, updatedEncryptedPassword, updatedNotes);
                                                Console.Write("Credential updated successfully!");
                                                break;
                                            }
                                        case 3:
                                            {
                                                Console.ForegroundColor = ConsoleColor.Red;
                                                Console.WriteLine("Do you really want to delete this password? Y/N (A deleted password cannot be restored.)");
                                                ConsoleKey deleteConfirmation = Console.ReadKey(intercept: true).Key;
                                                while (deleteConfirmation != ConsoleKey.Y && deleteConfirmation != ConsoleKey.N)
                                                {
                                                    Console.ForegroundColor = ConsoleColor.Red;
                                                    Console.WriteLine("\nInvalid option. Please enter 'Y' or 'N'.");
                                                    deleteConfirmation = Console.ReadKey(intercept: true).Key;
                                                }
                                                if (deleteConfirmation == ConsoleKey.Y)
                                                {
                                                    Console.ForegroundColor = ConsoleColor.Blue;
                                                    database.DeletePassword(selectedId);
                                                    Console.WriteLine("Password deleted.");
                                                }
                                                else
                                                {
                                                    Console.ForegroundColor = ConsoleColor.Blue;
                                                    Console.WriteLine("Operation canceled.");
                                                }
                                                break;
                                            }
                                    }
                                }
                            }
                            break;
                        }
                    case 2:
                        {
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
                                string? sitename;
                                string? username;

                                while (true)
                                {
                                    Console.WriteLine("\nPlease enter the website or app name: ");
                                    sitename = Console.ReadLine();
                                    if (string.IsNullOrWhiteSpace(sitename))
                                    {
                                        Console.WriteLine("Please enter a valid sitename.\n");
                                        continue;
                                    }
                                    break;
                                }
                                while (true)
                                {
                                    Console.WriteLine("\nPlease enter your username or email: ");
                                    username = Console.ReadLine();
                                    if (string.IsNullOrWhiteSpace(username))
                                    {
                                        Console.WriteLine("Please enter a valid username.\n");
                                        continue;
                                    }
                                    break;
                                }

                                byte[] passwordBytes = Encoding.UTF8.GetBytes(senha); //criptografia da senha
                                EncryptedData passwordCrypt = encryptionService.EncryptData(dek, passwordBytes);
                                database.SavePassword(sitename, username, passwordCrypt, null);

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
                                    Console.WriteLine("\nReturning to Main Menu...");
                                    break;
                                }
                            }

                            break;
                        }

                    case 3:
                        {
                            Console.WriteLine("Thank you for using the Password Generator!");
                            return;
                        }
                }
            }
        }
    }
}
