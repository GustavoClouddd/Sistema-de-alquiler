using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaAlquiler
{
    public class Excavadora : Maquinaria
    {
        public string TipoOruga { get; set;}

        public override double CalcularRenta(int dias)
        {
            return TarifaDiaria * dias + 800;
        }
    }
}
