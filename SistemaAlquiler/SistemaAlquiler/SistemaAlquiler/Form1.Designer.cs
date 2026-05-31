namespace SistemaAlquiler
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnRentasGuardadas = new Button();
            btnResumen = new Button();
            btnMaquinaria = new Button();
            button1 = new Button();
            panelContenedor = new Panel();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.DarkSlateGray;
            panelMenu.Controls.Add(btnRentasGuardadas);
            panelMenu.Controls.Add(btnResumen);
            panelMenu.Controls.Add(btnMaquinaria);
            panelMenu.Controls.Add(button1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(2);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(200, 360);
            panelMenu.TabIndex = 0;
            panelMenu.Paint += panelMenu_Paint;
            // 
            // btnRentasGuardadas
            // 
            btnRentasGuardadas.Location = new Point(48, 217);
            btnRentasGuardadas.Margin = new Padding(2);
            btnRentasGuardadas.Name = "btnRentasGuardadas";
            btnRentasGuardadas.Size = new Size(107, 49);
            btnRentasGuardadas.TabIndex = 3;
            btnRentasGuardadas.Text = "Rentas Guardadas";
            btnRentasGuardadas.UseVisualStyleBackColor = true;
            btnRentasGuardadas.Click += btnRentasGuardadas_Click;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(48, 171);
            btnResumen.Margin = new Padding(2);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(107, 27);
            btnResumen.TabIndex = 2;
            btnResumen.Text = "Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnMaquinaria
            // 
            btnMaquinaria.Location = new Point(48, 127);
            btnMaquinaria.Margin = new Padding(2);
            btnMaquinaria.Name = "btnMaquinaria";
            btnMaquinaria.Size = new Size(107, 27);
            btnMaquinaria.TabIndex = 1;
            btnMaquinaria.Text = "Maquinaria";
            btnMaquinaria.UseVisualStyleBackColor = true;
            btnMaquinaria.Click += btnMaquinaria_Click;
            // 
            // button1
            // 
            button1.Location = new Point(48, 76);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(107, 27);
            button1.TabIndex = 0;
            button1.Text = "Cliente";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = Color.WhiteSmoke;
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(200, 0);
            panelContenedor.Margin = new Padding(2);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(440, 360);
            panelContenedor.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(panelContenedor);
            Controls.Add(panelMenu);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Button button1;
        private Panel panelContenedor;
        private Button btnMaquinaria;
        private Button btnResumen;
        private Button btnRentasGuardadas;
    }
}
