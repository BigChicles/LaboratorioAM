namespace LaboratorioAM
{
    partial class Principal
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
            BarraTareasPrincipal = new MenuStrip();
            MenuPacientes = new ToolStripMenuItem();
            RegistroPaciente = new ToolStripMenuItem();
            ModificarPaciente = new ToolStripMenuItem();
            RegImpEstudios = new ToolStripMenuItem();
            VerSolicitudEstudios = new ToolStripMenuItem();
            ImpRegResultados = new ToolStripMenuItem();
            MenuEstudios = new ToolStripMenuItem();
            VerCatalogo = new ToolStripMenuItem();
            AddEstudio = new ToolStripMenuItem();
            ModificarEstudio = new ToolStripMenuItem();
            EliminarEstudio = new ToolStripMenuItem();
            MenuUsuarios = new ToolStripMenuItem();
            opAltaUsuarios = new ToolStripMenuItem();
            opAdministracionUsuarios = new ToolStripMenuItem();
            MenuPanelControl = new ToolStripMenuItem();
            CrearBitacora = new ToolStripMenuItem();
            FiltroPorEstudio = new ToolStripMenuItem();
            RespaldoInformacion = new ToolStripMenuItem();
            MenuCerrarSesion = new ToolStripMenuItem();
            BarraTareasPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // BarraTareasPrincipal
            // 
            BarraTareasPrincipal.BackColor = SystemColors.MenuHighlight;
            BarraTareasPrincipal.Items.AddRange(new ToolStripItem[] { MenuPacientes, MenuEstudios, MenuUsuarios, MenuPanelControl, MenuCerrarSesion });
            BarraTareasPrincipal.Location = new Point(0, 0);
            BarraTareasPrincipal.Name = "BarraTareasPrincipal";
            BarraTareasPrincipal.Size = new Size(1285, 24);
            BarraTareasPrincipal.TabIndex = 0;
            BarraTareasPrincipal.Text = "menuStrip1";
            // 
            // MenuPacientes
            // 
            MenuPacientes.DropDownItems.AddRange(new ToolStripItem[] { RegistroPaciente, ModificarPaciente, RegImpEstudios, VerSolicitudEstudios, ImpRegResultados });
            MenuPacientes.Name = "MenuPacientes";
            MenuPacientes.Size = new Size(61, 20);
            MenuPacientes.Text = "Clientes";
            // 
            // RegistroPaciente
            // 
            RegistroPaciente.Name = "RegistroPaciente";
            RegistroPaciente.Size = new Size(239, 22);
            RegistroPaciente.Text = "Registro de paciente";
            RegistroPaciente.Click += PacienteRegistrar;
            // 
            // ModificarPaciente
            // 
            ModificarPaciente.Name = "ModificarPaciente";
            ModificarPaciente.Size = new Size(239, 22);
            ModificarPaciente.Text = "Modificar paciente";
            ModificarPaciente.Click += PacienteModificar;
            // 
            // RegImpEstudios
            // 
            RegImpEstudios.Name = "RegImpEstudios";
            RegImpEstudios.Size = new Size(239, 22);
            RegImpEstudios.Text = "Registro e Impresion estudios";
            RegImpEstudios.Click += PacienteRegImpEstudios;
            // 
            // VerSolicitudEstudios
            // 
            VerSolicitudEstudios.Name = "VerSolicitudEstudios";
            VerSolicitudEstudios.Size = new Size(239, 22);
            VerSolicitudEstudios.Text = "Ver solicitud estudios";
            VerSolicitudEstudios.Click += PacienteSolicitud;
            // 
            // ImpRegResultados
            // 
            ImpRegResultados.Name = "ImpRegResultados";
            ImpRegResultados.Size = new Size(239, 22);
            ImpRegResultados.Text = "Registro e impresion resultados";
            ImpRegResultados.Click += PacienteRegImpResultados;
            // 
            // MenuEstudios
            // 
            MenuEstudios.DropDownItems.AddRange(new ToolStripItem[] { VerCatalogo, AddEstudio, ModificarEstudio, EliminarEstudio });
            MenuEstudios.Name = "MenuEstudios";
            MenuEstudios.Size = new Size(122, 20);
            MenuEstudios.Text = "Gestion de estudios";
            // 
            // VerCatalogo
            // 
            VerCatalogo.Name = "VerCatalogo";
            VerCatalogo.Size = new Size(180, 22);
            VerCatalogo.Text = "Ver catalogo";
            VerCatalogo.Click += EstudioCatalogo;
            // 
            // AddEstudio
            // 
            AddEstudio.Name = "AddEstudio";
            AddEstudio.Size = new Size(180, 22);
            AddEstudio.Text = "Añadir estudio";
            AddEstudio.Click += EstudioAgregar;
            // 
            // ModificarEstudio
            // 
            ModificarEstudio.Name = "ModificarEstudio";
            ModificarEstudio.Size = new Size(180, 22);
            ModificarEstudio.Text = "Modificar estudio";
            ModificarEstudio.Click += EstudioModificar;
            // 
            // EliminarEstudio
            // 
            EliminarEstudio.Name = "EliminarEstudio";
            EliminarEstudio.Size = new Size(180, 22);
            EliminarEstudio.Text = "Eliminar estudio";
            EliminarEstudio.Click += EstudioEliminar;
            // 
            // MenuUsuarios
            // 
            MenuUsuarios.DropDownItems.AddRange(new ToolStripItem[] { opAltaUsuarios, opAdministracionUsuarios });
            MenuUsuarios.Name = "MenuUsuarios";
            MenuUsuarios.Size = new Size(64, 20);
            MenuUsuarios.Text = "Usuarios";
            // 
            // opAltaUsuarios
            // 
            opAltaUsuarios.Name = "opAltaUsuarios";
            opAltaUsuarios.Size = new Size(218, 22);
            opAltaUsuarios.Text = "Alta de usuarios";
            opAltaUsuarios.Click += UsuarioAlta;
            // 
            // opAdministracionUsuarios
            // 
            opAdministracionUsuarios.Name = "opAdministracionUsuarios";
            opAdministracionUsuarios.Size = new Size(218, 22);
            opAdministracionUsuarios.Text = "Administracion de usuarios";
            opAdministracionUsuarios.Click += UsuarioAdministracion;
            // 
            // MenuPanelControl
            // 
            MenuPanelControl.DropDownItems.AddRange(new ToolStripItem[] { CrearBitacora, FiltroPorEstudio, RespaldoInformacion });
            MenuPanelControl.Name = "MenuPanelControl";
            MenuPanelControl.Size = new Size(105, 20);
            MenuPanelControl.Text = "Panel de control";
            // 
            // CrearBitacora
            // 
            CrearBitacora.Name = "CrearBitacora";
            CrearBitacora.Size = new Size(206, 22);
            CrearBitacora.Text = "Bitacora";
            // 
            // FiltroPorEstudio
            // 
            FiltroPorEstudio.Name = "FiltroPorEstudio";
            FiltroPorEstudio.Size = new Size(206, 22);
            FiltroPorEstudio.Text = "Filtro por estudio";
            // 
            // RespaldoInformacion
            // 
            RespaldoInformacion.Name = "RespaldoInformacion";
            RespaldoInformacion.Size = new Size(206, 22);
            RespaldoInformacion.Text = "Resplado de informacion";
            // 
            // MenuCerrarSesion
            // 
            MenuCerrarSesion.Alignment = ToolStripItemAlignment.Right;
            MenuCerrarSesion.Name = "MenuCerrarSesion";
            MenuCerrarSesion.RightToLeft = RightToLeft.No;
            MenuCerrarSesion.Size = new Size(88, 20);
            MenuCerrarSesion.Text = "Cerrar Sesion";
            MenuCerrarSesion.Click += MenuCerrarSesion_Click;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1285, 639);
            Controls.Add(BarraTareasPrincipal);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = BarraTareasPrincipal;
            Name = "Principal";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosed += Principal_FormClosed;
            BarraTareasPrincipal.ResumeLayout(false);
            BarraTareasPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip BarraTareasPrincipal;
        private ToolStripMenuItem MenuUsuarios;
        private ToolStripMenuItem MenuPacientes;
        private ToolStripMenuItem MenuEstudios;
        private ToolStripMenuItem MenuPanelControl;
        private ToolStripMenuItem opAltaUsuarios;
        private ToolStripMenuItem opAdministracionUsuarios;
        private ToolStripMenuItem RegistroPaciente;
        private ToolStripMenuItem ModificarPaciente;
        private ToolStripMenuItem RegImpEstudios;
        private ToolStripMenuItem VerSolicitudEstudios;
        private ToolStripMenuItem ImpRegResultados;
        private ToolStripMenuItem VerCatalogo;
        private ToolStripMenuItem AddEstudio;
        private ToolStripMenuItem ModificarEstudio;
        private ToolStripMenuItem EliminarEstudio;
        private ToolStripMenuItem CrearBitacora;
        private ToolStripMenuItem FiltroPorEstudio;
        private ToolStripMenuItem RespaldoInformacion;
        private ToolStripMenuItem MenuCerrarSesion;
    }
}