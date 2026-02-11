using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDB.Clases
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; }
        public DateTime FechaLimite { get; set; }
        public int IdUsuario { get; set; }
        public int IdLibro { get; set; }
    }
}
