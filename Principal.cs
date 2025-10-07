using LaboratorioAM.Clientes;
using LaboratorioAM.Estudios;
using LaboratorioAM.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioAM
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();

            if (SessionManager.Instance.HasPermission("admin"))
            {
                MenuUsuarios.Enabled = true;
                MenuPanelControl.Enabled = true;
            }
            else
            {
                MenuUsuarios.Enabled = false;
                MenuPanelControl.Enabled = false;
            }
        }

        private void Principal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void MenuCerrarSesion_Click(object sender, EventArgs e)
        {
            SessionManager.Instance.LogOut();

            NavigationController.NavigateTo(new Loggin());
        }

        #region Botones para modulo de PACIENTE

        /// <summary>
        /// Accede al formulario de paciente en la opcion de registrar paciente
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PacienteRegistrar(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormPaciente("Registro"));
        }

        /// <summary>
        /// Accede al formulario de paciente en la opcion de modificar paciente
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PacienteModificar(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormPaciente("Modificar"));
        }

        /// <summary>
        /// Accede al formulario de paciente en la opcion de crear una solicitud de estudio
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PacienteRegImpEstudios(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormPaciente("Estudios"));
        }

        /// <summary>
        /// Accede al formulario de paciente en la opcion de ver las solicitudes de estudio
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PacienteSolicitud(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormPaciente("Solicitud"));
        }

        /// <summary>
        /// Accede al formulario de paciente en la opcion de registrar e imprimir los resultados
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PacienteRegImpResultados(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormPaciente("Resultados"));
        }

        #endregion

        #region Botones para modulo de ESTUDIOS

        private void EstudioAgregar(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormEstudios("Registro"));
        }

        private void EstudioModificar(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormEstudios("Modificar"));
        }

        private void EstudioEliminar(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormEstudios("Eliminar"));
        }

        private void EstudioCatalogo(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormEstudios("Catalogo"));
        }

        #endregion

        #region Botones para la opcion de Usuarios

        private void UsuarioAdministracion(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormUsuarios("Administracion"));
        }

        private void UsuarioAlta(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new FormUsuarios("Alta"));
        }

        #endregion
    }
}
