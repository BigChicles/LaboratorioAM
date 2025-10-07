namespace LaboratorioAM.Clientes
{
    partial class uscRegImpEstudios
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
            btnGuardarSolicitud = new Button();
            btnBuscar = new Button();
            lblNumPaciente = new Label();
            txtNumPaciente = new TextBox();
            txtNombrePaciente = new TextBox();
            lblNombrePaciente = new Label();
            dataGridView1 = new DataGridView();
            column1 = new DataGridViewTextBoxColumn();
            column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            lblNombreEstudio = new Label();
            textBox2 = new TextBox();
            btnBuscarEstudio = new Button();
            btnAñadirEstudio = new Button();
            label2 = new Label();
            dataGridView2 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            btnEliminarEstudio = new Button();
            btnLimpiarEstudios = new Button();
            txtTiempoEntrega = new TextBox();
            lblEntrega = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            rbtnUnPagoNo = new RadioButton();
            rbtnUnPagoSi = new RadioButton();
            label5 = new Label();
            txtRestante = new TextBox();
            lblRestante = new Label();
            lblNumSolicitud = new Label();
            txtNumSolicitud = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // btnGuardarSolicitud
            // 
            btnGuardarSolicitud.Location = new Point(362, 460);
            btnGuardarSolicitud.Name = "btnGuardarSolicitud";
            btnGuardarSolicitud.Size = new Size(75, 23);
            btnGuardarSolicitud.TabIndex = 1;
            btnGuardarSolicitud.Text = "Guardar solicitud";
            btnGuardarSolicitud.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(249, 58);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(123, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar Paciente";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // lblNumPaciente
            // 
            lblNumPaciente.AutoSize = true;
            lblNumPaciente.Location = new Point(60, 34);
            lblNumPaciente.Name = "lblNumPaciente";
            lblNumPaciente.Size = new Size(62, 15);
            lblNumPaciente.TabIndex = 2;
            lblNumPaciente.Text = "# Paciente";
            // 
            // txtNumPaciente
            // 
            txtNumPaciente.Location = new Point(128, 30);
            txtNumPaciente.Name = "txtNumPaciente";
            txtNumPaciente.Size = new Size(100, 23);
            txtNumPaciente.TabIndex = 5;
            // 
            // txtNombrePaciente
            // 
            txtNombrePaciente.Location = new Point(128, 59);
            txtNombrePaciente.Name = "txtNombrePaciente";
            txtNombrePaciente.Size = new Size(100, 23);
            txtNombrePaciente.TabIndex = 7;
            // 
            // lblNombrePaciente
            // 
            lblNombrePaciente.AutoSize = true;
            lblNombrePaciente.Location = new Point(23, 62);
            lblNombrePaciente.Name = "lblNombrePaciente";
            lblNombrePaciente.Size = new Size(99, 15);
            lblNombrePaciente.TabIndex = 6;
            lblNombrePaciente.Text = "Nombre Paciente";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { column1, column2, Column3 });
            dataGridView1.Location = new Point(23, 178);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(453, 150);
            dataGridView1.TabIndex = 8;
            // 
            // column1
            // 
            column1.HeaderText = "Siglas";
            column1.Name = "column1";
            // 
            // column2
            // 
            column2.HeaderText = "Nombre estudio";
            column2.Name = "column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Precio";
            Column3.Name = "Column3";
            // 
            // lblNombreEstudio
            // 
            lblNombreEstudio.AutoSize = true;
            lblNombreEstudio.Location = new Point(23, 138);
            lblNombreEstudio.Name = "lblNombreEstudio";
            lblNombreEstudio.Size = new Size(153, 15);
            lblNombreEstudio.TabIndex = 9;
            lblNombreEstudio.Text = "Siglas o nombre del estudio";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(182, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(141, 23);
            textBox2.TabIndex = 10;
            // 
            // btnBuscarEstudio
            // 
            btnBuscarEstudio.Location = new Point(329, 135);
            btnBuscarEstudio.Name = "btnBuscarEstudio";
            btnBuscarEstudio.Size = new Size(75, 23);
            btnBuscarEstudio.TabIndex = 11;
            btnBuscarEstudio.Text = "Agregar estudio";
            btnBuscarEstudio.UseVisualStyleBackColor = true;
            // 
            // btnAñadirEstudio
            // 
            btnAñadirEstudio.Location = new Point(410, 135);
            btnAñadirEstudio.Name = "btnAñadirEstudio";
            btnAñadirEstudio.Size = new Size(66, 23);
            btnAñadirEstudio.TabIndex = 12;
            btnAñadirEstudio.Text = "Añadir estudio";
            btnAñadirEstudio.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(496, 138);
            label2.Name = "label2";
            label2.Size = new Size(128, 15);
            label2.TabIndex = 14;
            label2.Text = "Estudios seleccionados";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridView2.Location = new Point(496, 178);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(453, 150);
            dataGridView2.TabIndex = 13;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Siglas";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Nombre estudio";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Precio";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // btnEliminarEstudio
            // 
            btnEliminarEstudio.Location = new Point(738, 138);
            btnEliminarEstudio.Name = "btnEliminarEstudio";
            btnEliminarEstudio.Size = new Size(138, 23);
            btnEliminarEstudio.TabIndex = 15;
            btnEliminarEstudio.Text = "Eliminar estudio";
            btnEliminarEstudio.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarEstudios
            // 
            btnLimpiarEstudios.Location = new Point(882, 138);
            btnLimpiarEstudios.Name = "btnLimpiarEstudios";
            btnLimpiarEstudios.Size = new Size(67, 23);
            btnLimpiarEstudios.TabIndex = 16;
            btnLimpiarEstudios.Text = "Limpiar";
            btnLimpiarEstudios.UseVisualStyleBackColor = true;
            // 
            // txtTiempoEntrega
            // 
            txtTiempoEntrega.Location = new Point(197, 379);
            txtTiempoEntrega.Name = "txtTiempoEntrega";
            txtTiempoEntrega.Size = new Size(100, 23);
            txtTiempoEntrega.TabIndex = 18;
            // 
            // lblEntrega
            // 
            lblEntrega.AutoSize = true;
            lblEntrega.Location = new Point(32, 382);
            lblEntrega.Name = "lblEntrega";
            lblEntrega.Size = new Size(159, 15);
            lblEntrega.TabIndex = 17;
            lblEntrega.Text = "Tiempo estimado de entrega";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(197, 418);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(124, 421);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 19;
            label3.Text = "Precio total";
            // 
            // rbtnUnPagoNo
            // 
            rbtnUnPagoNo.AutoSize = true;
            rbtnUnPagoNo.Location = new Point(354, 422);
            rbtnUnPagoNo.Name = "rbtnUnPagoNo";
            rbtnUnPagoNo.Size = new Size(41, 19);
            rbtnUnPagoNo.TabIndex = 21;
            rbtnUnPagoNo.TabStop = true;
            rbtnUnPagoNo.Text = "No";
            rbtnUnPagoNo.UseVisualStyleBackColor = true;
            // 
            // rbtnUnPagoSi
            // 
            rbtnUnPagoSi.AutoSize = true;
            rbtnUnPagoSi.Location = new Point(314, 422);
            rbtnUnPagoSi.Name = "rbtnUnPagoSi";
            rbtnUnPagoSi.Size = new Size(34, 19);
            rbtnUnPagoSi.TabIndex = 22;
            rbtnUnPagoSi.TabStop = true;
            rbtnUnPagoSi.Text = "Si";
            rbtnUnPagoSi.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(314, 399);
            label5.Name = "label5";
            label5.Size = new Size(123, 15);
            label5.TabIndex = 24;
            label5.Text = "Pago en una exibicion";
            // 
            // txtRestante
            // 
            txtRestante.Location = new Point(197, 457);
            txtRestante.Name = "txtRestante";
            txtRestante.ReadOnly = true;
            txtRestante.Size = new Size(100, 23);
            txtRestante.TabIndex = 26;
            // 
            // lblRestante
            // 
            lblRestante.AutoSize = true;
            lblRestante.Location = new Point(139, 460);
            lblRestante.Name = "lblRestante";
            lblRestante.Size = new Size(52, 15);
            lblRestante.TabIndex = 25;
            lblRestante.Text = "Restante";
            // 
            // lblNumSolicitud
            // 
            lblNumSolicitud.AutoSize = true;
            lblNumSolicitud.Location = new Point(59, 91);
            lblNumSolicitud.Name = "lblNumSolicitud";
            lblNumSolicitud.Size = new Size(63, 15);
            lblNumSolicitud.TabIndex = 27;
            lblNumSolicitud.Text = "# Solicitud";
            // 
            // txtNumSolicitud
            // 
            txtNumSolicitud.Location = new Point(128, 88);
            txtNumSolicitud.Name = "txtNumSolicitud";
            txtNumSolicitud.ReadOnly = true;
            txtNumSolicitud.Size = new Size(100, 23);
            txtNumSolicitud.TabIndex = 28;
            // 
            // uscRegImpEstudios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtNumSolicitud);
            Controls.Add(lblNumSolicitud);
            Controls.Add(txtRestante);
            Controls.Add(lblRestante);
            Controls.Add(label5);
            Controls.Add(rbtnUnPagoSi);
            Controls.Add(rbtnUnPagoNo);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(txtTiempoEntrega);
            Controls.Add(lblEntrega);
            Controls.Add(btnLimpiarEstudios);
            Controls.Add(btnEliminarEstudio);
            Controls.Add(label2);
            Controls.Add(dataGridView2);
            Controls.Add(btnAñadirEstudio);
            Controls.Add(btnBuscarEstudio);
            Controls.Add(textBox2);
            Controls.Add(lblNombreEstudio);
            Controls.Add(dataGridView1);
            Controls.Add(txtNombrePaciente);
            Controls.Add(lblNombrePaciente);
            Controls.Add(txtNumPaciente);
            Controls.Add(btnBuscar);
            Controls.Add(lblNumPaciente);
            Controls.Add(btnGuardarSolicitud);
            Name = "uscRegImpEstudios";
            Size = new Size(968, 596);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGuardarSolicitud;
        private Button btnBuscar;
        private Label lblNumPaciente;
        private TextBox txtNumPaciente;
        private TextBox txtNombrePaciente;
        private Label lblNombrePaciente;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn column1;
        private DataGridViewTextBoxColumn column2;
        private DataGridViewTextBoxColumn Column3;
        private Label lblNombreEstudio;
        private TextBox textBox2;
        private Button btnBuscarEstudio;
        private Button btnAñadirEstudio;
        private Label label2;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private Button btnEliminarEstudio;
        private Button btnLimpiarEstudios;
        private TextBox txtTiempoEntrega;
        private Label lblEntrega;
        private TextBox textBox3;
        private Label label3;
        private RadioButton rbtnUnPagoNo;
        private RadioButton rbtnUnPagoSi;
        private Label label5;
        private TextBox txtRestante;
        private Label lblRestante;
        private Label lblNumSolicitud;
        private TextBox txtNumSolicitud;
    }
}
