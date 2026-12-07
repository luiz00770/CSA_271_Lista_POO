using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Triângulo_retângulo
{
    internal class Triangulo_retangulo
    {
        private double lado1;
        private double lado2;
        private double lado3;
        private double resultado;

        public Triangulo_retangulo(double lado1, double lado2, double lado3)
        {
            this.lado1 = lado1;
            this.lado2 = lado2;
            this.lado3 = lado3;
            this.resultado = 0;
        }

        public void setLado1(double lado1)
        {
            this.lado1 = lado1;
        }

        public void setLado2(double lado2)
        {
            this.lado2 = lado2;
        }

        public void setLado3(double lado3)
        {
            this.lado3 = lado3;
        }

        public double getLado1()
        {
            return this.lado1;
        }

        public double getLado2()
        {
            return this.lado2;
        }

        public double getLado3()
        {
            return this.lado3;
        }
        public double getResultado()
        {
            return this.resultado;
        }

        public void Avaliar()
        {
            if (this.lado1 <= 0 || this.lado2 <= 0 || this.lado3 <= 0)
            {
                this.resultado = 0;
            }
            else
            {
                if ((this.lado1 * this.lado1) + (this.lado2 * this.lado2) == (this.lado3 * this.lado3) ||
                    (this.lado3 * this.lado3) + (this.lado2 * this.lado2) == (this.lado1 * this.lado1) ||
                    (this.lado1 * this.lado1) + (this.lado3 * this.lado3) == (this.lado2 * this.lado2))

                {
                    this.resultado = 1;
                }
                else
                {
                    this.resultado = 0;
                }

            }
        }            
    }
}
