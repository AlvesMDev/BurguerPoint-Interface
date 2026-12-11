
using System;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace BackBurguerPoint.Repository
{
    public class Banco
    {
        private static readonly string connectionString;
        //Readonly significa que a variável só pode ser atribuída uma vez,
        //seja na declaração ou no construtor estático da classe.

        // Static constructor to initialize the connection string
        static Banco()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets(typeof(Banco).Assembly)
                .Build();
            // AddUserSecrets é usado para carregar segredos do usuário, como senhas e strings de conexão,
            // de um arquivo de configuração seguro durante o desenvolvimento.
            // typeof(Banco).Assembly obtém a referência para o assembly atual da classe Banco,
            // permitindo que o ConfigurationBuilder acesse os segredos associados a esse assembly específico.
            // Build() constrói a configuração final, combinando todas as fontes de configuração adicionadas anteriormente.


            connectionString =
                configuration.GetConnectionString("MySql")
                //GetConnectionString("MySql") é um método que busca a string de conexão associada
                //à chave "MySql" no arquivo de configuração.
                ?? throw new InvalidOperationException(
                    // Se a string de conexão não for encontrada, lança uma exceção InvalidOperationException
                    "Connection string 'MySql' não encontrada.");
        }

        public static MySqlConnection CriarConexao()
        {
            return new MySqlConnection(connectionString);
            // Cria uma nova instância de MySqlConnection usando a string de conexão armazenada
            // e retorna essa instância para ser usada em operações de banco de dados.
        }
    }
}
