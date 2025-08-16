using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
    
using System.Data.SqlClient;

namespace Modelos
{
    public class Peliculas
    {
        private int id;
        private string nombre;
        private string director;
        private DateTime fechaLanzamiento;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Director { get => director; set => director = value; }
        public DateTime FechaLanzamiento { get => fechaLanzamiento; set => fechaLanzamiento = value; }

        public static DataTable CargarPeliculas()
        {
            SqlConnection con = Conexion.Conectar();

            string comando = "select * from Peliculas;";

            SqlDataAdapter ad = new SqlDataAdapter(comando, con);

            DataTable dt = new DataTable();

            ad.Fill(dt);

            return dt;
        }

        public bool InsertarPeliculas()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = " Insert into peliculas(nombre,director,fechaLanzamiento)" + "values(@nombre, @director, @fechaLanzamiento);";
            SqlCommand cmd = new SqlCommand(comando, con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@director",director);
            cmd.Parameters.AddWithValue("@fechaLanzamiento", fechaLanzamiento);

            cmd.ExecuteNonQuery();

            if (cmd.ExecuteNonQuery()>0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool EliminarPeliculas(int id)
        {
            SqlConnection conexio = Conexion.Conectar();
            string comado = "Delete from peliculas where id_pelicula= @id";
            SqlCommand comando = new SqlCommand(comado , conexio);
            comando.Parameters.AddWithValue("@id", id);
            if(comando.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ActualizarPeliculas()
        {
            SqlConnection connection = Conexion.Conectar();
            string comando = "Update peliculas set nombre = @nombre, director=@director, fechalanzamiento=@fecha where id_pelicula=@id";
            SqlCommand cmd = new SqlCommand(comando , connection);
            cmd.Parameters.AddWithValue("@nombre",Nombre);
            cmd.Parameters.AddWithValue("@director", Director);
            cmd.Parameters.AddWithValue("@fecha", FechaLanzamiento);
            cmd.Parameters.AddWithValue("@id",Id);
            cmd.ExecuteNonQuery();
            if(cmd.ExecuteNonQuery() > 0)
            {
                return true;

            }
            else
                { return false; }


        }

        public static DataTable Buscar(string termino)
        {
            SqlConnection conexion = Conexion.Conectar();
            string comando = $"select peliculas.id_pelicula, peliculas.nombre from Peliculas\r\n" +
                $"inner join Generos\r\non Generos.idPelicula = peliculas.id_pelicula\r\n" +
                $"where peliculas.nombre like  '%{termino}%'";
            SqlDataAdapter ad = new SqlDataAdapter(comando,conexion);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            return dt;
        }


    }
}
