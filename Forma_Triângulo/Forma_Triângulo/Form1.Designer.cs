namespace Forma_Triângulo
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
            this.components = new System.ComponentModel.Container();
            this.btnresultado = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.picresultado = new System.Windows.Forms.PictureBox();
            this.lblresultado = new System.Windows.Forms.Label();
            this.txtlado1 = new System.Windows.Forms.TextBox();
            this.txtlado2 = new System.Windows.Forms.TextBox();
            this.txtlado3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picresultado)).BeginInit();
            this.SuspendLayout();
            // 
            // btnresultado
            // 
            this.btnresultado.Location = new System.Drawing.Point(94, 177);
            this.btnresultado.Name = "btnresultado";
            this.btnresultado.Size = new System.Drawing.Size(107, 82);
            this.btnresultado.TabIndex = 0;
            this.btnresultado.Text = "CLASSIFICAR";
            this.btnresultado.UseVisualStyleBackColor = true;
            this.btnresultado.Click += new System.EventHandler(this.btnresultado_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageList2
            // 
            this.imageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList2.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // picresultado
            // 
            this.picresultado.Image = global::Forma_Triângulo.Properties.Resources.isosceles;
            this.picresultado.Location = new System.Drawing.Point(276, 89);
            this.picresultado.Name = "picresultado";
            this.picresultado.Size = new System.Drawing.Size(141, 170);
            this.picresultado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picresultado.TabIndex = 1;
            this.picresultado.TabStop = false;
            // 
            // lblresultado
            // 
            this.lblresultado.AutoSize = true;
            this.lblresultado.Location = new System.Drawing.Point(273, 61);
            this.lblresultado.Name = "lblresultado";
            this.lblresultado.Size = new System.Drawing.Size(0, 13);
            this.lblresultado.TabIndex = 2;
            // 
            // txtlado1
            // 
            this.txtlado1.Location = new System.Drawing.Point(94, 99);
            this.txtlado1.Name = "txtlado1";
            this.txtlado1.Size = new System.Drawing.Size(107, 20);
            this.txtlado1.TabIndex = 3;
            // 
            // txtlado2
            // 
            this.txtlado2.Location = new System.Drawing.Point(94, 125);
            this.txtlado2.Name = "txtlado2";
            this.txtlado2.Size = new System.Drawing.Size(107, 20);
            this.txtlado2.TabIndex = 4;
            // 
            // txtlado3
            // 
            this.txtlado3.Location = new System.Drawing.Point(94, 151);
            this.txtlado3.Name = "txtlado3";
            this.txtlado3.Size = new System.Drawing.Size(107, 20);
            this.txtlado3.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 26);
            this.label1.TabIndex = 6;
            this.label1.Text = "DIGITE SEPARADAMENTE \r\nOS 3 LADOS DO TRIÂNGULO:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 320);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtlado3);
            this.Controls.Add(this.txtlado2);
            this.Controls.Add(this.txtlado1);
            this.Controls.Add(this.lblresultado);
            this.Controls.Add(this.picresultado);
            this.Controls.Add(this.btnresultado);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picresultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnresultado;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.PictureBox picresultado;
        private System.Windows.Forms.Label lblresultado;
        private System.Windows.Forms.TextBox txtlado1;
        private System.Windows.Forms.TextBox txtlado2;
        private System.Windows.Forms.TextBox txtlado3;
        private System.Windows.Forms.Label label1;
    }
}

