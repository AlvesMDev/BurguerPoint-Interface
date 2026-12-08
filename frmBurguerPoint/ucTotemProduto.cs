using BackBurguerPoint.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace frmBurguerPoint
{
    public partial class ucTotemProduto : UserControl
    {
        public ucTotemProduto()
        {
            InitializeComponent();


        }

        public void CarregarProduto(Produto produto)
        {

            lblNome.Text = produto.Nome;
            lblDescricao.Text = produto.Descricao;
            lblPreco.Text = produto.Preco.ToString("C");

            picProduto.Image = Image.FromFile(produto.Imagem);
        }
        private void lblNome_Click(object sender, EventArgs e)
        {

        }

        private void ucTotemProduto_Load(object sender, EventArgs e)
        {
           
        }
    }
}
