namespace Área_quadrado_gráfico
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblarea = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btncalculararea = new System.Windows.Forms.Button();
            this.txtvaloraresta = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Qual valor da aresta do quadrado?";
            // 
            // lblarea
            // 
            this.lblarea.AutoSize = true;
            this.lblarea.Location = new System.Drawing.Point(180, 162);
            this.lblarea.Name = "lblarea";
            this.lblarea.Size = new System.Drawing.Size(0, 13);
            this.lblarea.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(70, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Área do quadrado é:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btncalculararea
            // 
            this.btncalculararea.Location = new System.Drawing.Point(73, 102);
            this.btncalculararea.Name = "btncalculararea";
            this.btncalculararea.Size = new System.Drawing.Size(168, 48);
            this.btncalculararea.TabIndex = 3;
            this.btncalculararea.Text = "Calcular";
            this.btncalculararea.UseVisualStyleBackColor = true;
            this.btncalculararea.Click += new System.EventHandler(this.btncalculararea_Click);
            // 
            // txtvaloraresta
            // 
            this.txtvaloraresta.Location = new System.Drawing.Point(247, 72);
            this.txtvaloraresta.Name = "txtvaloraresta";
            this.txtvaloraresta.Size = new System.Drawing.Size(42, 20);
            this.txtvaloraresta.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 248);
            this.Controls.Add(this.txtvaloraresta);
            this.Controls.Add(this.btncalculararea);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblarea);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblarea;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btncalculararea;
        private System.Windows.Forms.TextBox txtvaloraresta;
    }
}

