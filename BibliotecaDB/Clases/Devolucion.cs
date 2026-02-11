using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDB.Clases
{
    public class Devolucion
    {
        public int IdDevolucion { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public int IdPrestamo { get; set; }
    }
}