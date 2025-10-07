namespace LaboratorioAM.Usuarios
{
    partial class uscAdministracionUsuarios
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
            txtNomUsuario = new TextBox();
            label2 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            Usuario = new DataGridViewTextBoxColumn();
            Estatus = new DataGridViewTextBoxColumn();
            Ultima_Modificacion = new DataGridViewTextBoxColumn();
            btn_Modificar = new Button();
            btn_Bloquear = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            cb_TipoUsuario = new ComboBox();
            btn_Habilitar = new Button();
            btn_Eliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtNomUsuario
            // 
            txtNomUsuario.Location = new Point(137, 51);
            txtNomUsuario.Name = "txtNomUsuario";
            txtNomUsuario.Size = new Size(178, 23);
            txtNomUsuario.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 54);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 2;
            label2.Text = "Nombre Usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 112);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 6;
            label4.Text = "Tipo Usuario";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Usuario, Estatus, Ultima_Modificacion });
            dataGridView1.Location = new Point(362, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(618, 367);
            dataGridView1.TabIndex = 8;
            // 
            // Usuario
            // 
            Usuario.HeaderText = "Nombre Usuario";
            Usuario.Name = "Usuario";
            // 
            // Estatus
            // 
            Estatus.HeaderText = "Estatus";
            Estatus.Name = "Estatus";
            // 
            // Ultima_Modificacion
            // 
            Ultima_Modificacion.HeaderText = "Fecha ultima modificacion";
            Ultima_Modificacion.Name = "Ultima_Modificacion";
            // 
            // btn_Modificar
            // 
            btn_Modificar.Location = new Point(524, 419);
            btn_Modificar.Name = "btn_Modificar";
            btn_Modificar.Size = new Size(75, 23);
            btn_Modificar.TabIndex = 11;
            btn_Modificar.Text = "Modificar";
            btn_Modificar.UseVisualStyleBackColor = true;
            // 
            // btn_Bloquear
            // 
            btn_Bloquear.Location = new Point(443, 419);
            btn_Bloquear.Name = "btn_Bloquear";
            btn_Bloquear.Size = new Size(75, 23);
            btn_Bloquear.TabIndex = 12;
            btn_Bloquear.Text = "Bloquear";
            btn_Bloquear.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(137, 80);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(178, 23);
            textBox1.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 83);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 13;
            label1.Text = "Estatus";
            // 
            // cb_TipoUsuario
            // 
            cb_TipoUsuario.FormattingEnabled = true;
            cb_TipoUsuario.Location = new Point(137, 109);
            cb_TipoUsuario.Name = "cb_TipoUsuario";
            cb_TipoUsuario.Size = new Size(178, 23);
            cb_TipoUsuario.TabIndex = 15;
            // 
            // btn_Habilitar
            // 
            btn_Habilitar.Location = new Point(362, 419);
            btn_Habilitar.Name = "btn_Habilitar";
            btn_Habilitar.Size = new Size(75, 23);
            btn_Habilitar.TabIndex = 16;
            btn_Habilitar.Text = "Habilitar";
            btn_Habilitar.UseVisualStyleBackColor = true;
            // 
            // btn_Eliminar
            // 
            btn_Eliminar.Location = new Point(605, 419);
            btn_Eliminar.Name = "btn_Eliminar";
            btn_Eliminar.Size = new Size(75, 23);
            btn_Eliminar.TabIndex = 17;
            btn_Eliminar.Text = "Eliminar";
            btn_Eliminar.UseVisualStyleBackColor = true;
            // 
            // uscAdministracionUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_Eliminar);
            Controls.Add(btn_Habilitar);
            Controls.Add(cb_TipoUsuario);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(btn_Bloquear);
            Controls.Add(btn_Modificar);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(txtNomUsuario);
            Controls.Add(label2);
            Name = "uscAdministracionUsuarios";
            Size = new Size(1018, 621);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtNomUsuario;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private Label label4;
        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Usuario;
        private DataGridViewTextBoxColumn Estatus;
        private DataGridViewTextBoxColumn Ultima_Modificacion;
        private Button btn_Habilitar;
        private Button btn_Modificar;
        private Button button3;
        private Button btn_Bloquear;
        private TextBox textBox1;
        private Label label1;
        private ComboBox cb_TipoUsuario;
        private Button btn_Eliminar;
    }
}
