
using BackBurguerPoint.Model;
using BackBurguerPoint.Repository;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace frmBurguerPoint
{
    public partial class Form1 : Form
    {
        // Lista para armazenar os itens do carrinho
        private List<ucItemCarrinho> itensCarrinho =
            new List<ucItemCarrinho>();

        private ProdutoRepository produtoRepository =
            new ProdutoRepository();

        private VendaRepository vendaRepository =
            new VendaRepository();

        public Form1()
        {
            InitializeComponent();

            btnAdicionarPedido.Click += btnAdicionarPedido_Click;
        }

        // Evento disparado quando o formulário é carregado
        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
            CarregarProdutos(0);
        }

        // Carregar as categorias do banco de dados
        private void CarregarCategorias()
        {
            CategoriaRepository repository = new CategoriaRepository();

            List<Categoria> categorias = repository.ListarCategorias();

            flpCategorias.Controls.Clear();

            // Botão para exibir todos os produtos
            Button btnTodos = new Button();

            btnTodos.Text = "Todos";
            btnTodos.Tag = 0;

            btnTodos.BackColor = Color.Red;
            btnTodos.ForeColor = Color.White;
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.FlatAppearance.BorderSize = 0;

            btnTodos.Click += Categoria_Click;

            flpCategorias.Controls.Add(btnTodos);

            // Criar um botão para cada categoria
            foreach (Categoria categoria in categorias)
            {
                Button botao = new Button();

                botao.Text = categoria.Nome;
                botao.Tag = categoria.IdCategoria;

                botao.BackColor = Color.Red;
                botao.ForeColor = Color.White;
                botao.FlatStyle = FlatStyle.Flat;
                botao.FlatAppearance.BorderSize = 0;

                botao.Click += Categoria_Click;

                flpCategorias.Controls.Add(botao);
            }
        }

        // Evento disparado quando uma categoria é selecionada
        private void Categoria_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;

            int idCategoria = Convert.ToInt32(botao.Tag);

            CarregarProdutos(idCategoria);
        }

        // Carregar produtos de acordo com a categoria
        private void CarregarProdutos(int idCategoria)
        {
            flpProdutos.Controls.Clear();

            List<Produto> produtos;

            if (idCategoria == 0)
            {
                produtos = produtoRepository.ListarProdutos();
            }
            else
            {
                produtos = produtoRepository.ListarPorCategoria(idCategoria);
            }

            foreach (Produto produto in produtos)
            {
                ucTotemProduto card = new ucTotemProduto();

                card.CarregarProduto(produto);
                card.ProdutoAdicionado += AdicionarAoCarrinho;

                flpProdutos.Controls.Add(card);
            }
        }

        // Adicionar produto ao carrinho
        private void AdicionarAoCarrinho(Produto produto, int quantidade)
        {
            // Verificar se o produto já está no carrinho
            foreach (ucItemCarrinho item in itensCarrinho)
            {
                if (item.ProdutoAtual.IdProduto == produto.IdProduto)
                {
                    item.AdicionarQuantidade(quantidade);
                    AtualizarTotal();
                    return;
                }
            }

            // Criar um novo item no carrinho
            ucItemCarrinho novoItem = new ucItemCarrinho();

            novoItem.CarregarItem(produto, quantidade);
            novoItem.DefinirFormulario(this);
            // Adicionar o novo item à lista e ao FlowLayoutPanel

            itensCarrinho.Add(novoItem);
            flpCarrinho.Controls.Add(novoItem);

            AtualizarTotal();
        }

        // Atualizar subtotal e total
        public void AtualizarTotal()
        {
            decimal total = 0;

            // Calcular o total do carrinho
            foreach (ucItemCarrinho item in itensCarrinho)
            {
                total += item.ProdutoAtual.Preco * item.Quantidade;
            }

            lblSubTotal.Text = total.ToString("C");
            lblTotal.Text = total.ToString("C");
            //"C" é um formato de string que representa o valor como moeda, incluindo o símbolo da moeda e duas casas decimais.
        }

        // Remover item do carrinho
        public void RemoverItem(ucItemCarrinho item)
        {
            itensCarrinho.Remove(item);

            flpCarrinho.Controls.Remove(item);

            item.Dispose();
            // Dispose é um método que libera os recursos não gerenciados usados por um objeto.
            // Em C#, quando você cria objetos que utilizam recursos do sistema, como arquivos,
            // conexões de banco de dados ou controles de interface do usuário, esses recursos precisam
            // ser liberados quando não são mais necessários.
            // O método Dispose é chamado para liberar esses recursos explicitamente,
            // evitando vazamentos de memória e outros problemas relacionados ao gerenciamento de recursos.
            AtualizarTotal();
        }

        // Finalizar e registrar a venda
        private void btnAdicionarPedido_Click(object sender, EventArgs e)
        {
            if (itensCarrinho.Count == 0)
            {
                MessageBox.Show("O carrinho está vazio!");
                return;
            }

            decimal total = 0;

            List<Produto> produtos = new List<Produto>();
            List<int> quantidades = new List<int>();

            // Pegar os produtos e quantidades do carrinho
            foreach (ucItemCarrinho item in itensCarrinho)
            {
                produtos.Add(item.ProdutoAtual);
                quantidades.Add(item.Quantidade);

                total += item.ProdutoAtual.Preco * item.Quantidade;
            }

            try
            {
                // Salvar a venda no banco de dados
                vendaRepository.RegistrarVenda(total, produtos, quantidades);

                // Limpar os itens do carrinho
                foreach (ucItemCarrinho item in itensCarrinho)
                {
                    item.Dispose();
                }

                itensCarrinho.Clear();
                flpCarrinho.Controls.Clear();

                AtualizarTotal();

                MessageBox.Show("Venda realizada com sucesso!");
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar venda: " + ex.Message);
            }
        }

        private void flpProdutos_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
