namespace frmBurguerPoint
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flpProdutos = new FlowLayoutPanel();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            btnAdicionarPedido = new Button();
            lblTextTotal = new Label();
            lblTotal = new Label();
            lblSubTotal = new Label();
            lblTextSubTotal = new Label();
            flpCarrinho = new FlowLayoutPanel();
            flpCategorias = new FlowLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.Location = new Point(22, 105);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Size = new Size(529, 341);
            flpProdutos.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 13, 23);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 69);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.burguerpoint_icon_vermelho;
            pictureBox1.Location = new Point(11, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(82, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(200, 16, 30);
            label3.Location = new Point(0, 51);
            label3.Name = "label3";
            label3.Size = new Size(850, 21);
            label3.TabIndex = 2;
            label3.Text = "--------------------------------------------------------------------------------------------------------------------------------------------";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(112, 32);
            label2.Name = "label2";
            label2.Size = new Size(352, 20);
            label2.TabIndex = 1;
            label2.Text = "Sabor que conquista, qualidade em cada mordida.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(112, 0);
            label1.Name = "label1";
            label1.Size = new Size(174, 32);
            label1.TabIndex = 0;
            label1.Text = "Burguer Point";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnAdicionarPedido);
            panel2.Controls.Add(lblTextTotal);
            panel2.Controls.Add(lblTotal);
            panel2.Controls.Add(lblSubTotal);
            panel2.Controls.Add(lblTextSubTotal);
            panel2.Location = new Point(557, 338);
            panel2.Name = "panel2";
            panel2.Size = new Size(231, 108);
            panel2.TabIndex = 4;
            // 
            // btnAdicionarPedido
            // 
            btnAdicionarPedido.BackColor = Color.FromArgb(200, 16, 30);
            btnAdicionarPedido.FlatStyle = FlatStyle.Flat;
            btnAdicionarPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionarPedido.ForeColor = Color.White;
            btnAdicionarPedido.Location = new Point(12, 74);
            btnAdicionarPedido.Name = "btnAdicionarPedido";
            btnAdicionarPedido.Size = new Size(211, 31);
            btnAdicionarPedido.TabIndex = 4;
            btnAdicionarPedido.Text = "Finalizar Pedido";
            btnAdicionarPedido.UseVisualStyleBackColor = false;
            // 
            // lblTextTotal
            // 
            lblTextTotal.AutoSize = true;
            lblTextTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTextTotal.ForeColor = Color.White;
            lblTextTotal.Location = new Point(12, 47);
            lblTextTotal.Name = "lblTextTotal";
            lblTextTotal.Size = new Size(59, 25);
            lblTextTotal.TabIndex = 3;
            lblTextTotal.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Red;
            lblTotal.Location = new Point(151, 47);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(20, 23);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "0";
            // 
            // lblSubTotal
            // 
            lblSubTotal.AutoSize = true;
            lblSubTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubTotal.ForeColor = Color.White;
            lblSubTotal.Location = new Point(152, 15);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(19, 21);
            lblSubTotal.TabIndex = 1;
            lblSubTotal.Text = "0";
            // 
            // lblTextSubTotal
            // 
            lblTextSubTotal.AutoSize = true;
            lblTextSubTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTextSubTotal.ForeColor = Color.White;
            lblTextSubTotal.Location = new Point(12, 15);
            lblTextSubTotal.Name = "lblTextSubTotal";
            lblTextSubTotal.Size = new Size(77, 21);
            lblTextSubTotal.TabIndex = 0;
            lblTextSubTotal.Text = "SubTotal:";
            // 
            // flpCarrinho
            // 
            flpCarrinho.AutoScroll = true;
            flpCarrinho.FlowDirection = FlowDirection.TopDown;
            flpCarrinho.Location = new Point(557, 74);
            flpCarrinho.Name = "flpCarrinho";
            flpCarrinho.Size = new Size(231, 258);
            flpCarrinho.TabIndex = 5;
            flpCarrinho.WrapContents = false;
            // 
            // flpCategorias
            // 
            flpCategorias.AutoScroll = true;
            flpCategorias.Location = new Point(25, 71);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Size = new Size(526, 28);
            flpCategorias.TabIndex = 6;
            flpCategorias.WrapContents = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 38, 58);
            ClientSize = new Size(800, 458);
            Controls.Add(flpCategorias);
            Controls.Add(flpCarrinho);
            Controls.Add(panel2);
            Controls.Add(flpProdutos);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Lanchonete Burguer Point";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpProdutos;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label lblTextTotal;
        private Label lblTotal;
        private Label lblSubTotal;
        private Label lblTextSubTotal;
        private Button btnAdicionarPedido;
        private FlowLayoutPanel flpCarrinho;
        private FlowLayoutPanel flpCategorias;
    }
}
