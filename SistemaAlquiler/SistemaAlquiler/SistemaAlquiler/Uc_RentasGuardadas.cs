using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaAlquiler
{
    public partial class Uc_RentasGuardadas : UserControl
    {
        
        public Uc_RentasGuardadas()
        {
            InitializeComponent();
            AgregarData();

            string[] lineas = File.ReadAllLines("Rentas.txt");

            foreach (string linea in lineas)
            {
                string[] datos = linea.Split(',');
                if(datos.Length==4)
                dgvRentaGuardada.Rows.Add(
                    datos[0], // Cliente
                    datos[1], // Maquinaria
                    datos[2], // Dias
                    datos[3]  // Total
                );
            }
           
        }
       public void AgregarData()
        {
            dgvRentaGuardada.ColumnCount = 4;

            dgvRentaGuardada.Columns[0].Name = "Cliente";
            dgvRentaGuardada.Columns[1].Name = "Maquinaria";
            dgvRentaGuardada.Columns[2].Name = "Dias";
            dgvRentaGuardada.Columns[3].Name = "Total";
        }
    }
}
