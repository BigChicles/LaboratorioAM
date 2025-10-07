namespace LaboratorioAM.Estudios
{
    partial class FormEstudios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlGeneral = new Panel();
            pnlOpciones = new Panel();
            btnVerCatalogo = new Button();
            btnModificarEstudio = new Button();
            btnEliminarEstudio = new Button();
            btnAddEstudio = new Button();
            panel4 = new Panel();
            btnRegresar = new Button();
            pnlEmpresa = new Panel();
            label1 = new Label();
            pnlOpciones.SuspendLayout();
            panel4.SuspendLayout();
            pnlEmpresa.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGeneral
            // 
            pnlGeneral.BackColor = SystemColors.ButtonShadow;
            pnlGeneral.Location = new Point(198, 0);
            pnlGeneral.Name = "pnlGeneral";
            pnlGeneral.Size = new Size(917, 621);
            pnlGeneral.TabIndex = 0;
            // 
            // pnlOpciones
            // 
            pnlOpciones.Controls.Add(btnVerCatalogo);
            pnlOpciones.Controls.Add(btnModificarEstudio);
            pnlOpciones.Controls.Add(btnEliminarEstudio);
            pnlOpciones.Controls.Add(btnAddEstudio);
            pnlOpciones.Controls.Add(panel4);
            pnlOpciones.Controls.Add(pnlEmpresa);
            pnlOpciones.Dock = DockStyle.Left;
            pnlOpciones.Location = new Point(0, 0);
            pnlOpciones.Name = "pnlOpciones";
            pnlOpciones.Size = new Size(200, 621);
            pnlOpciones.TabIndex = 1;
            // 
            // btnVerCatalogo
            // 
            btnVerCatalogo.Dock = DockStyle.Top;
            btnVerCatalogo.Location = new Point(0, 231);
            btnVerCatalogo.Name = "btnVerCatalogo";
            btnVerCatalogo.Size = new Size(200, 40);
            btnVerCatalogo.TabIndex = 5;
            btnVerCatalogo.Text = "Ver catalogo";
            btnVerCatalogo.UseVisualStyleBackColor = true;
            btnVerCatalogo.Click += btnVerCatalogo_Click;
            // 
            // btnModificarEstudio
            // 
            btnModificarEstudio.Dock = DockStyle.Top;
            btnModificarEstudio.Location = new Point(0, 191);
            btnModificarEstudio.Name = "btnModificarEstudio";
            btnModificarEstudio.Size = new Size(200, 40);
            btnModificarEstudio.TabIndex = 4;
            btnModificarEstudio.Text = "Modificar estudio";
            btnModificarEstudio.UseVisualStyleBackColor = true;
            btnModificarEstudio.Click += btnModificarEstudio_Click;
            // 
            // btnEliminarEstudio
            // 
            btnEliminarEstudio.Dock = DockStyle.Top;
            btnEliminarEstudio.Location = new Point(0, 151);
            btnEliminarEstudio.Name = "btnEliminarEstudio";
            btnEliminarEstudio.Size = new Size(200, 40);
            btnEliminarEstudio.TabIndex = 3;
            btnEliminarEstudio.Text = "Eliminar estudio";
            btnEliminarEstudio.UseVisualStyleBackColor = true;
            btnEliminarEstudio.Click += btnEliminarEstudio_Click;
            // 
            // btnAddEstudio
            // 
            btnAddEstudio.Dock = DockStyle.Top;
            btnAddEstudio.Location = new Point(0, 111);
            btnAddEstudio.Name = "btnAddEstudio";
            btnAddEstudio.Size = new Size(200, 40);
            btnAddEstudio.TabIndex = 2;
            btnAddEstudio.Text = "Añadir estudio";
            btnAddEstudio.UseVisualStyleBackColor = true;
            btnAddEstudio.Click += btnAddEstudio_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnRegresar);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 576);
            panel4.Name = "panel4";
            panel4.Size = new Size(200, 45);
            panel4.TabIndex = 1;
            // 
            // btnRegresar
            // 
            btnRegresar.Dock = DockStyle.Fill;
            btnRegresar.Location = new Point(0, 0);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(200, 45);
            btnRegresar.TabIndex = 0;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // pnlEmpresa
            // 
            pnlEmpresa.BackColor = SystemColors.ControlDarkDark;
            pnlEmpresa.Controls.Add(label1);
            pnlEmpresa.Dock = DockStyle.Top;
            pnlEmpresa.Location = new Point(0, 0);
            pnlEmpresa.Name = "pnlEmpresa";
            pnlEmpresa.Size = new Size(200, 111);
            pnlEmpresa.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 43);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Empresa";
            // 
            // FormEstudios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 621);
            Controls.Add(pnlOpciones);
            Controls.Add(pnlGeneral);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormEstudios";
            Text = "Estudios";
            FormClosed += FormEstudios_FormClosed;
            pnlOpciones.ResumeLayout(false);
            panel4.ResumeLayout(false);
            pnlEmpresa.ResumeLayout(false);
            pnlEmpresa.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGeneral;
        private Panel pnlOpciones;
        private Button btnVerCatalogo;
        private Button btnModificarEstudio;
        private Button btnEliminarEstudio;
        private Button btnAddEstudio;
        private Panel panel4;
        private Button btnRegresar;
        private Panel pnlEmpresa;
        private Label label1;
    }
}