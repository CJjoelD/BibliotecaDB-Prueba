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
    public partial class FrmEditorial : Form
    {
        public FrmEditorial()
        {
            InitializeComponent();
            this.Text = "Editorial";
        }


        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (txtNombreEditorial.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre de la editorial");
                return;
            }

            Editorial e1 = new Editorial();
            e1.Nombre = txtNombreEditorial.Text;
            e1.Pais = txtPaisEditorial.Text;
            e1.Direccion = txtDireccionEditorial.Text;
            e1.Telefono = txtTelefonoEditorial.Text;

            EditorialDAO dao = new EditorialDAO();
            dao.Insertar(e1);

            MessageBox.Show("Editorial guardada correctamente");

            txtNombreEditorial.Text = "";
            txtPaisEditorial.Text = "";
            txtDireccionEditorial.Text = "";
            txtTelefonoEditorial.Text = "";
        }
    }
    }
