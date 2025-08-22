using crud.user;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace crud.Formularios
{
    public partial class frmPrincipalRegistro : Form
    {
        public frmPrincipalRegistro()
        {
            InitializeComponent();
        }

        
        frmRegistrarUser registrarUsuario = new frmRegistrarUser();
        frmLoginUser frmLoginUser = new frmLoginUser(); 

        
        
        
        private void frmPrincipalRegistro_Load(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frmLoginUser);
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(registrarUsuario);
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frmLoginUser);
        }
    }
}
