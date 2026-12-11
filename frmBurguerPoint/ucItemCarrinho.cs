using BackBurguerPoint.Model;
using System;
using System.Windows.Forms;

namespace frmBurguerPoint
{
    public partial class ucItemCarrinho : UserControl
    {
        public Produto ProdutoAtual { get; private set; }
        public int Quantidade { get; private set; }

        private Form1 formulario;

        public ucItemCarrinho()
        {
            InitializeComponent();

            btnMaiss.Click += btnMais_Click;
            btnMenos.Click += btnMenos_Click;
            btnRemover.Click += btnRemover_Click;
        }

        // Carrega o item no carrinho
        public void CarregarItem(Produto produto, int quantidade)
        {
            ProdutoAtual = produto;
            Quantidade = quantidade;

            AtualizarExibicao();
        }

        // Define o formulário principal para comunicação
        public void DefinirFormulario(Form1 form)
        {
            // Armazena a referência do formulário principal
            formulario = form;
        }

        private void AtualizarExibicao()
        {
            lblNome.Text = ProdutoAtual.Nome;
            lblPrecoUni.Text = ProdutoAtual.Preco.ToString("C");
            lblQuantidade.Text = Quantidade.ToString();

            decimal subtotal = ProdutoAtual.Preco * Quantidade;

            lblPrecoTotal.Text = subtotal.ToString("C");
        }

        // Aumenta a quantidade
        private void btnMais_Click(object sender, EventArgs e)
        {
            Quantidade++;

            AtualizarExibicao();
            formulario.AtualizarTotal();
        }

        // Diminui a quantidade
        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (Quantidade > 1)
            {
                Quantidade--;

                AtualizarExibicao();
                formulario.AtualizarTotal();
            }
        }

        // Remove o produto do carrinho
        private void btnRemover_Click(object sender, EventArgs e)
        {
            formulario.RemoverItem(this);
        }

        // Adiciona quantidade quando o produto já existe
        public void AdicionarQuantidade(int quantidade)
        {
            Quantidade += quantidade;

            AtualizarExibicao();
        }
    }
}
