using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMC
{
    internal class Imc
    {

        private double peso;
        private double altura;
        private double resultado;
 
        public Imc()
        {
            this.peso = 0;
            this.altura = 0;
            this.resultado = 0;
        }

        public Imc(double peso, double altura)
        {
            this.peso = peso;
            this.altura = altura;
            this.resultado = 0;
        }
        public void setPeso(double peso)
        {
            this.peso = peso;
        }

        public void setAltura(double altura)
        {
            this.altura = altura;
        }

        public double getPeso()
        {
            return this.peso;
        }

        public double getAltura()
        {
            return this.altura;
        }

        public double getResultado()
        {
            return this.resultado;
        }
        public void Calcular()
        {
            this.resultado = this.peso / (this.altura * this.altura);
        }
    }
}
