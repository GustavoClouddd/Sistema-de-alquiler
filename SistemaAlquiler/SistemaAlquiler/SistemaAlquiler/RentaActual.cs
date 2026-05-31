using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaAlquiler
{
    public class RentaActual
    { 
        public Cliente Cliente { get; set; }
        public Maquinaria Maquinaria { get; set; }

        public int Dias { get; set; }

        public double Total()
        {
            return Maquinaria.CalcularRenta(Dias);
        }
    }
}
