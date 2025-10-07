using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratorioAM.Clientes
{
    public partial class uscSolicitudes : UserControl
    {

        public uscSolicitudes(string sBusqueda = "")
        {
            InitializeComponent();

            FormPaciente form = (FormPaciente)this.FindForm();

            if (sBusqueda == "")
                btnRegresar.Visible = false;
           
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormPaciente form = (FormPaciente)this.FindForm();

            form.CargarUserControler(new uscRegImpResultados());
        }
    }
}
