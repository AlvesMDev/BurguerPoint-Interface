namespace frmBurguerPoint
{
    partial class ucItemCarrinho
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
            lblNome = new Label();
            lblPrecoUni = new Label();
            lblPrecoTotal = new Label();
            lblQuantidade = new Label();
            btnRemover = new Button();
            btnMenos = new Button();
            btnMaiss = new Button();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.ForeColor = Color.White;
            lblNome.Location = new Point(3, 12);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(99, 17);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome Produto";
            // 
            // lblPrecoUni
            // 
            lblPrecoUni.AutoSize = true;
            lblPrecoUni.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPrecoUni.ForeColor = Color.White;
            lblPrecoUni.Location = new Point(164, 12);
            lblPrecoUni.Name = "lblPrecoUni";
            lblPrecoUni.Size = new Size(39, 19);
            lblPrecoUni.TabIndex = 1;
            lblPrecoUni.Text = "PUni";
            // 
            // lblPrecoTotal
            // 
            lblPrecoTotal.AutoSize = true;
            lblPrecoTotal.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPrecoTotal.ForeColor = Color.White;
            lblPrecoTotal.Location = new Point(146, 47);
            lblPrecoTotal.Name = "lblPrecoTotal";
            lblPrecoTotal.Size = new Size(48, 19);
            lblPrecoTotal.TabIndex = 2;
            lblPrecoTotal.Text = "PTotal";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblQuantidade.ForeColor = Color.White;
            lblQuantidade.Location = new Point(42, 45);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(20, 19);
            lblQuantidade.TabIndex = 3;
            lblQuantidade.Text = "Q";
            // 
            // btnRemover
            // 
            btnRemover.BackColor = Color.FromArgb(227, 38, 54);
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemover.ForeColor = Color.White;
            btnRemover.Location = new Point(200, 43);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(22, 23);
            btnRemover.TabIndex = 7;
            btnRemover.Text = "X";
            btnRemover.UseVisualStyleBackColor = false;
            // 
            // btnMenos
            // 
            btnMenos.BackColor = Color.FromArgb(25, 40, 63);
            btnMenos.FlatStyle = FlatStyle.Flat;
            btnMenos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenos.ForeColor = Color.White;
            btnMenos.Location = new Point(14, 41);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(22, 23);
            btnMenos.TabIndex = 9;
            btnMenos.Text = "-";
            btnMenos.UseVisualStyleBackColor = false;
            // 
            // btnMaiss
            // 
            btnMaiss.BackColor = Color.FromArgb(25, 40, 63);
            btnMaiss.FlatStyle = FlatStyle.Flat;
            btnMaiss.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMaiss.ForeColor = Color.White;
            btnMaiss.Location = new Point(80, 41);
            btnMaiss.Name = "btnMaiss";
            btnMaiss.Size = new Size(22, 23);
            btnMaiss.TabIndex = 10;
            btnMaiss.Text = "+";
            btnMaiss.UseVisualStyleBackColor = false;
            // 
            // ucItemCarrinho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 40, 63);
            Controls.Add(btnMaiss);
            Controls.Add(btnMenos);
            Controls.Add(btnRemover);
            Controls.Add(lblQuantidade);
            Controls.Add(lblPrecoTotal);
            Controls.Add(lblPrecoUni);
            Controls.Add(lblNome);
            Name = "ucItemCarrinho";
            Size = new Size(225, 69);
         
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblPrecoUni;
        private Label lblPrecoTotal;
        private Label lblQuantidade;
        private Button button2;
        private Button button1;
        private Button btnRemover;
        private Button button3;
        private Button btnMenos;
        private Button btnMaiss;
    }
}
