using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Área_quadrado_gráfico
{
    internal class Calculo
    {
        private int aresta;
        private int resultado;

        public Calculo() 
        {
            this.aresta = 0;
            this.resultado = 0;
        }

        public void setaresta(int aresta)
        { 
            this.aresta = aresta;
        }
        public int getaresta()
        {
            return this.aresta;
        }
        public int getresultado()
        {
            return this.resultado;
        }

        public void Calcular()
        {
            this.resultado = this.aresta * this.aresta;
        }

    }
}
