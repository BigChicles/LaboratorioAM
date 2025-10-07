namespace LaboratorioAM.Clientes
{
    partial class uscRegImpResultados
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
            btnImprimir = new Button();
            txtNumSolicitud = new TextBox();
            lblNumSolicitud = new Label();
            btnBuscarSolicitud = new Button();
            dataGridView2 = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            txtSiglas = new TextBox();
            lblSiglas = new Label();
            textBox2 = new TextBox();
            lblNombreEstudio = new Label();
            textBox3 = new TextBox();
            label2 = new Label();
            textBox4 = new TextBox();
            label3 = new Label();
            btnAddResultados = new Button();
            btnImportarResultados = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // btnImprimir
            // 
            btnImprimir.BackColor = SystemColors.Control;
            btnImprimir.Location = new Point(698, 363);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(134, 23);
            btnImprimir.TabIndex = 2;
            btnImprimir.Text = "Imprimir Resultados";
            btnImprimir.UseVisualStyleBackColor = true;
            // 
            // txtNumSolicitud
            // 
            txtNumSolicitud.Location = new Point(92, 21);
            txtNumSolicitud.Name = "txtNumSolicitud";
            txtNumSolicitud.Size = new Size(100, 23);
            txtNumSolicitud.TabIndex = 4;
            // 
            // lblNumSolicitud
            // 
            lblNumSolicitud.AutoSize = true;
            lblNumSolicitud.Location = new Point(23, 24);
            lblNumSolicitud.Name = "lblNumSolicitud";
            lblNumSolicitud.Size = new Size(63, 15);
            lblNumSolicitud.TabIndex = 3;
            lblNumSolicitud.Text = "# Solicitud";
            // 
            // btnBuscarSolicitud
            // 
            btnBuscarSolicitud.Location = new Point(221, 21);
            btnBuscarSolicitud.Name = "btnBuscarSolicitud";
            btnBuscarSolicitud.Size = new Size(115, 23);
            btnBuscarSolicitud.TabIndex = 5;
            btnBuscarSolicitud.Text = "Buscar solicitud";
            btnBuscarSolicitud.UseVisualStyleBackColor = true;
            btnBuscarSolicitud.Click += btnBuscarSolicitud_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { Column4, Column5, Column7, Column6 });
            dataGridView2.Location = new Point(65, 197);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(768, 150);
            dataGridView2.TabIndex = 9;
            // 
            // Column4
            // 
            Column4.HeaderText = "Siglas";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Nombre estudio";
            Column5.Name = "Column5";
            // 
            // Column7
            // 
            Column7.HeaderText = "Valor normal";
            Column7.Name = "Column7";
            // 
            // Column6
            // 
            Column6.HeaderText = "Valor obtenido";
            Column6.Name = "Column6";
            // 
            // txtSiglas
            // 
            txtSiglas.Location = new Point(87, 115);
            txtSiglas.Name = "txtSiglas";
            txtSiglas.Size = new Size(100, 23);
            txtSiglas.TabIndex = 11;
            // 
            // lblSiglas
            // 
            lblSiglas.AutoSize = true;
            lblSiglas.Location = new Point(44, 118);
            lblSiglas.Name = "lblSiglas";
            lblSiglas.Size = new Size(37, 15);
            lblSiglas.TabIndex = 10;
            lblSiglas.Text = "Siglas";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(306, 115);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 13;
            // 
            // lblNombreEstudio
            // 
            lblNombreEstudio.AutoSize = true;
            lblNombreEstudio.Location = new Point(207, 118);
            lblNombreEstudio.Name = "lblNombreEstudio";
            lblNombreEstudio.Size = new Size(93, 15);
            lblNombreEstudio.TabIndex = 12;
            lblNombreEstudio.Text = "Nombre estudio";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(733, 115);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(643, 118);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 14;
            label2.Text = "Valor obtenido";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(513, 115);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(433, 118);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 16;
            label3.Text = "Valor normal";
            // 
            // btnAddResultados
            // 
            btnAddResultados.Location = new Point(698, 159);
            btnAddResultados.Name = "btnAddResultados";
            btnAddResultados.Size = new Size(135, 23);
            btnAddResultados.TabIndex = 18;
            btnAddResultados.Text = "Añadir resultados";
            btnAddResultados.UseVisualStyleBackColor = true;
            // 
            // btnImportarResultados
            // 
            btnImportarResultados.Location = new Point(513, 159);
            btnImportarResultados.Name = "btnImportarResultados";
            btnImportarResultados.Size = new Size(164, 23);
            btnImportarResultados.TabIndex = 19;
            btnImportarResultados.Text = "Importar Resultados de PDF";
            btnImportarResultados.UseVisualStyleBackColor = true;
            // 
            // uscRegImpResultados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnImportarResultados);
            Controls.Add(btnAddResultados);
            Controls.Add(textBox4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(lblNombreEstudio);
            Controls.Add(txtSiglas);
            Controls.Add(lblSiglas);
            Controls.Add(dataGridView2);
            Controls.Add(btnBuscarSolicitud);
            Controls.Add(txtNumSolicitud);
            Controls.Add(lblNumSolicitud);
            Controls.Add(btnImprimir);
            Name = "uscRegImpResultados";
            Size = new Size(971, 603);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button btnImprimir;
        private TextBox txtNumSolicitud;
        private Label lblNumSolicitud;
        private Button btnBuscarSolicitud;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column6;
        private TextBox txtSiglas;
        private Label lblSiglas;
        private TextBox textBox2;
        private Label lblNombreEstudio;
        private TextBox textBox3;
        private Label label2;
        private TextBox textBox4;
        private Label label3;
        private Button btnAddResultados;
        private Button btnImportarResultados;
    }
}
