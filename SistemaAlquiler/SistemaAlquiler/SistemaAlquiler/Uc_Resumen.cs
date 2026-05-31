using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SistemaAlquiler
{
    public partial class Uc_Resumen : UserControl
    {
        private RentaActual renta;
        private Form1 form;

        public Uc_Resumen(RentaActual renta, Form1 form)
        {
            InitializeComponent();

            this.renta = renta;
            this.form = form;

            lblCliente.Text = renta.Cliente.Nombre;

            lblMaquinaria.Text = renta.Maquinaria.Nombre;

            lblDias.Text = renta.Dias.ToString();

            lblTotal.Text = renta.Total().ToString();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("Rentas.txt", true);

            sw.WriteLine($"{renta.Cliente.Nombre},{renta.Maquinaria.Nombre},{renta.Dias},{renta.Total()}");
            sw.Close();


            MessageBox.Show("Renta guardada");
        }
    }
}
