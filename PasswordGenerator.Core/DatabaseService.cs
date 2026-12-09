using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using Microsoft.Data.Sqlite;

namespace PasswordGenerator.Core
{
    internal class DatabaseService
    {
        readonly string _dbAccess;

        public DatabaseService()
        {
            _dbAccess = @"C:\Users\Administrador\source\repos\Projetos\GeradorSenhasCódigo\Database\password_manager.db";
        }
        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(_dbAccess);
        }
    }
}
