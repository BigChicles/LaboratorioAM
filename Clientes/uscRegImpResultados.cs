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
    public partial class uscRegImpResultados : UserControl
    {
        public uscRegImpResultados()
        {
            InitializeComponent();
        }

        private void btnBuscarSolicitud_Click(object sender, EventArgs e)
        {
            FormPaciente form = (FormPaciente)this.FindForm();

            form.CargarUserControler(new uscSolicitudes("b"));
        }
    }
}
