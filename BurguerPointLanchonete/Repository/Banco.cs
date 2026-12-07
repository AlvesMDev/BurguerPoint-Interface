
using System;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace BackBurguerPoint.Repository
{
    public class Banco
    {
        private static readonly string connectionString;

        static Banco()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets(typeof(Banco).Assembly)
                .Build();

            connectionString =
                configuration.GetConnectionString("MySql")
                ?? throw new InvalidOperationException(
                    "Connection string 'MySql' não encontrada.");
        }

        public static MySqlConnection CriarConexao()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
