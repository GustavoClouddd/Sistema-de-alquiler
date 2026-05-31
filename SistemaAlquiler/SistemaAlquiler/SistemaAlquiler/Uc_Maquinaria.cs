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
    public partial class Uc_Maquinaria : UserControl
    {
        private RentaActual renta;
        private Form1 form;

        public Uc_Maquinaria(RentaActual renta, Form1 form)
        {
            InitializeComponent();

            this.renta = renta;
            this.form = form;

            cbMaquinaria.Items.Add("Grua");
            cbMaquinaria.Items.Add("Montacargas");
            cbMaquinaria.Items.Add("Excavadora");
        }
        public Uc_Maquinaria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbMaquinaria.Text == "Grua")
            {
                renta.Maquinaria = new Grua()
                {
                    Nombre = "Grua Titan",
                    TarifaDiaria = 2500
                };
            }

            else if (cbMaquinaria.Text == "Montacargas")
            {
                renta.Maquinaria = new Montacargas()
                {
                    Nombre = "Montacargas Toyota",
                    TarifaDiaria = 1800
                };
            }

            else
            {
                renta.Maquinaria = new Excavadora()
                {
                    Nombre = "Excavadora CAT",
                    TarifaDiaria = 4000
                };
            }

            renta.Dias = (int)nudDias.Value;

            form.AbrirUC(new Uc_Resumen(renta, form));
        }
    }
}
