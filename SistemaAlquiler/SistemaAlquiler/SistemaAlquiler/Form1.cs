namespace SistemaAlquiler
{
    public partial class Form1 : Form
    {
        public RentaActual renta = new RentaActual();
        public Form1()
        {
            InitializeComponent();
        }
        public void AbrirUC(UserControl uc)
        {
            panelContenedor.Controls.Clear();

            uc.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(uc);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirUC(new Uc_Cliente(renta, this));
        }

        private void btnMaquinaria_Click(object sender, EventArgs e)
        {
            AbrirUC(new Uc_Maquinaria(renta, this));
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            AbrirUC(new Uc_Resumen(renta, this));
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRentasGuardadas_Click(object sender, EventArgs e)
        {
            AbrirUC(new Uc_RentasGuardadas());
        }
    }
}
