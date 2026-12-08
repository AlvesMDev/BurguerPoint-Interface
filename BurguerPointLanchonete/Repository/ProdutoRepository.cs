using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using BackBurguerPoint.Model;

namespace BackBurguerPoint.Repository
{

    internal class ProdutoRepository
    {
        //Criei uma lista dos produtos para poder retornar os produtos do banco de dados
        public List<Produto> ListarProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            /// Abrindo a conexão com o banco de dados
            using (var conexao = Banco.CriarConexao())
            {
                conexao.Open();

                // Criando a query para selecionar as informações dos produtos do banco de dados
                string sql = @"SELECT
                                id_produto,
                                nome,
                                descricao,
                                preco,
                                imagem
                               FROM produtos";

                /// Executando a query e lendo os dados retornados
                using (var comando = new MySqlCommand(sql, conexao))
                using (var leitor = comando.ExecuteReader())
                {
                    // Lendo os dados retornados e adicionando na lista de produtos
                    while (leitor.Read())
                    {
                        Produto produto = new Produto();

                        /// Atribuindo os valores retornados do banco de dados para o objeto produto
                        produto.IdProduto = leitor.GetInt32("id_produto");
                        produto.Nome = leitor.GetString("nome");
                        produto.Descricao = leitor.GetString("descricao");
                        produto.Preco = leitor.GetDecimal("preco");
                        produto.Imagem = leitor.GetString("imagem");

                        produtos.Add(produto);
                    }
                }
            }
            /// Retornando a lista de produtos
            return produtos;

        }
    }
}
