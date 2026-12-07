using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Triângulo_retângulo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAvaliar_Click(object sender, EventArgs e)
        {
            Triangulo_retangulo tri = new Triangulo_retangulo((double.Parse(txtlado1.Text)), (double.Parse(txtlado2.Text)), (double.Parse(txtlado3.Text)) );

            tri.Avaliar();

            if (tri.getResultado() == 1)
            {
                lblresultado.Text = "FORMA UM TRIÂNGULO RETÂNGULO";
                picresultado.Image = Triângulo_retângulo.Properties.Resources.triret;
            }
            else
            {
                lblresultado.Text = "NÃO FORMA UM TRIÂNGULO RETÂNGULO";
                picresultado.Image = Triângulo_retângulo.Properties.Resources.nft;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
