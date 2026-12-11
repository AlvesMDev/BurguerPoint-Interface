
using System.Collections.Generic;
using MySqlConnector;
using BackBurguerPoint.Model;

namespace BackBurguerPoint.Repository
{
    public class VendaRepository
    {
        public void RegistrarVenda(decimal total, List<Produto> produtos, List<int> quantidades)
        {
            using (var conexao = Banco.CriarConexao())
            {
                conexao.Open();

                string sqlVenda = "INSERT INTO venda (total) VALUES (@total)";

                MySqlCommand comandoVenda = new MySqlCommand(sqlVenda, conexao);
                comandoVenda.Parameters.AddWithValue("@total", total);
                comandoVenda.ExecuteNonQuery();
                //ExecuteNonQuery() significa que o comando SQL será executado,
                //mas não retornará nenhum resultado.
                //É usado para comandos que não retornam dados, como INSERT, UPDATE ou DELETE.

                int idVenda = (int)comandoVenda.LastInsertedId;

                comandoVenda.Dispose();
                //Dispose() libera os recursos utilizados pelo objeto comandoVenda,
                //como memória e conexões de banco de dados.
                // Dispose() é chamado para garantir que os recursos sejam liberados corretamente após o uso do objeto.

                for (int i = 0; i < produtos.Count; i++)
                {
                    string sqlItem = @"INSERT INTO itens_venda
                    (id_venda, id_produto, quantidade, preco_unitario)
                    VALUES
                    (@idVenda, @idProduto, @quantidade, @preco)";

                    MySqlCommand comandoItem = new MySqlCommand(sqlItem, conexao);
                    // AddWithValue() é um método que adiciona um parâmetro e seu valor ao comando SQL.

                    comandoItem.Parameters.AddWithValue("@idVenda", idVenda);
                    comandoItem.Parameters.AddWithValue("@idProduto", produtos[i].IdProduto);
                    comandoItem.Parameters.AddWithValue("@quantidade", quantidades[i]);
                    comandoItem.Parameters.AddWithValue("@preco", produtos[i].Preco);
                    //Parameters.AddWithValue() é usado para associar os valores dos parâmetros do comando
                    //SQL aos valores reais que serão inseridos no banco de dados.

                    comandoItem.ExecuteNonQuery();
                    comandoItem.Dispose();
                }
            }
        }
    }
}
