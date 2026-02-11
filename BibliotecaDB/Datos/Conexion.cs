using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace BibliotecaDB.Datos
{
    public class Conexion
    {
        public static SqlConnection GetConexion()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["BibliotecaDB"].ConnectionString
            );
        }
    }
}
