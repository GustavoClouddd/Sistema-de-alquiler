using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaAlquiler
{
    public abstract class Maquinaria
    {
        public string Nombre { get; set; }
        public double TarifaDiaria { get; set; }
        public abstract double CalcularRenta(int dias);
    }
}
