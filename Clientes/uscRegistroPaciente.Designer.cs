namespace LaboratorioAM.Clientes
{
    partial class uscRegistroPaciente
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
            label1 = new Label();
            txtNombre = new TextBox();
            txtNumPaciente = new TextBox();
            label2 = new Label();
            label3 = new Label();
            dtFechaNacimiento = new DateTimePicker();
            label4 = new Label();
            txtEdad = new TextBox();
            label5 = new Label();
            rbtnSi = new RadioButton();
            rbtnNo = new RadioButton();
            txtNumTel = new TextBox();
            label7 = new Label();
            txtCorreoElectronico = new TextBox();
            label8 = new Label();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 84);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(150, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(201, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtNumPaciente
            // 
            txtNumPaciente.Location = new Point(150, 42);
            txtNumPaciente.Name = "txtNumPaciente";
            txtNumPaciente.Size = new Size(100, 23);
            txtNumPaciente.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 50);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 3;
            label2.Text = "# Paciente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 116);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 4;
            label3.Text = "Fecha Nacimiento";
            // 
            // dtFechaNacimiento
            // 
            dtFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtFechaNacimiento.Location = new Point(150, 110);
            dtFechaNacimiento.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dtFechaNacimiento.Name = "dtFechaNacimiento";
            dtFechaNacimiento.Size = new Size(100, 23);
            dtFechaNacimiento.TabIndex = 6;
            dtFechaNacimiento.Value = new DateTime(2025, 8, 6, 0, 0, 0, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 152);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 7;
            label4.Text = "Edad";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(150, 144);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(100, 23);
            txtEdad.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 198);
            label5.Name = "label5";
            label5.Size = new Size(161, 15);
            label5.TabIndex = 9;
            label5.Text = "¿Cuenta con seguro popular?";
            // 
            // rbtnSi
            // 
            rbtnSi.AutoSize = true;
            rbtnSi.Location = new Point(231, 194);
            rbtnSi.Name = "rbtnSi";
            rbtnSi.Size = new Size(34, 19);
            rbtnSi.TabIndex = 10;
            rbtnSi.TabStop = true;
            rbtnSi.Text = "Si";
            rbtnSi.UseVisualStyleBackColor = true;
            // 
            // rbtnNo
            // 
            rbtnNo.AutoSize = true;
            rbtnNo.Location = new Point(271, 194);
            rbtnNo.Name = "rbtnNo";
            rbtnNo.Size = new Size(41, 19);
            rbtnNo.TabIndex = 11;
            rbtnNo.TabStop = true;
            rbtnNo.Text = "No";
            rbtnNo.UseVisualStyleBackColor = true;
            // 
            // txtNumTel
            // 
            txtNumTel.Location = new Point(601, 47);
            txtNumTel.Name = "txtNumTel";
            txtNumTel.Size = new Size(131, 23);
            txtNumTel.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(449, 50);
            label7.Name = "label7";
            label7.Size = new Size(146, 15);
            label7.TabIndex = 14;
            label7.Text = "Numero Telefono / celular";
            // 
            // txtCorreoElectronico
            // 
            txtCorreoElectronico.Location = new Point(601, 84);
            txtCorreoElectronico.Name = "txtCorreoElectronico";
            txtCorreoElectronico.Size = new Size(131, 23);
            txtCorreoElectronico.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(490, 87);
            label8.Name = "label8";
            label8.Size = new Size(105, 15);
            label8.TabIndex = 16;
            label8.Text = "Correo electronico";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(440, 196);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(110, 23);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(556, 196);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 23);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // uscRegistroPaciente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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
            Name = "uscRegistroPaciente";
            Size = new Size(1024, 638);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private TextBox txtNumPaciente;
        private Label label2;
        private Label label3;
        private DateTimePicker dtFechaNacimiento;
        private Label label4;
        private TextBox txtEdad;
        private Label label5;
        private RadioButton rbtnSi;
        private RadioButton rbtnNo;
        private TextBox txtNumTel;
        private Label label7;
        private TextBox txtCorreoElectronico;
        private Label label8;
        private Button btnRegistrar;
        private Button btnLimpiar;
    }
}
