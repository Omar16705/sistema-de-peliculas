using Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace crud.user
{
    public partial class frmRegistrarUser : UserControl
    {
        public frmRegistrarUser()
        {
            InitializeComponent();
        }

        private void frmRegistrarUser_Load(object sender, EventArgs e)
        {
            cargarRoles();
        }

        private void cargarRoles() 
        {
            cbxAsignarRol.DataSource = null;
            cbxAsignarRol.DataSource = Usuario.cargharRoles();
            cbxAsignarRol.DisplayMember="Nombre";
            cbxAsignarRol.ValueMember= "idroles";
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            Usuario user = new Usuario();
            user.Nombre = txtNombre.Text;
            user.Email = txtCorreo.Text;
            user.Clave = BCrypt.Net.BCrypt.HashPassword(txtClave.Text);
            user.RolId = Convert.ToInt32(cbxAsignarRol.SelectedValue);
            if (user.RegistrarUsuario() == true) 
            {
                MessageBox.Show("Usuario Registrado :D" + user.Nombre);
            }

        }
    }
}
