namespace frmBurguerPoint
{
    partial class ucTotemProduto
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            picProduto = new PictureBox();
            lblNome = new Label();
            lblDescricao = new Label();
            lblPreco = new Label();
            nudQuantidade = new NumericUpDown();
            btnAdicionar = new Button();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BackColor = Color.Azure;
            picProduto.Location = new Point(0, 0);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(158, 105);
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(8, 112);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(144, 22);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome Produto";
           
            // 
            // lblDescricao
            // 
            lblDescricao.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescricao.ForeColor = Color.White;
            lblDescricao.Location = new Point(8, 135);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(144, 35);
            lblDescricao.TabIndex = 2;
            lblDescricao.Text = "Descrição do Produto";
            // 
            // lblPreco
            // 
            lblPreco.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.White;
            lblPreco.Location = new Point(8, 174);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(144, 25);
            lblPreco.TabIndex = 3;
            lblPreco.Text = "Preço";
            // 
            // nudQuantidade
            // 
            nudQuantidade.Location = new Point(8, 202);
            nudQuantidade.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(55, 23);
            nudQuantidade.TabIndex = 4;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.FromArgb(200, 16, 30);
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.Location = new Point(70, 202);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(82, 25);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            // 
            // ucTotemProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 40, 63);
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnAdicionar);
            Controls.Add(nudQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(picProduto);
            Name = "ucTotemProduto";
            Size = new Size(158, 228);
      

            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picProduto;
        private Label lblNome;
        private Label lblDescricao;
        private Label lblPreco;
        private NumericUpDown nudQuantidade;
        private Button btnAdicionar;
    }
}
