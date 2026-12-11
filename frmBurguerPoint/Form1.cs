using BackBurguerPoint.Model;
using BackBurguerPoint.Repository;
using System;
using System.Collections.Generic;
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

        public Form1()
        {
            InitializeComponent();
        }

        // Evento disparado quando o formulário é carregado
        private void Form1_Load(object sender, EventArgs e)
        {
            // Carregar as categorias e produtos ao iniciar o formulário
            CarregarCategorias();
            CarregarProdutos(0);
        }

        // Método para carregar as categorias do banco de dados e criar botões para cada categoria
        private void CarregarCategorias()
        {
            CategoriaRepository repository = new CategoriaRepository();
            // Carregar as categorias do banco de dados
            List<Categoria> categorias = repository.ListarCategorias();

            flpCategorias.Controls.Clear();

            // Criar um botão para a categoria "Todos" que exibirá todos os produtos    
            Button btnTodos = new Button();
            btnTodos.Text = "Todos";
            btnTodos.Tag = 0;

            // Configurar o estilo do botão "Todos"
            btnTodos.BackColor = Color.Red;
            btnTodos.ForeColor = Color.White;
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.FlatAppearance.BorderSize = 0;

            btnTodos.Click += Categoria_Click;
            flpCategorias.Controls.Add(btnTodos);

            // Criar botões para cada categoria retornada do banco de dados
            foreach (Categoria categoria in categorias)
            {
                Button botao = new Button();

                botao.Text = categoria.Nome;
                botao.Tag = categoria.IdCategoria;

                // Configurar o estilo do botão da categoria
                botao.BackColor = Color.Red;
                botao.ForeColor = Color.White;
                botao.FlatStyle = FlatStyle.Flat;
                botao.FlatAppearance.BorderSize = 0;

                botao.Click += Categoria_Click;

                flpCategorias.Controls.Add(botao);
            }
        }

        // Evento disparado quando um botão de categoria é clicado
        private void Categoria_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;

            int idCategoria = Convert.ToInt32(botao.Tag);

            CarregarProdutos(idCategoria);
        }

        // Método para carregar os produtos do banco de dados com base na categoria selecionada
        private void CarregarProdutos(int idCategoria)
        {
            flpProdutos.Controls.Clear();

            List<Produto> produtos;

            // Se a categoria selecionada for "Todos", listar todos os produtos, caso contrário,
            // listar apenas os produtos da categoria selecionada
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

        private void AdicionarAoCarrinho(Produto produto, int quantidade)
        {
            // Verifica se o produto já está no carrinho
            foreach (ucItemCarrinho item in itensCarrinho)
            {
                if (item.ProdutoAtual.IdProduto == produto.IdProduto)
                {
                    item.AdicionarQuantidade(quantidade);
                    AtualizarTotal();
                    return;
                }
            }

            //  Se o produto não estiver no carrinho, cria um novo item e adiciona ao carrinho
            ucItemCarrinho novoItem = new ucItemCarrinho();

            novoItem.CarregarItem(produto, quantidade);
            novoItem.DefinirFormulario(this);

            itensCarrinho.Add(novoItem);
            flpCarrinho.Controls.Add(novoItem);

            AtualizarTotal();
        }

        // Método para atualizar o total do pedido
        public void AtualizarTotal()
        {
            decimal total = 0;

            foreach (ucItemCarrinho item in itensCarrinho)
            {
                total += item.ProdutoAtual.Preco * item.Quantidade;
            }

            lblSubTotal.Text = total.ToString("C");
            lblTotal.Text = total.ToString("C");
        }

        // Método para remover um item do carrinho
        public void RemoverItem(ucItemCarrinho item)
        {
            itensCarrinho.Remove(item);
            flpCarrinho.Controls.Remove(item);
            item.Dispose();

            AtualizarTotal();
        }

        private void flpProdutos_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}