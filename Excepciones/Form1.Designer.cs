namespace Excepciones
{
    partial class FormExcepciones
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txbCantidad = new System.Windows.Forms.TextBox();
            this.btnDolares = new System.Windows.Forms.Button();
            this.btnBolivares = new System.Windows.Forms.Button();
            this.btnYenes = new System.Windows.Forms.Button();
            this.btnEuros = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(109, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "CASA DE CAMBIO PANDAX";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pesos Mexicanos (MXN)";
            // 
            // txbCantidad
            // 
            this.txbCantidad.Location = new System.Drawing.Point(192, 106);
            this.txbCantidad.Name = "txbCantidad";
            this.txbCantidad.Size = new System.Drawing.Size(100, 20);
            this.txbCantidad.TabIndex = 2;
            // 
            // btnDolares
            // 
            this.btnDolares.Location = new System.Drawing.Point(12, 162);
            this.btnDolares.Name = "btnDolares";
            this.btnDolares.Size = new System.Drawing.Size(75, 23);
            this.btnDolares.TabIndex = 3;
            this.btnDolares.Text = "Dolares";
            this.btnDolares.UseVisualStyleBackColor = true;
            this.btnDolares.Click += new System.EventHandler(this.btnDolares_Click);
            // 
            // btnBolivares
            // 
            this.btnBolivares.Location = new System.Drawing.Point(103, 162);
            this.btnBolivares.Name = "btnBolivares";
            this.btnBolivares.Size = new System.Drawing.Size(75, 23);
            this.btnBolivares.TabIndex = 4;
            this.btnBolivares.Text = "Bolivares";
            this.btnBolivares.UseVisualStyleBackColor = true;
            this.btnBolivares.Click += new System.EventHandler(this.btnBolivares_Click);
            // 
            // btnYenes
            // 
            this.btnYenes.Location = new System.Drawing.Point(192, 162);
            this.btnYenes.Name = "btnYenes";
            this.btnYenes.Size = new System.Drawing.Size(75, 23);
            this.btnYenes.TabIndex = 5;
            this.btnYenes.Text = "Yenes";
            this.btnYenes.UseVisualStyleBackColor = true;
            this.btnYenes.Click += new System.EventHandler(this.btnYenes_Click);
            // 
            // btnEuros
            // 
            this.btnEuros.Location = new System.Drawing.Point(284, 162);
            this.btnEuros.Name = "btnEuros";
            this.btnEuros.Size = new System.Drawing.Size(75, 23);
            this.btnEuros.TabIndex = 6;
            this.btnEuros.Text = "Euros";
            this.btnEuros.UseVisualStyleBackColor = true;
            this.btnEuros.Click += new System.EventHandler(this.btnEuros_Click);
            // 
            // FormExcepciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 259);
            this.Controls.Add(this.btnEuros);
            this.Controls.Add(this.btnYenes);
            this.Controls.Add(this.btnBolivares);
            this.Controls.Add(this.btnDolares);
            this.Controls.Add(this.txbCantidad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormExcepciones";
            this.Text = "Excepciones";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbCantidad;
        private System.Windows.Forms.Button btnDolares;
        private System.Windows.Forms.Button btnBolivares;
        private System.Windows.Forms.Button btnYenes;
        private System.Windows.Forms.Button btnEuros;
    }
}

