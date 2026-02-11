using BibliotecaDB.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace BibliotecaDB.Datos
{
    public class CategoriaDAO
    {
        public void Insertar(Categoria c)
        {
            using (SqlConnection cn = Conexion.GetConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarCategoria", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@descripcion", c.Descripcion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

