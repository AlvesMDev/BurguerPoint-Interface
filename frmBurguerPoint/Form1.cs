using BackBurguerPoint.Model;
using BackBurguerPoint.Repository;
using System.IO;
using System.Collections.Generic;

namespace frmBurguerPoint
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Instanciando a classe ProdutoRepository para poder acessar o método ListarProdutos
            ProdutoRepository repository = new ProdutoRepository();


            //Chamando o método ListarProdutos para obter a lista de produtos do banco de dados
            List<Produto> produtos = repository.ListarProdutos();

            foreach (Produto produto in produtos)
            {
                ucTotemProduto card = new ucTotemProduto();

                card.CarregarProduto(produto);

                flpProdutos.Controls.Add(card);
            }
        }
    }
} 
