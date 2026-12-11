using System.Collections.Generic;
using MySqlConnector;
using BackBurguerPoint.Model;

namespace BackBurguerPoint.Repository
{
    public class ProdutoRepository
    {
        // Listar todos os produtos
        public List<Produto> ListarProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            using (var conexao = Banco.CriarConexao())
            {
                conexao.Open();

                string sql = @"SELECT
                                id_produto,
                                id_categoria,
                                nome,
                                descricao,
                                preco,
                                imagem
                               FROM produtos";

                using (var comando = new MySqlCommand(sql, conexao))
                using (var leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        Produto produto = new Produto();

                        produto.IdProduto = leitor.GetInt32("id_produto");
                        produto.IdCategoria = leitor.GetInt32("id_categoria");
                        produto.Nome = leitor.GetString("nome");
                        produto.Descricao = leitor.GetString("descricao");
                        produto.Preco = leitor.GetDecimal("preco");
                        produto.Imagem = leitor.GetString("imagem");

                        produtos.Add(produto);
                    }
                }
            }

            return produtos;
        }

        // Listar produtos por categoria
        public List<Produto> ListarPorCategoria(int idCategoria)
        {
            List<Produto> produtos = new List<Produto>();

            using (var conexao = Banco.CriarConexao())
            {
                conexao.Open();

                string sql = @"SELECT
                                id_produto,
                                id_categoria,
                                nome,
                                descricao,
                                preco,
                                imagem
                               FROM produtos
                               WHERE id_categoria = @idCategoria";

                using (var comando = new MySqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@idCategoria", idCategoria);

                    using (var leitor = comando.ExecuteReader())
                    {
                        while (leitor.Read())
                        {
                            Produto produto = new Produto();

                            produto.IdProduto = leitor.GetInt32("id_produto");
                            produto.IdCategoria = leitor.GetInt32("id_categoria");
                            produto.Nome = leitor.GetString("nome");
                            produto.Descricao = leitor.GetString("descricao");
                            produto.Preco = leitor.GetDecimal("preco");
                            produto.Imagem = leitor.GetString("imagem");

                            produtos.Add(produto);
                        }
                    }
                }
            }

            return produtos;
        }
    }
}