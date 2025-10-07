using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioAM.Clientes
{
    public partial class FormPaciente : Form
    {
        public FormPaciente(string sSubOpcion)
        {
            InitializeComponent();

            pnlGeneral.Controls.Clear();

            if(sSubOpcion.Equals(""))
                CargarUserControler(new uscRegistroPaciente());
            else
            {
                switch(sSubOpcion)
                {
                    case "Registro":
                        CargarUserControler(new uscRegistroPaciente());
                        break;
                    case "Modificar":
                        CargarUserControler(new uscModificarPaciente());
                        break;
                    case "Estudios":
                        CargarUserControler(new uscRegImpEstudios());
                        break;
                    case "Solicitud":
                        CargarUserControler(new uscSolicitudes());
                        break;
                    case "Resultados":
                        CargarUserControler(new uscRegImpResultados());
                        break;
                    default:
                        CargarUserControler(new uscRegistroPaciente());
                        break;
                }
            }


        }

        private void Form_RegistroCliente_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Regresar_Principal(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new Principal());
        }

        public void CargarUserControler(UserControl userControl)
        {
            // Limpiar panel2
            pnlGeneral.Controls.Clear();

            // Configurar el UserControl
            userControl.Dock = DockStyle.Fill;

            // Agregar al panel2
            pnlGeneral.Controls.Add(userControl);

            // Guardar referencia
            //currentUserControl = userControl;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscRegistroPaciente());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscModificarPaciente());
        }

        private void btnRegImpEstudios_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscRegImpEstudios());
        }

        private void btnSolicitud_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscSolicitudes());
        }

        private void btnRegImpResultados_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscRegImpResultados());
        }

        
    }
}
