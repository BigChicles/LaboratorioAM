namespace LaboratorioAM.Usuarios
{
    partial class FormUsuarios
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
            button3 = new Button();
            btn_AdmintracionUsuarios = new Button();
            btn_AltaUsuarios = new Button();
            pnlNombreEmpresa = new Panel();
            label1 = new Label();
            pnlOpciones.SuspendLayout();
            pnlNombreEmpresa.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGeneral
            // 
            pnlGeneral.BackColor = SystemColors.ControlDark;
            pnlGeneral.Dock = DockStyle.Right;
            pnlGeneral.Location = new Point(200, 0);
            pnlGeneral.Name = "pnlGeneral";
            pnlGeneral.Size = new Size(755, 595);
            pnlGeneral.TabIndex = 0;
            // 
            // pnlOpciones
            // 
            pnlOpciones.BackColor = SystemColors.ActiveCaption;
            pnlOpciones.Controls.Add(button3);
            pnlOpciones.Controls.Add(btn_AdmintracionUsuarios);
            pnlOpciones.Controls.Add(btn_AltaUsuarios);
            pnlOpciones.Controls.Add(pnlNombreEmpresa);
            pnlOpciones.Dock = DockStyle.Left;
            pnlOpciones.Location = new Point(0, 0);
            pnlOpciones.Name = "pnlOpciones";
            pnlOpciones.Size = new Size(200, 595);
            pnlOpciones.TabIndex = 1;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Bottom;
            button3.Location = new Point(0, 555);
            button3.Name = "button3";
            button3.Size = new Size(200, 40);
            button3.TabIndex = 3;
            button3.Text = "Regresar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Regresar_Principal;
            // 
            // btn_AdmintracionUsuarios
            // 
            btn_AdmintracionUsuarios.Dock = DockStyle.Top;
            btn_AdmintracionUsuarios.Location = new Point(0, 154);
            btn_AdmintracionUsuarios.Name = "btn_AdmintracionUsuarios";
            btn_AdmintracionUsuarios.Size = new Size(200, 40);
            btn_AdmintracionUsuarios.TabIndex = 2;
            btn_AdmintracionUsuarios.Text = "Administracion de usuarios";
            btn_AdmintracionUsuarios.UseVisualStyleBackColor = true;
            btn_AdmintracionUsuarios.Click += btn_AdmintracionUsuarios_Click;
            // 
            // btn_AltaUsuarios
            // 
            btn_AltaUsuarios.Dock = DockStyle.Top;
            btn_AltaUsuarios.Location = new Point(0, 114);
            btn_AltaUsuarios.Name = "btn_AltaUsuarios";
            btn_AltaUsuarios.Size = new Size(200, 40);
            btn_AltaUsuarios.TabIndex = 1;
            btn_AltaUsuarios.Text = "Alta Usuario";
            btn_AltaUsuarios.UseVisualStyleBackColor = true;
            btn_AltaUsuarios.Click += btn_AltaUsuarios_Click;
            // 
            // pnlNombreEmpresa
            // 
            pnlNombreEmpresa.BackColor = Color.RosyBrown;
            pnlNombreEmpresa.Controls.Add(label1);
            pnlNombreEmpresa.Dock = DockStyle.Top;
            pnlNombreEmpresa.Location = new Point(0, 0);
            pnlNombreEmpresa.Name = "pnlNombreEmpresa";
            pnlNombreEmpresa.Size = new Size(200, 114);
            pnlNombreEmpresa.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 45);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre Empresa";
            // 
            // FormUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 595);
            Controls.Add(pnlOpciones);
            Controls.Add(pnlGeneral);
            Name = "FormUsuarios";
            Text = "FormUsuarios";
            FormClosed += FormUsuarios_FormClosed;
            pnlOpciones.ResumeLayout(false);
            pnlNombreEmpresa.ResumeLayout(false);
            pnlNombreEmpresa.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGeneral;
        private Panel pnlOpciones;
        private Panel pnlNombreEmpresa;
        private Label label1;
        private Button btn_AdmintracionUsuarios;
        private Button btn_AltaUsuarios;
        private Button button3;
    }
}