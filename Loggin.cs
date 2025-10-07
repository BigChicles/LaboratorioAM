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
    public partial class Loggin : Form
    {
        public Loggin()
        {
            InitializeComponent();
        }

        private void btnLoggin_Click(object sender, EventArgs e)
        {
            bool CamposLlenos = true;

            if (txtUsuario.Text == "" && txtPasword.Text == "")
            {
                MessageBox.Show("Nombre de usuario y contraseña vacios", "Campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                CamposLlenos = false;
            }
            else if (txtUsuario.Text == "")
            {
                MessageBox.Show("Colocar el nombre de usuario", "Campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                CamposLlenos = false;
            }
            else if (txtPasword.Text == "" )
            {
                MessageBox.Show("Colocar una contraseña", "Campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPasword.Focus();
                CamposLlenos = false;
            }
            
            if (CamposLlenos)
            {
                if (txtUsuario.Text == "aaaaa" && txtPasword.Text == "aaaaa")
                    SessionManager.Instance.LogIn(txtUsuario.Text, true);
                else
                    SessionManager.Instance.LogIn(txtUsuario.Text, false);

                //Abrir el segundo formulario
                NavigationController.NavigateTo(new Principal());
            }

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Length == 5)
            {
                txtPasword.Focus();
            }
        }

        private void txtPasword_TextChanged(object sender, EventArgs e)
        {
            if (txtPasword.Text.Length == 5)
            {
                if (txtUsuario.Text == "aaaaa" && txtPasword.Text == "aaaaa")
                    SessionManager.Instance.LogIn(txtUsuario.Text, true);
                else
                    SessionManager.Instance.LogIn(txtUsuario.Text, false);

                //Abrir el segundo formulario
                NavigationController.NavigateTo(new Principal());
            }

        }

        private void Loggin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }


    }
}
