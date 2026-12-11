using System.Collections.Generic;
using MySqlConnector;
using BackBurguerPoint.Model;

namespace BackBurguerPoint.Repository
{
    public class CategoriaRepository
    {
        public List<Categoria> ListarCategorias()
        {
            //Criei uma lista de categorias para poder retornar as categorias do banco de dados
            List<Categoria> categorias = new List<Categoria>();

            /// Abrindo a conexão com o banco de dados
            using (var conexao = Banco.CriarConexao())
            {
                // Abrindo a conexão com o banco de dados
                conexao.Open();

                // Criando a query para selecionar as informações das categorias do banco de dados
                string sql = "SELECT id_categoria, nome FROM categoria";

                using (var comando = new MySqlCommand(sql, conexao))
                using (var leitor = comando.ExecuteReader())
                {
                    // Lendo os dados retornados e adicionando na lista de categorias
                    while (leitor.Read())
                    {
                        Categoria categoria = new Categoria();

                        /// Atribuindo os valores retornados do banco de dados para o objeto categoria
                        categoria.IdCategoria = leitor.GetInt32("id_categoria");
                        categoria.Nome = leitor.GetString("nome");

                        categorias.Add(categoria);
                    }
                }
            }

            return categorias;
        }
    }
}