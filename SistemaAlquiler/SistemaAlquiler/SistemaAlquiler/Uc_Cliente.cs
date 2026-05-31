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
    public partial class Uc_Cliente : UserControl
    {
        private RentaActual renta;
        private Form1 form;

        public Uc_Cliente(RentaActual renta, Form1 form)
        {
            InitializeComponent();

            this.renta = renta;
            this.form = form;
        }
        public Uc_Cliente()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNombre.Text == "")
                    throw new Exception("Ingrese nombre");

                if (txtId.Text == "")
                    throw new Exception("Ingrese ID");

                if (txtTelefono.Text == "")
                    throw new Exception("Ingrese teléfono");

                renta.Cliente = new Cliente()
                {
                    Nombre = txtNombre.Text,
                    ID = txtId.Text,
                    Telefono = txtTelefono.Text
                };

                form.AbrirUC(new Uc_Maquinaria(renta, form));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                       
            }
        }
    }
}
