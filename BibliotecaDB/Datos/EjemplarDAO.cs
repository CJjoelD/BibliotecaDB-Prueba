using BibliotecaDB;

namespace BibliotecaDB
{
    public class Ejemplar
    {
        public int id_ejemplar { get; set; }
        public string codigo_ejemplar { get; set; }
        public string estado_ejemplar { get; set; }
        public int id_libro { get; set; }
    }
}
