using System;
using BCrypt.Net;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Data;


namespace Modelos
{
    public class Usuario
    {

        private int id;
        private string nombre;
        private string email;
        private string clave;
        private int rolId;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Clave { get => clave; set => clave = value; }
        public int RolId { get => rolId; set => rolId = value; }


        public bool RegistrarUsuario()
        {
            try
            {
                SqlConnection connection = Conexion.Conectar();
                string query = "insert into Usuarios (Nombre, Email, clave, RolId) values (@Nombre, @Email,@Clave, @RolId)";
                SqlCommand insertar = new SqlCommand(query, connection);
                insertar.Parameters.AddWithValue("@Nombre",Nombre);
                insertar.Parameters.AddWithValue("@Email",Email);
                insertar.Parameters.AddWithValue("@Clave", Clave);
                insertar.Parameters.AddWithValue("RolId",RolId);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Este Usuario ya existe :v"+ex);
                return false;
            }
        }


        public bool VerificarLogin (string correo, string clave)
        {
            string hashEnBaseDatos = "";
            SqlConnection conexion = Conexion.Conectar();
            conexion.Open();
            string query = "Select clave from Usuarios where Email = @Email";
            SqlCommand insertar = new SqlCommand(query,conexion);
            insertar.Parameters.AddWithValue("@Email",correo);
            MessageBox.Show("executeescalar"+insertar.ExecuteScalar());

            if (insertar.ExecuteScalar() == null)
            {
                return false;
            }
            else
            {
                hashEnBaseDatos = insertar.ExecuteScalar().ToString();
                return BCrypt.Net.BCrypt.Verify(clave, hashEnBaseDatos);
            }

        }


        public static DataTable cargharRoles()
        {
            SqlConnection connection = Conexion.Conectar();
            connection.Open();
            string query = "select idroles, nombre from roles";
            SqlDataAdapter dt = new SqlDataAdapter(query, connection);
            DataTable tabla = new DataTable();
            dt.Fill(tabla);
            return tabla;

        }

    }
}
