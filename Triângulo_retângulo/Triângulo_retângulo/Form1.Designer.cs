namespace Triângulo_retângulo
{
    partial class Form1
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

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAvaliar = new System.Windows.Forms.Button();
            this.txtlado1 = new System.Windows.Forms.TextBox();
            this.txtlado2 = new System.Windows.Forms.TextBox();
            this.picresultado = new System.Windows.Forms.PictureBox();
            this.lblresultado = new System.Windows.Forms.Label();
            this.txtlado3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picresultado)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAvaliar
            // 
            this.btnAvaliar.Location = new System.Drawing.Point(78, 155);
            this.btnAvaliar.Name = "btnAvaliar";
            this.btnAvaliar.Size = new System.Drawing.Size(83, 77);
            this.btnAvaliar.TabIndex = 0;
            this.btnAvaliar.Text = "AVALIAR";
            this.btnAvaliar.UseVisualStyleBackColor = true;
            this.btnAvaliar.Click += new System.EventHandler(this.btnAvaliar_Click);
            // 
            // txtlado1
            // 
            this.txtlado1.Location = new System.Drawing.Point(78, 58);
            this.txtlado1.Name = "txtlado1";
            this.txtlado1.Size = new System.Drawing.Size(83, 20);
            this.txtlado1.TabIndex = 1;
            this.txtlado1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtlado2
            // 
            this.txtlado2.Location = new System.Drawing.Point(78, 84);
            this.txtlado2.Name = "txtlado2";
            this.txtlado2.Size = new System.Drawing.Size(81, 20);
            this.txtlado2.TabIndex = 2;
            // 
            // picresultado
            // 
            this.picresultado.Location = new System.Drawing.Point(182, 114);
            this.picresultado.Name = "picresultado";
            this.picresultado.Size = new System.Drawing.Size(193, 118);
            this.picresultado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picresultado.TabIndex = 3;
            this.picresultado.TabStop = false;
            // 
            // lblresultado
            // 
            this.lblresultado.AutoSize = true;
            this.lblresultado.Location = new System.Drawing.Point(179, 84);
            this.lblresultado.Name = "lblresultado";
            this.lblresultado.Size = new System.Drawing.Size(0, 13);
            this.lblresultado.TabIndex = 4;
            // 
            // txtlado3
            // 
            this.txtlado3.Location = new System.Drawing.Point(78, 114);
            this.txtlado3.Name = "txtlado3";
            this.txtlado3.Size = new System.Drawing.Size(81, 20);
            this.txtlado3.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 26);
            this.label1.TabIndex = 6;
            this.label1.Text = "DIGITE SEPARADAMENTE \r\nOS 3 LADOS DO TRIÂNGULO:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 299);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtlado3);
            this.Controls.Add(this.lblresultado);
            this.Controls.Add(this.picresultado);
            this.Controls.Add(this.txtlado2);
            this.Controls.Add(this.txtlado1);
            this.Controls.Add(this.btnAvaliar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picresultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAvaliar;
        private System.Windows.Forms.TextBox txtlado1;
        private System.Windows.Forms.TextBox txtlado2;
        private System.Windows.Forms.PictureBox picresultado;
        private System.Windows.Forms.Label lblresultado;
        private System.Windows.Forms.TextBox txtlado3;
        private System.Windows.Forms.Label label1;
    }
}

