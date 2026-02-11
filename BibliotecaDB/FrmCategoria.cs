using BibliotecaDB.Clases;
using BibliotecaDB.Datos;
using System;
using System.Windows.Forms;

namespace BibliotecaDB
{
    public partial class FrmCategoria : Form
    {
        public FrmCategoria()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtDescripcionCategoria.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese una descripción");
                return;
            }

            Categoria c = new Categoria();
            c.Descripcion = txtDescripcionCategoria.Text;

            CategoriaDAO dao = new CategoriaDAO();
            dao.Insertar(c);

            MessageBox.Show("Categoría guardada correctamente");
            txtDescripcionCategoria.Clear();
        }
    }
}
