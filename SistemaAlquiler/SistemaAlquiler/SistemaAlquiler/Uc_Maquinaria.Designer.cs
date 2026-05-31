namespace SistemaAlquiler
{
    partial class Uc_Maquinaria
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
            cbMaquinaria = new ComboBox();
            nudDias = new NumericUpDown();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // cbMaquinaria
            // 
            cbMaquinaria.FormattingEnabled = true;
            cbMaquinaria.Location = new Point(156, 89);
            cbMaquinaria.Name = "cbMaquinaria";
            cbMaquinaria.Size = new Size(182, 33);
            cbMaquinaria.TabIndex = 0;
            // 
            // nudDias
            // 
            nudDias.Location = new Point(156, 157);
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(180, 31);
            nudDias.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(111, 259);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "Siguiente";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 92);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 3;
            label1.Text = "Maquinaria:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 159);
            label2.Name = "label2";
            label2.Size = new Size(124, 25);
            label2.TabIndex = 4;
            label2.Text = "Dias de Renta:";
            // 
            // Uc_Maquinaria
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(nudDias);
            Controls.Add(cbMaquinaria);
            Name = "Uc_Maquinaria";
            Size = new Size(381, 356);
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbMaquinaria;
        private NumericUpDown nudDias;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}
