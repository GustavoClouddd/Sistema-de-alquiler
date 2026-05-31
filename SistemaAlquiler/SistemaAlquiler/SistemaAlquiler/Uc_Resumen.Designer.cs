namespace SistemaAlquiler
{
    partial class Uc_Resumen
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblCliente = new Label();
            lblMaquinaria = new Label();
            lblDias = new Label();
            lblTotal = new Label();
            btnGuardar = new Button();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(160, 60);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(59, 25);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "label1";
            // 
            // lblMaquinaria
            // 
            lblMaquinaria.AutoSize = true;
            lblMaquinaria.Location = new Point(160, 113);
            lblMaquinaria.Name = "lblMaquinaria";
            lblMaquinaria.Size = new Size(59, 25);
            lblMaquinaria.TabIndex = 1;
            lblMaquinaria.Text = "label2";
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(160, 169);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(59, 25);
            lblDias.TabIndex = 2;
            lblDias.Text = "label3";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(160, 229);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 25);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "label4";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(61, 305);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(112, 34);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 166);
            label2.Name = "label2";
            label2.Size = new Size(124, 25);
            label2.TabIndex = 6;
            label2.Text = "Dias de Renta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 113);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 5;
            label1.Text = "Maquinaria:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 60);
            label3.Name = "label3";
            label3.Size = new Size(82, 25);
            label3.TabIndex = 7;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(88, 229);
            label4.Name = "label4";
            label4.Size = new Size(53, 25);
            label4.TabIndex = 8;
            label4.Text = "Total:";
            // 
            // Uc_Resumen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGuardar);
            Controls.Add(lblTotal);
            Controls.Add(lblDias);
            Controls.Add(lblMaquinaria);
            Controls.Add(lblCliente);
            Name = "Uc_Resumen";
            Size = new Size(261, 385);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private Label lblMaquinaria;
        private Label lblDias;
        private Label lblTotal;
        private Button btnGuardar;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
    }
}
