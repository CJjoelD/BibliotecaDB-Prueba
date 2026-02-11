using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaDB.Clases;
using System.Data.SqlClient;

namespace BibliotecaDB.Datos
{
    public class EditorialDAO
    {
        public void Insertar(Editorial e)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarEditorial", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", e.Nombre);
                cmd.Parameters.AddWithValue("@pais", e.Pais);
                cmd.Parameters.AddWithValue("@direccion", e.Direccion);
                cmd.Parameters.AddWithValue("@telefono", e.Telefono);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

