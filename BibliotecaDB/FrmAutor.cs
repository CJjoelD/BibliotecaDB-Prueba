using BibliotecaDB.Clases;
using BibliotecaDB.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaDB
{
    public partial class FrmAutor : Form
    {
        public FrmAutor()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombreAutor.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del autor");
                return;
            }

            Autor a = new Autor();
            a.Nombre = txtNombreAutor.Text;
            a.FechaNacimiento = dtpFechaNacAutor.Value;

            AutorDAO dao = new AutorDAO();
            dao.Insertar(a);

            MessageBox.Show("Autor guardado correctamente");

            txtNombreAutor.Clear();
            dtpFechaNacAutor.Value = DateTime.Now;
        }
    }
}
