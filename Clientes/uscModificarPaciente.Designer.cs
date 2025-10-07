namespace LaboratorioAM.Clientes
{
    partial class uscModificarPaciente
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
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            txtCorreoElectronico = new TextBox();
            label8 = new Label();
            txtNumTel = new TextBox();
            label7 = new Label();
            rbtnNo = new RadioButton();
            rbtnSi = new RadioButton();
            label5 = new Label();
            txtEdad = new TextBox();
            label4 = new Label();
            dtFechaNacimiento = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            txtNumPaciente = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            btnBuscar = new Button();
            dgvInfoPacientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvInfoPacientes).BeginInit();
            SuspendLayout();
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(620, 190);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 23);
            btnLimpiar.TabIndex = 36;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(497, 190);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 23);
            btnRegistrar.TabIndex = 35;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // txtCorreoElectronico
            // 
            txtCorreoElectronico.Location = new Point(599, 84);
            txtCorreoElectronico.Name = "txtCorreoElectronico";
            txtCorreoElectronico.Size = new Size(131, 23);
            txtCorreoElectronico.TabIndex = 34;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(488, 87);
            label8.Name = "label8";
            label8.Size = new Size(105, 15);
            label8.TabIndex = 33;
            label8.Text = "Correo electronico";
            // 
            // txtNumTel
            // 
            txtNumTel.Location = new Point(599, 47);
            txtNumTel.Name = "txtNumTel";
            txtNumTel.Size = new Size(131, 23);
            txtNumTel.TabIndex = 32;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(447, 50);
            label7.Name = "label7";
            label7.Size = new Size(146, 15);
            label7.TabIndex = 31;
            label7.Text = "Numero Telefono / celular";
            // 
            // rbtnNo
            // 
            rbtnNo.AutoSize = true;
            rbtnNo.Location = new Point(269, 194);
            rbtnNo.Name = "rbtnNo";
            rbtnNo.Size = new Size(41, 19);
            rbtnNo.TabIndex = 30;
            rbtnNo.TabStop = true;
            rbtnNo.Text = "No";
            rbtnNo.UseVisualStyleBackColor = true;
            // 
            // rbtnSi
            // 
            rbtnSi.AutoSize = true;
            rbtnSi.Location = new Point(229, 194);
            rbtnSi.Name = "rbtnSi";
            rbtnSi.Size = new Size(34, 19);
            rbtnSi.TabIndex = 29;
            rbtnSi.TabStop = true;
            rbtnSi.Text = "Si";
            rbtnSi.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 198);
            label5.Name = "label5";
            label5.Size = new Size(161, 15);
            label5.TabIndex = 28;
            label5.Text = "¿Cuenta con seguro popular?";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(148, 144);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(100, 23);
            txtEdad.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 152);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 26;
            label4.Text = "Edad";
            // 
            // dtFechaNacimiento
            // 
            dtFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtFechaNacimiento.Location = new Point(148, 110);
            dtFechaNacimiento.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dtFechaNacimiento.Name = "dtFechaNacimiento";
            dtFechaNacimiento.Size = new Size(100, 23);
            dtFechaNacimiento.TabIndex = 25;
            dtFechaNacimiento.Value = new DateTime(2025, 8, 6, 0, 0, 0, 0);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 116);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 24;
            label3.Text = "Fecha Nacimiento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 50);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 23;
            label2.Text = "# Paciente";
            // 
            // txtNumPaciente
            // 
            txtNumPaciente.Location = new Point(148, 42);
            txtNumPaciente.Name = "txtNumPaciente";
            txtNumPaciente.Size = new Size(100, 23);
            txtNumPaciente.TabIndex = 22;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(148, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(201, 23);
            txtNombre.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 84);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 20;
            label1.Text = "Nombre";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(254, 41);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 37;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // dgvInfoPacientes
            // 
            dgvInfoPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInfoPacientes.Location = new Point(39, 241);
            dgvInfoPacientes.Name = "dgvInfoPacientes";
            dgvInfoPacientes.Size = new Size(874, 342);
            dgvInfoPacientes.TabIndex = 38;
            // 
            // uscModificarPaciente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvInfoPacientes);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCorreoElectronico);
            Controls.Add(label8);
            Controls.Add(txtNumTel);
            Controls.Add(label7);
            Controls.Add(rbtnNo);
            Controls.Add(rbtnSi);
            Controls.Add(label5);
            Controls.Add(txtEdad);
            Controls.Add(label4);
            Controls.Add(dtFechaNacimiento);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNumPaciente);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Name = "uscModificarPaciente";
            Size = new Size(963, 615);
            ((System.ComponentModel.ISupportInitialize)dgvInfoPacientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLimpiar;
        private Button btnRegistrar;
        private TextBox txtCorreoElectronico;
        private Label label8;
        private TextBox txtNumTel;
        private Label label7;
        private RadioButton rbtnNo;
        private RadioButton rbtnSi;
        private Label label5;
        private TextBox txtEdad;
        private Label label4;
        private DateTimePicker dtFechaNacimiento;
        private Label label3;
        private Label label2;
        private TextBox txtNumPaciente;
        private TextBox txtNombre;
        private Label label1;
        private Button btnBuscar;
        private DataGridView dgvInfoPacientes;
    }
}
