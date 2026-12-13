using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.IO;

// cuida da conexão com o banco
// SqliteConnection faz conexão com o banco
// SqliteCommand representa um comando SQL para ser executado
// ExecuteNonQuery() executa comando que altera dados, como insert


namespace PasswordGenerator.Core
{
    public class DatabaseService
    {

        readonly string _dbAccess;

        public DatabaseService()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appDirectory = Path.Combine(localAppData, "PasswordGenerator");
            Directory.CreateDirectory(appDirectory);
            string databasePath = Path.Combine(appDirectory, "password_manager.db");
            _dbAccess = $"Data Source={databasePath}";
        }
        public SqliteConnection GetConnection()
        {
            SqliteConnection createInstance = new SqliteConnection(_dbAccess);
            createInstance.Open();
            return createInstance;
        }
        public void InitializeDatabase()
        {
            using SqliteConnection connection = GetConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = """
            CREATE TABLE IF NOT EXISTS Vault (
                id INTEGER PRIMARY KEY,
                kdf_algorithm TEXT NOT NULL,
                salt BLOB NOT NULL,
                encrypted_dek BLOB NOT NULL,
                nonce BLOB NOT NULL,
                tag BLOB NOT NULL,
                memory_size INTEGER NOT NULL,
                iterations INTEGER NOT NULL,
                degree_of_parallelism INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Passwords (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                site_name TEXT NOT NULL,
                username TEXT NOT NULL,
                password BLOB NOT NULL,
                notes TEXT,
                nonce BLOB NOT NULL,
                tag BLOB NOT NULL
            );
            """;

            command.ExecuteNonQuery();
        }
        public void SaveVault(string kdfAlgorithm, byte[] salt, EncryptedData encryptedDEK, int memorySize, int iterations, int degreeOfParallelism)
        {
            using SqliteConnection connectionReceived = GetConnection();
            using SqliteCommand sqlcommand = connectionReceived.CreateCommand();
            sqlcommand.CommandText = (
            "INSERT INTO Vault (" +
            "kdf_algorithm, " +
            "salt, " +
            "encrypted_dek, " +
            "nonce, " +
            "tag, " +
            "memory_size, " +
            "iterations, " +
            "degree_of_parallelism" +
            ") VALUES (" +
            "@kdf_algorithm, " +
            "@salt, " +
            "@encrypted_dek, " +
            "@nonce, " +
            "@tag, " +
            "@memory_size, " +
            "@iterations, " +
            "@degree_of_parallelism" +
            ");");
            sqlcommand.Parameters.AddWithValue("@kdf_algorithm", kdfAlgorithm);
            sqlcommand.Parameters.AddWithValue("@salt", salt);
            sqlcommand.Parameters.AddWithValue("@encrypted_dek", encryptedDEK.Ciphertext);
            sqlcommand.Parameters.AddWithValue("@nonce", encryptedDEK.Nonce);
            sqlcommand.Parameters.AddWithValue("@tag", encryptedDEK.Tag);
            sqlcommand.Parameters.AddWithValue("@memory_size", memorySize);
            sqlcommand.Parameters.AddWithValue("@iterations", iterations);
            sqlcommand.Parameters.AddWithValue("@degree_of_parallelism", degreeOfParallelism);
            sqlcommand.ExecuteNonQuery();
        }

        public VaultData? LoadVault()
        {
            using SqliteConnection vaultLoad = GetConnection();
            using SqliteCommand unloadVault = vaultLoad.CreateCommand();
            unloadVault.CommandText = ("SELECT\r\n   " +
            " kdf_algorithm,\r\n   " +
            " salt,\r\n    " +
            "encrypted_dek,\r\n    " +
            "nonce,\r\n    " +
            "tag,\r\n    " +
            "memory_size,\r\n    " +
            "iterations,\r\n    " +
            "degree_of_parallelism\r\n" +
            "FROM Vault\r\n" +
            "ORDER BY id DESC\r\n" +
            "LIMIT 1;");
            using SqliteDataReader readCode = unloadVault.ExecuteReader();
            if (!readCode.Read())
                return null;
            VaultData restoreVault = new VaultData();
            restoreVault.KdfAlgorithm = readCode.GetString(0);
            restoreVault.Salt = readCode.GetFieldValue<byte[]>(1);
            restoreVault.EncryptedDEK = new EncryptedData(
                readCode.GetFieldValue<byte[]>(2),
                readCode.GetFieldValue<byte[]>(3),
                readCode.GetFieldValue<byte[]>(4));
            restoreVault.MemorySize = readCode.GetInt32(5);
            restoreVault.Iterations = readCode.GetInt32(6);
            restoreVault.DegreeOfParallelism = readCode.GetInt32(7);
            return restoreVault;
        }

        public void SavePassword(string siteName, string username, EncryptedData encryptedPassword, string? notes)
        {
            using SqliteConnection passwordConnection = GetConnection();
            using SqliteCommand passwordCommand = passwordConnection.CreateCommand();
            passwordCommand.CommandText = ("INSERT INTO Passwords (\r\n    " +
            "site_name,\r\n    " +
            "username,\r\n    " +
            "password,\r\n    " +
            "notes,\r\n    " +
            "nonce,\r\n    " +
            "tag\r\n)\r\n" +
            "VALUES (\r\n    " +
            "@site_name,\r\n    " +
            "@username,\r\n    " +
            "@password,\r\n    " +
            "@notes,\r\n    " +
            "@nonce,\r\n    " +
            "@tag\r\n);");
            passwordCommand.Parameters.AddWithValue("@site_name", siteName);
            passwordCommand.Parameters.AddWithValue("@username", username);
            passwordCommand.Parameters.AddWithValue("@password", encryptedPassword.Ciphertext);
            passwordCommand.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);
            passwordCommand.Parameters.AddWithValue("@nonce", encryptedPassword.Nonce);
            passwordCommand.Parameters.AddWithValue("@tag", encryptedPassword.Tag);
            passwordCommand.ExecuteNonQuery();
        }

        public List<PasswordData> LoadPasswords()
        {
            List<PasswordData> passwordList = new List<PasswordData>();
            using SqliteConnection passwordSearch = GetConnection();
            using SqliteCommand showPassword = passwordSearch.CreateCommand();
            showPassword.CommandText = ("""
            SELECT
            id,
            site_name,
            username,
            password,
            notes,
            nonce,
            tag
            FROM Passwords
            ORDER BY id ASC;
            """);
            using SqliteDataReader readPasswords = showPassword.ExecuteReader();
            while (readPasswords.Read())
            {
                PasswordData currentPassword = new PasswordData();

                currentPassword.Id = readPasswords.GetInt32(0);
                currentPassword.SiteName = readPasswords.GetString(1);
                currentPassword.Username = readPasswords.GetString(2);

                currentPassword.EncryptedPassword = new EncryptedData(
                    readPasswords.GetFieldValue<byte[]>(3),
                    readPasswords.GetFieldValue<byte[]>(5),
                    readPasswords.GetFieldValue<byte[]>(6)
                );

                currentPassword.Notes = readPasswords.IsDBNull(4)
                    ? null
                    : readPasswords.GetString(4);

                passwordList.Add(currentPassword);
            }
            return passwordList;
        }

        public void UpdatePassword(int id, string siteName, string username, EncryptedData encryptedPassword, string? notes)
        {
            using SqliteConnection passwordConnection = GetConnection();
            using SqliteCommand passwordCommand = passwordConnection.CreateCommand();
            passwordCommand.CommandText = ("UPDATE Passwords SET " +
            "site_name = @site_name, " +
            "username = @username, " +
            "password = @password, " +
            "notes = @notes, " +
            "nonce = @nonce, " +
            "tag = @tag " +
            "WHERE id = @id;");
            passwordCommand.Parameters.AddWithValue("@id", id);
            passwordCommand.Parameters.AddWithValue("@site_name", siteName);
            passwordCommand.Parameters.AddWithValue("@username", username);
            passwordCommand.Parameters.AddWithValue("@password", encryptedPassword.Ciphertext);
            passwordCommand.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);
            passwordCommand.Parameters.AddWithValue("@nonce", encryptedPassword.Nonce);
            passwordCommand.Parameters.AddWithValue("@tag", encryptedPassword.Tag);
            passwordCommand.ExecuteNonQuery();
        }

        public void DeletePassword(int id)
        {
            using SqliteConnection passwordConnection = GetConnection();
            using SqliteCommand passwordCommand = passwordConnection.CreateCommand();
            passwordCommand.CommandText = ("DELETE FROM Passwords WHERE id = @id;");
            passwordCommand.Parameters.AddWithValue("@id", id);
            passwordCommand.ExecuteNonQuery();
        }
    }   
}
