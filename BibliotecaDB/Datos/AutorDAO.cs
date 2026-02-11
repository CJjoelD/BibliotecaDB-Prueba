using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaDB.Clases;
using System.Data.SqlClient;

namespace BibliotecaDB.Datos
{
    public class AutorDAO
    {
        public void Insertar(Autor a)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarAutor", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", a.Nombre);
                cmd.Parameters.AddWithValue("@fecha_nac", a.FechaNacimiento);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
