namespace LaboratorioAM.Estudios
{
    partial class uscAñadirEstudio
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
            dataGridView1 = new DataGridView();
            btnAgregar = new Button();
            lblSiglas = new Label();
            txtSiglas = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            rbtnMaquilaSi = new RadioButton();
            rbtnMaquilaNo = new RadioButton();
            textBox1 = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(333, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(561, 424);
            dataGridView1.TabIndex = 0;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(224, 288);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // lblSiglas
            // 
            lblSiglas.AutoSize = true;
            lblSiglas.Location = new Point(48, 34);
            lblSiglas.Name = "lblSiglas";
            lblSiglas.Size = new Size(37, 15);
            lblSiglas.TabIndex = 3;
            lblSiglas.Text = "Siglas";
            // 
            // txtSiglas
            // 
            txtSiglas.Location = new Point(94, 34);
            txtSiglas.Name = "txtSiglas";
            txtSiglas.Size = new Size(100, 23);
            txtSiglas.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(94, 68);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 71);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(94, 108);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 111);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 9;
            label3.Text = "Precio";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(199, 234);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 237);
            label4.Name = "label4";
            label4.Size = new Size(164, 15);
            label4.TabIndex = 11;
            label4.Text = "Tiempo entrega (Dias habiles)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 193);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 13;
            label5.Text = "Maquila";
            // 
            // rbtnMaquilaSi
            // 
            rbtnMaquilaSi.AutoSize = true;
            rbtnMaquilaSi.Location = new Point(96, 191);
            rbtnMaquilaSi.Name = "rbtnMaquilaSi";
            rbtnMaquilaSi.Size = new Size(34, 19);
            rbtnMaquilaSi.TabIndex = 14;
            rbtnMaquilaSi.TabStop = true;
            rbtnMaquilaSi.Text = "Si";
            rbtnMaquilaSi.UseVisualStyleBackColor = true;
            // 
            // rbtnMaquilaNo
            // 
            rbtnMaquilaNo.AutoSize = true;
            rbtnMaquilaNo.Location = new Point(136, 191);
            rbtnMaquilaNo.Name = "rbtnMaquilaNo";
            rbtnMaquilaNo.Size = new Size(41, 19);
            rbtnMaquilaNo.TabIndex = 15;
            rbtnMaquilaNo.TabStop = true;
            rbtnMaquilaNo.Text = "No";
            rbtnMaquilaNo.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(94, 152);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 155);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 16;
            label1.Text = "Valor normal";
            // 
            // uscAñadirEstudio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(rbtnMaquilaNo);
            Controls.Add(rbtnMaquilaSi);
            Controls.Add(label5);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(txtSiglas);
            Controls.Add(lblSiglas);
            Controls.Add(btnAgregar);
            Controls.Add(dataGridView1);
            Name = "uscAñadirEstudio";
            Size = new Size(919, 623);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAgregar;
        private Label lblSiglas;
        private TextBox txtSiglas;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private Label label5;
        private RadioButton rbtnMaquilaSi;
        private RadioButton rbtnMaquilaNo;
        private TextBox textBox1;
        private Label label1;
    }
}
