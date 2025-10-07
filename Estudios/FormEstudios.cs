using LaboratorioAM.Clientes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioAM.Estudios
{
    public partial class FormEstudios : Form
    {
        public FormEstudios(string sSubOpcion)
        {
            InitializeComponent();

            pnlGeneral.Controls.Clear();

            if (sSubOpcion.Equals(""))
                CargarUserControler(new uscRegistroPaciente());
            else
            {
                switch (sSubOpcion)
                {
                    case "Registro":
                        CargarUserControler(new uscAñadirEstudio());
                        break;
                    case "Modificar":
                        CargarUserControler(new uscModificarEstudio());
                        break;
                    case "Eliminar":
                        CargarUserControler(new uscEliminarEstudio());
                        break;
                    case "Catalogo":
                        CargarUserControler(new uscVerCatalogo());
                        break;
                    default:
                        CargarUserControler(new uscAñadirEstudio());
                        break;
                }
            }

        }

        private void FormEstudios_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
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

        /// <summary>
        /// Metodo que abre el UserControler para añadir un estudio
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddEstudio_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscAñadirEstudio());
        }

        /// <summary>
        /// Metodo para abrir el UserControler para eliminar un estudio
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEliminarEstudio_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscEliminarEstudio());
        }

        /// <summary>
        /// Metodo para abrir el UserControler para modificar un estudio
        /// </summary>a
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnModificarEstudio_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscModificarEstudio());
        }

        /// <summary>
        /// Metodo para abrir el UserControl para ver el catalogo de estudios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnVerCatalogo_Click(object sender, EventArgs e)
        {
            CargarUserControler(new uscVerCatalogo());
        }

        /// <summary>
        /// Metodo para regresar el formulario principala
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            NavigationController.NavigateTo(new Principal());
        }
    }
}
