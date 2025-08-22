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
    public partial class frmLoginUser : UserControl
    {
        public frmLoginUser()
        {
            InitializeComponent();
        }

        private void frmLoginUser_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtContraseña.Text)))
            {
                string clave = txtContraseña.Text;
                string correo = txtCorreo.Text;
                Usuario usuario = new Usuario();

                if (usuario.VerificarLogin(correo,clave))
                {
                    MessageBox.Show("Inicio de Sesion exitoso");
                    frmPeliculas peliculas = new frmPeliculas();
                    peliculas.Show();
                    Form parentform = this.FindForm();
                    if (parentform != null) 
                    { 
                     
                        parentform.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Datos incorrector :c");
                    }
                    
                }
                else
                {
                    MessageBox.Show("Porfa llena los campos requeridos :D");
                }
            }
        }
    }
}
