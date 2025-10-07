namespace LaboratorioAM.Clientes
{
    partial class FormPaciente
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            pnl_ClienteOpciones = new Panel();
            btnRegImpResultados = new Button();
            btnSolicitud = new Button();
            btnRegImpEstudios = new Button();
            btnModificar = new Button();
            btnRegistrar = new Button();
            pnlRegresoPrincipal = new Panel();
            btnRegresar_Principal = new Button();
            pnlNombreEmpresa = new Panel();
            lblNombreEmpresa = new Label();
            pnlGeneral = new Panel();
            panel1.SuspendLayout();
            pnl_ClienteOpciones.SuspendLayout();
            pnlRegresoPrincipal.SuspendLayout();
            pnlNombreEmpresa.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Dock = DockStyle.Right;
            flowLayoutPanel1.Location = new Point(1331, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 660);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(pnl_ClienteOpciones);
            panel1.Controls.Add(pnlRegresoPrincipal);
            panel1.Controls.Add(pnlNombreEmpresa);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 660);
            panel1.TabIndex = 1;
            // 
            // pnl_ClienteOpciones
            // 
            pnl_ClienteOpciones.Controls.Add(btnRegImpResultados);
            pnl_ClienteOpciones.Controls.Add(btnSolicitud);
            pnl_ClienteOpciones.Controls.Add(btnRegImpEstudios);
            pnl_ClienteOpciones.Controls.Add(btnModificar);
            pnl_ClienteOpciones.Controls.Add(btnRegistrar);
            pnl_ClienteOpciones.Dock = DockStyle.Fill;
            pnl_ClienteOpciones.Location = new Point(0, 134);
            pnl_ClienteOpciones.Name = "pnl_ClienteOpciones";
            pnl_ClienteOpciones.Size = new Size(200, 479);
            pnl_ClienteOpciones.TabIndex = 2;
            // 
            // btnRegImpResultados
            // 
            btnRegImpResultados.Dock = DockStyle.Top;
            btnRegImpResultados.Location = new Point(0, 160);
            btnRegImpResultados.Name = "btnRegImpResultados";
            btnRegImpResultados.Size = new Size(200, 43);
            btnRegImpResultados.TabIndex = 3;
            btnRegImpResultados.Text = "Registro e impresion de resultados";
            btnRegImpResultados.UseVisualStyleBackColor = true;
            btnRegImpResultados.Click += btnRegImpResultados_Click;
            // 
            // btnSolicitud
            // 
            btnSolicitud.Dock = DockStyle.Top;
            btnSolicitud.Location = new Point(0, 120);
            btnSolicitud.Name = "btnSolicitud";
            btnSolicitud.Size = new Size(200, 40);
            btnSolicitud.TabIndex = 3;
            btnSolicitud.Text = "Solicitudes";
            btnSolicitud.UseVisualStyleBackColor = true;
            btnSolicitud.Click += btnSolicitud_Click;
            // 
            // btnRegImpEstudios
            // 
            btnRegImpEstudios.Dock = DockStyle.Top;
            btnRegImpEstudios.Location = new Point(0, 80);
            btnRegImpEstudios.Name = "btnRegImpEstudios";
            btnRegImpEstudios.Size = new Size(200, 40);
            btnRegImpEstudios.TabIndex = 2;
            btnRegImpEstudios.Text = "Registro e impresion de estudios";
            btnRegImpEstudios.UseVisualStyleBackColor = true;
            btnRegImpEstudios.Click += btnRegImpEstudios_Click;
            // 
            // btnModificar
            // 
            btnModificar.Dock = DockStyle.Top;
            btnModificar.Location = new Point(0, 40);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(200, 40);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar Paciente";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Dock = DockStyle.Top;
            btnRegistrar.Location = new Point(0, 0);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(200, 40);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar Paciente";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // pnlRegresoPrincipal
            // 
            pnlRegresoPrincipal.BackColor = SystemColors.ButtonFace;
            pnlRegresoPrincipal.Controls.Add(btnRegresar_Principal);
            pnlRegresoPrincipal.Dock = DockStyle.Bottom;
            pnlRegresoPrincipal.Location = new Point(0, 613);
            pnlRegresoPrincipal.Name = "pnlRegresoPrincipal";
            pnlRegresoPrincipal.Size = new Size(200, 47);
            pnlRegresoPrincipal.TabIndex = 1;
            pnlRegresoPrincipal.Click += Regresar_Principal;
            // 
            // btnRegresar_Principal
            // 
            btnRegresar_Principal.Dock = DockStyle.Fill;
            btnRegresar_Principal.Location = new Point(0, 0);
            btnRegresar_Principal.Name = "btnRegresar_Principal";
            btnRegresar_Principal.Size = new Size(200, 47);
            btnRegresar_Principal.TabIndex = 0;
            btnRegresar_Principal.Text = "Regresar";
            btnRegresar_Principal.UseVisualStyleBackColor = true;
            btnRegresar_Principal.Click += Regresar_Principal;
            // 
            // pnlNombreEmpresa
            // 
            pnlNombreEmpresa.BackColor = SystemColors.ButtonFace;
            pnlNombreEmpresa.Controls.Add(lblNombreEmpresa);
            pnlNombreEmpresa.Dock = DockStyle.Top;
            pnlNombreEmpresa.Location = new Point(0, 0);
            pnlNombreEmpresa.Name = "pnlNombreEmpresa";
            pnlNombreEmpresa.Size = new Size(200, 134);
            pnlNombreEmpresa.TabIndex = 0;
            // 
            // lblNombreEmpresa
            // 
            lblNombreEmpresa.AutoSize = true;
            lblNombreEmpresa.Location = new Point(47, 57);
            lblNombreEmpresa.Name = "lblNombreEmpresa";
            lblNombreEmpresa.Size = new Size(99, 15);
            lblNombreEmpresa.TabIndex = 0;
            lblNombreEmpresa.Text = "Nombre empresa";
            // 
            // pnlGeneral
            // 
            pnlGeneral.BackColor = SystemColors.AppWorkspace;
            pnlGeneral.Dock = DockStyle.Fill;
            pnlGeneral.Location = new Point(200, 0);
            pnlGeneral.Name = "pnlGeneral";
            pnlGeneral.Size = new Size(1131, 660);
            pnlGeneral.TabIndex = 2;
            // 
            // FormPaciente
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1331, 660);
            Controls.Add(pnlGeneral);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Name = "FormPaciente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_RegistroCliente";
            FormClosed += Form_RegistroCliente_FormClosed;
            panel1.ResumeLayout(false);
            pnl_ClienteOpciones.ResumeLayout(false);
            pnlRegresoPrincipal.ResumeLayout(false);
            pnlNombreEmpresa.ResumeLayout(false);
            pnlNombreEmpresa.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Panel pnlRegresoPrincipal;
        private Panel pnlNombreEmpresa;
        private Panel pnlGeneral;
        private Label lblNombreEmpresa;
        private Button btnRegresar_Principal;
        private Panel pnl_ClienteOpciones;
        private Button btnRegImpResultados;
        private Button btnRegImpEstudios;
        private Button btnModificar;
        private Button btnRegistrar;
        private Button btnSolicitud;
    }
}