namespace LaboratorioAM.Clientes
{
    partial class uscSolicitudes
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
            rbtnConSolicitud = new RadioButton();
            rbtnSinSolicitud = new RadioButton();
            txtNumSolicitud = new TextBox();
            lblNumeroSolicitud = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // rbtnConSolicitud
            // 
            rbtnConSolicitud.AutoSize = true;
            rbtnConSolicitud.Location = new Point(175, 15);
            rbtnConSolicitud.Name = "rbtnConSolicitud";
            rbtnConSolicitud.Size = new Size(156, 19);
            rbtnConSolicitud.TabIndex = 10;
            rbtnConSolicitud.TabStop = true;
            rbtnConSolicitud.Text = "Con numero de solicitud";
            rbtnConSolicitud.UseVisualStyleBackColor = true;
            // 
            // rbtnSinSolicitud
            // 
            rbtnSinSolicitud.AutoSize = true;
            rbtnSinSolicitud.Location = new Point(19, 15);
            rbtnSinSolicitud.Name = "rbtnSinSolicitud";
            rbtnSinSolicitud.Size = new Size(150, 19);
            rbtnSinSolicitud.TabIndex = 9;
            rbtnSinSolicitud.TabStop = true;
            rbtnSinSolicitud.Text = "Sin numero de solicitud";
            rbtnSinSolicitud.UseVisualStyleBackColor = true;
            // 
            // txtNumSolicitud
            // 
            txtNumSolicitud.Location = new Point(109, 63);
            txtNumSolicitud.Name = "txtNumSolicitud";
            txtNumSolicitud.Size = new Size(100, 23);
            txtNumSolicitud.TabIndex = 14;
            // 
            // lblNumeroSolicitud
            // 
            lblNumeroSolicitud.AutoSize = true;
            lblNumeroSolicitud.Location = new Point(25, 66);
            lblNumeroSolicitud.Name = "lblNumeroSolicitud";
            lblNumeroSolicitud.Size = new Size(78, 15);
            lblNumeroSolicitud.TabIndex = 13;
            lblNumeroSolicitud.Text = "# de solicitud";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridView1.Location = new Point(25, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(909, 219);
            dataGridView1.TabIndex = 15;
            // 
            // Column1
            // 
            Column1.HeaderText = "# Solicitud";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Nombre paciente";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Fecha Solicitud";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Estatus";
            Column4.Name = "Column4";
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(859, 348);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(75, 23);
            btnRegresar.TabIndex = 16;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // uscSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnRegresar);
            Controls.Add(dataGridView1);
            Controls.Add(txtNumSolicitud);
            Controls.Add(lblNumeroSolicitud);
            Controls.Add(rbtnConSolicitud);
            Controls.Add(rbtnSinSolicitud);
            Name = "uscSolicitudes";
            Size = new Size(970, 528);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbtnConSolicitud;
        private RadioButton rbtnSinSolicitud;
        private TextBox txtNumSolicitud;
        private Label lblNumeroSolicitud;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnRegresar;
    }
}
