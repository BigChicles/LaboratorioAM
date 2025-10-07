using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioAM.Usuarios
{
    public partial class FormUsuarios : Form
    {
        public FormUsuarios(string sSubOpcion)
        {
            InitializeComponent();

            pnlGeneral.Controls.Clear();

            if (sSubOpcion == "")
                CargarUserControler(new uscAdministracionUsuarios());
            else
            {
                switch (sSubOpcion)
                {
                    case "Alta":
                        CargarUserControler(new uscAltaUsuario());
                        break;
                    case "Administracion":
                        CargarUserControler(new uscAdministracionUsuarios());
                        break;
                    default:
                        CargarUserControler(new uscAdministracionUsuarios());
                        break;
                }
            }
        }

        /// <summary>
        /// Metodo para cuando se cierra la aplicacion por el boton de la x
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormUsuarios_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Metodo para regresar a la pagina principal
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Regresar_Principal(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new Principal());
        }

        /// <summary>
        /// Carga de los UserControl, segun la opcion seleccionada
        /// </summary>
        /// <param name="userControl"></param>
        public void CargarUserControler(UserControl userControl)
        {
            //Limpiar el panel principal
            pnlGeneral.Controls.Clear();

            //Configurar el user controler
            userControl.Dock = DockStyle.Fill;

            //Agregarmos el user control al panel principa;
            pnlGeneral.Controls.Add(userControl);
        }

        private void btn_AltaUsuarios_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscAltaUsuario());
        }

        private void btn_AdmintracionUsuarios_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscAdministracionUsuarios());
        }

        
    }
}
