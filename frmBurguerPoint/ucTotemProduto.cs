
using BackBurguerPoint.Model;
using System;
using System.IO;
using System.Windows.Forms;

namespace frmBurguerPoint
{
    public partial class ucTotemProduto : UserControl
    {
        private Produto produtoAtual;

        // Evento para comunicar a adição ao Form1
        public event Action<Produto, int> ProdutoAdicionado;

        public ucTotemProduto()
        {
            InitializeComponent();

            btnAdicionar.Click += btnAdicionar_Click;
        }

        public void CarregarProduto(Produto produto)
        {
            produtoAtual = produto;

            lblNome.Text = produto.Nome;
            lblDescricao.Text = produto.Descricao;
            lblPreco.Text = produto.Preco.ToString("C");

            string pastaImagens =
                @"C:\Users\walla\OneDrive\Documentos\foto do cardapio";

            string caminhoImagem =
                Path.Combine(pastaImagens, produto.Imagem);

            if (File.Exists(caminhoImagem))
            {
                using (var imagem = Image.FromFile(caminhoImagem))
                {
                    picProduto.Image = new Bitmap(imagem);
                }
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (produtoAtual == null)
                return;

            int quantidade = (int)nudQuantidade.Value;

            ProdutoAdicionado?.Invoke(produtoAtual, quantidade);
        }
    }
   
}


