using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDB.Clases
{
    public class Libro
    {
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public int Anio { get; set; }
        public int Volumen { get; set; }
        public string Idioma { get; set; }
        public int NumPaginas { get; set; }
        public int IdCategoria { get; set; }
        public int IdEditorial { get; set; }
    }
}
