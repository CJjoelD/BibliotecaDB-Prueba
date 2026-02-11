using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace BibliotecaDB.Datos
{
    public class UsuarioDAO
    {
        public static void Insertar(string nombre, string cedula, string direccion,
                                    string telefono, string correo)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                cn.Open();

                string query = @"INSERT INTO Usuario
                        (cedula_user, nombre_user, direccion_user,
                         telefono_user, correo_user)
                        VALUES
                        (@Cedula, @Nombre, @Direccion,
                         @Telefono, @Correo)";

                SqlCommand cmd = new SqlCommand(query, cn);

                cmd.Parameters.AddWithValue("@Cedula", cedula);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Direccion", direccion);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                cmd.Parameters.AddWithValue("@Correo", correo);

                cmd.ExecuteNonQuery();
            }
        }



        public static DataTable Listar()
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                cn.Open();
                string query = "SELECT * FROM Usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void Eliminar(int id)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                cn.Open();
                string query = "DELETE FROM Usuario WHERE IdUsuario=@Id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Actualizar(int id, string nombre, string apellido, string cedula, string telefono, string email)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                cn.Open();
                string query = @"UPDATE Usuario 
                                 SET Nombre=@Nombre,
                                     Apellido=@Apellido,
                                     Cedula=@Cedula,
                                     Telefono=@Telefono,
                                     Email=@Email
                                 WHERE IdUsuario=@Id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@Cedula", cedula);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
