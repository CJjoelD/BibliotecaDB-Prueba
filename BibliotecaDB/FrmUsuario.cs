using System;
using System.Data;
using System.Windows.Forms;
using BibliotecaDB.Datos;

namespace BibliotecaDB
{
    public partial class FrmUsuario : Form
    {
        int idSeleccionado = 0;

        public FrmUsuario()
        {
            InitializeComponent();
        }

        // ==============================
        // CARGAR USUARIOS
        // ==============================
        private void CargarUsuarios()
        {
            dgvUsuarios.DataSource = UsuarioDAO.Listar();
        }

        // ==============================
        // LOAD DEL FORM
        // ==============================
        private void FrmUsuario_Load_1(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        // ==============================
        // GUARDAR
        // ==============================
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            UsuarioDAO.Insertar(
                txtNombre.Text,
                txtApellido.Text,
                txtCedula.Text,
                txtTelefono.Text,
                txtEmail.Text
            );

            MessageBox.Show("Usuario guardado correctamente");
            CargarUsuarios();
            LimpiarCampos();
        }


        // ==============================
        // ACTUALIZAR
        // ==============================
        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            UsuarioDAO.Actualizar(
                idSeleccionado,
                txtNombre.Text,
                txtApellido.Text,
                txtCedula.Text,
                txtTelefono.Text,
                txtEmail.Text
            );

            MessageBox.Show("Usuario actualizado correctamente");
            CargarUsuarios();
            LimpiarCampos();
        }

        // ==============================
        // ELIMINAR
        // ==============================
        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            UsuarioDAO.Eliminar(idSeleccionado);

            MessageBox.Show("Usuario eliminado correctamente");
            CargarUsuarios();
            LimpiarCampos();
        }

        // ==============================
        // NUEVO
        // ==============================
        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // ==============================
        // LIMPIAR CAMPOS
        // ==============================
        private void LimpiarCampos()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
        }
    }
}
