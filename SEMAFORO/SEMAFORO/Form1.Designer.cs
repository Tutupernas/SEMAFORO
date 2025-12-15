namespace SEMAFORO
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlRua2 = new System.Windows.Forms.Panel();
            this.lblRua2 = new System.Windows.Forms.Label();
            this.btnR2_Verde = new System.Windows.Forms.Button();
            this.btnR2_Amarelo = new System.Windows.Forms.Button();
            this.btnR2_Vermelho = new System.Windows.Forms.Button();
            this.picR2_Vd = new System.Windows.Forms.PictureBox();
            this.picR2_Am = new System.Windows.Forms.PictureBox();
            this.picR2_Vm = new System.Windows.Forms.PictureBox();

            this.pnlRua1 = new System.Windows.Forms.Panel();
            this.lblRua1 = new System.Windows.Forms.Label();
            this.btnR1_Verde = new System.Windows.Forms.Button();
            this.btnR1_Amarelo = new System.Windows.Forms.Button();
            this.btnR1_Vermelho = new System.Windows.Forms.Button();
            this.picR1_Vd = new System.Windows.Forms.PictureBox();
            this.picR1_Am = new System.Windows.Forms.PictureBox();
            this.picR1_Vm = new System.Windows.Forms.PictureBox();

            this.lblByteDebug = new System.Windows.Forms.Label();

            this.pnlRua2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Vd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Am)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Vm)).BeginInit();
            this.pnlRua1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Vd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Am)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Vm)).BeginInit();
            this.SuspendLayout();

            // Form Config
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.lblByteDebug);
            this.Controls.Add(this.pnlRua1);
            this.Controls.Add(this.pnlRua2);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.Text = "Sistema de Tráfego - Cruzamento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Titulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(180, 20);
            this.lblTitulo.Text = "CONTROLE DE TRÁFEGO";

            // === RUA 2 (ESQUERDA - BITS 8,7,6) ===
            this.pnlRua2.BackColor = System.Drawing.Color.Black;
            this.pnlRua2.Controls.Add(this.picR2_Vm);
            this.pnlRua2.Controls.Add(this.picR2_Am);
            this.pnlRua2.Controls.Add(this.picR2_Vd);
            this.pnlRua2.Controls.Add(this.btnR2_Vermelho);
            this.pnlRua2.Controls.Add(this.btnR2_Amarelo);
            this.pnlRua2.Controls.Add(this.btnR2_Verde);
            this.pnlRua2.Controls.Add(this.lblRua2);
            this.pnlRua2.Location = new System.Drawing.Point(50, 80);
            this.pnlRua2.Size = new System.Drawing.Size(200, 300);

            this.lblRua2.Text = "RUA 2";
            this.lblRua2.ForeColor = System.Drawing.Color.White;
            this.lblRua2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRua2.Location = new System.Drawing.Point(65, 10);
            this.lblRua2.AutoSize = true;

            // Luzes Rua 2 (Verticais)
            this.picR2_Vm.Location = new System.Drawing.Point(75, 50);
            this.picR2_Vm.Size = new System.Drawing.Size(50, 50);
            this.picR2_Vm.BackColor = System.Drawing.Color.Gray; // Padrao apagado

            this.picR2_Am.Location = new System.Drawing.Point(75, 110);
            this.picR2_Am.Size = new System.Drawing.Size(50, 50);
            this.picR2_Am.BackColor = System.Drawing.Color.Gray;

            this.picR2_Vd.Location = new System.Drawing.Point(75, 170);
            this.picR2_Vd.Size = new System.Drawing.Size(50, 50);
            this.picR2_Vd.BackColor = System.Drawing.Color.Gray;

            // Botões Rua 2
            this.btnR2_Vermelho.Text = "SINAL VERMELHO";
            this.btnR2_Vermelho.Location = new System.Drawing.Point(40, 240);
            this.btnR2_Vermelho.Size = new System.Drawing.Size(120, 23);
            this.btnR2_Vermelho.BackColor = System.Drawing.Color.Salmon;
            this.btnR2_Vermelho.Click += new System.EventHandler(this.btnR2_Vermelho_Click);

            this.btnR2_Amarelo.Text = "ATENÇÃO";
            this.btnR2_Amarelo.Location = new System.Drawing.Point(40, 265);
            this.btnR2_Amarelo.Size = new System.Drawing.Size(120, 23);
            this.btnR2_Amarelo.BackColor = System.Drawing.Color.Khaki;
            this.btnR2_Amarelo.Click += new System.EventHandler(this.btnR2_Amarelo_Click);

            this.btnR2_Verde.Text = "SINAL VERDE";
            this.btnR2_Verde.Location = new System.Drawing.Point(40, 290); // Ajuste a altura se precisar
            this.btnR2_Verde.Size = new System.Drawing.Size(120, 23);
            this.btnR2_Verde.BackColor = System.Drawing.Color.LightGreen;
            this.btnR2_Verde.Click += new System.EventHandler(this.btnR2_Verde_Click);


            // === RUA 1 (DIREITA - BITS 3,2,1) ===
            this.pnlRua1.BackColor = System.Drawing.Color.Black;
            this.pnlRua1.Controls.Add(this.picR1_Vm);
            this.pnlRua1.Controls.Add(this.picR1_Am);
            this.pnlRua1.Controls.Add(this.picR1_Vd);
            this.pnlRua1.Controls.Add(this.btnR1_Vermelho);
            this.pnlRua1.Controls.Add(this.btnR1_Amarelo);
            this.pnlRua1.Controls.Add(this.btnR1_Verde);
            this.pnlRua1.Controls.Add(this.lblRua1);
            this.pnlRua1.Location = new System.Drawing.Point(350, 80);
            this.pnlRua1.Size = new System.Drawing.Size(200, 300);

            this.lblRua1.Text = "RUA 1";
            this.lblRua1.ForeColor = System.Drawing.Color.White;
            this.lblRua1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRua1.Location = new System.Drawing.Point(65, 10);
            this.lblRua1.AutoSize = true;

            // Luzes Rua 1
            this.picR1_Vm.Location = new System.Drawing.Point(75, 50);
            this.picR1_Vm.Size = new System.Drawing.Size(50, 50);
            this.picR1_Vm.BackColor = System.Drawing.Color.Gray;

            this.picR1_Am.Location = new System.Drawing.Point(75, 110);
            this.picR1_Am.Size = new System.Drawing.Size(50, 50);
            this.picR1_Am.BackColor = System.Drawing.Color.Gray;

            this.picR1_Vd.Location = new System.Drawing.Point(75, 170);
            this.picR1_Vd.Size = new System.Drawing.Size(50, 50);
            this.picR1_Vd.BackColor = System.Drawing.Color.Gray;

            // Botões Rua 1
            this.btnR1_Vermelho.Text = "SINAL VERMELHO";
            this.btnR1_Vermelho.Location = new System.Drawing.Point(40, 240);
            this.btnR1_Vermelho.Size = new System.Drawing.Size(120, 23);
            this.btnR1_Vermelho.BackColor = System.Drawing.Color.Salmon;
            this.btnR1_Vermelho.Click += new System.EventHandler(this.btnR1_Vermelho_Click);

            this.btnR1_Amarelo.Text = "ATENÇÃO";
            this.btnR1_Amarelo.Location = new System.Drawing.Point(40, 265);
            this.btnR1_Amarelo.Size = new System.Drawing.Size(120, 23);
            this.btnR1_Amarelo.BackColor = System.Drawing.Color.Khaki;
            this.btnR1_Amarelo.Click += new System.EventHandler(this.btnR1_Amarelo_Click);

            this.btnR1_Verde.Text = "SINAL VERDE";
            this.btnR1_Verde.Location = new System.Drawing.Point(40, 290);
            this.btnR1_Verde.Size = new System.Drawing.Size(120, 23);
            this.btnR1_Verde.BackColor = System.Drawing.Color.LightGreen;
            this.btnR1_Verde.Click += new System.EventHandler(this.btnR1_Verde_Click);

            // Debug Label
            this.lblByteDebug.AutoSize = true;
            this.lblByteDebug.ForeColor = System.Drawing.Color.Yellow;
            this.lblByteDebug.Location = new System.Drawing.Point(50, 400);
            this.lblByteDebug.Name = "lblByteDebug";
            this.lblByteDebug.Size = new System.Drawing.Size(35, 13);
            this.lblByteDebug.Text = "Debug";

            this.pnlRua2.ResumeLayout(false);
            this.pnlRua2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Vd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Am)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR2_Vm)).EndInit();
            this.pnlRua1.ResumeLayout(false);
            this.pnlRua1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Vd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Am)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picR1_Vm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblByteDebug;

        // Rua 2
        private System.Windows.Forms.Panel pnlRua2;
        private System.Windows.Forms.Label lblRua2;
        private System.Windows.Forms.PictureBox picR2_Vm;
        private System.Windows.Forms.PictureBox picR2_Am;
        private System.Windows.Forms.PictureBox picR2_Vd;
        private System.Windows.Forms.Button btnR2_Verde;
        private System.Windows.Forms.Button btnR2_Amarelo;
        private System.Windows.Forms.Button btnR2_Vermelho;

        // Rua 1
        private System.Windows.Forms.Panel pnlRua1;
        private System.Windows.Forms.Label lblRua1;
        private System.Windows.Forms.PictureBox picR1_Vm;
        private System.Windows.Forms.PictureBox picR1_Am;
        private System.Windows.Forms.PictureBox picR1_Vd;
        private System.Windows.Forms.Button btnR1_Verde;
        private System.Windows.Forms.Button btnR1_Amarelo;
        private System.Windows.Forms.Button btnR1_Vermelho;
    }
}

