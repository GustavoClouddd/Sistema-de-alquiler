using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaAlquiler
{
    public class Grua : Maquinaria
    {
        public double Capacidad { get; set; }

        public override double CalcularRenta(int dias)
        {
            return TarifaDiaria * dias + 500;
        }
    }
}
