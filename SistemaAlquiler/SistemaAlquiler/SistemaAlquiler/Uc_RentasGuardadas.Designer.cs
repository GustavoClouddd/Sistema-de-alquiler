namespace SistemaAlquiler
{
    partial class Uc_RentasGuardadas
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
            dgvRentaGuardada = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRentaGuardada).BeginInit();
            SuspendLayout();
            // 
            // dgvRentaGuardada
            // 
            dgvRentaGuardada.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRentaGuardada.Location = new Point(27, 49);
            dgvRentaGuardada.Name = "dgvRentaGuardada";
            dgvRentaGuardada.RowHeadersWidth = 51;
            dgvRentaGuardada.Size = new Size(376, 167);
            dgvRentaGuardada.TabIndex = 0;
            // 
            // Uc_RentasGuardadas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvRentaGuardada);
            Name = "Uc_RentasGuardadas";
            Size = new Size(465, 286);
            ((System.ComponentModel.ISupportInitialize)dgvRentaGuardada).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRentaGuardada;
    }
}
