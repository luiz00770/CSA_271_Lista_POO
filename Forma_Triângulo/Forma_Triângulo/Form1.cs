using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forma_Triângulo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnresultado_Click(object sender, EventArgs e)
        {
            ClassTriangulo tri = new ClassTriangulo(double.Parse(txtlado1.Text),
                                                    double.Parse(txtlado2.Text),
                                                    double.Parse(txtlado3.Text));

            tri.Classificar();

            if (tri.getResultado() == 0)
            {
                lblresultado.Text = "NÃO FORMA TRIÂNGULO";
                picresultado.Image = Forma_Triângulo.Properties.Resources.nft;
            }
            else
            {
                if (tri.getResultado() == 1)
                {
                    lblresultado.Text = "TRIÂNGULO EQUILÁTERO";
                    picresultado.Image = Forma_Triângulo.Properties.Resources.equilatero;
                }
                else
                {
                    if (tri.getResultado() == 2)
                    {
                        lblresultado.Text = "TRIÂNGULO ISÓSCELES";
                        picresultado.Image = Forma_Triângulo.Properties.Resources.isosceles;
                    }
                    else
                    {
                        lblresultado.Text = "TRIÂNGULO ESCALENO";
                        picresultado.Image = Forma_Triângulo.Properties.Resources.escaleno;
                    }
                }
            }


        }

    }
}
