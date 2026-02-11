using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BibliotecaDB
{
    public partial class FrmEjemplar : Form
    {
        SqlConnection cn = new SqlConnection("Server=.;Database=BibliotecaDB;Integrated Security=true");

        public FrmEjemplar()
        {
            InitializeComponent();
        }

        private void FrmEjemplar_Load(object sender, EventArgs e)
        {
            CargarEjemplares();
            CargarLibros();
        }

        void CargarEjemplares()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ejemplar", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvEjemplar.DataSource = dt;
        }

        void CargarLibros()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT id_libro, titulo_libro FROM Libro", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbLibro.DataSource = dt;
            cbLibro.DisplayMember = "titulo_libro";
            cbLibro.ValueMember = "id_libro";
        }

        // =========================
        // GUARDAR
        // =========================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Ejemplar (material_ejemplar, num_pag_ejemplar, ubicacion, estado_ejemplar, id_libro) " +
                "VALUES (@material, @pag, @ubi, @estado, @libro)", cn);

            cmd.Parameters.AddWithValue("@material", txtMaterial.Text);
            cmd.Parameters.AddWithValue("@pag", txtNumPag.Text);
            cmd.Parameters.AddWithValue("@ubi", txtUbicacion.Text);
            cmd.Parameters.AddWithValue("@estado", txtEstado.Text);
            cmd.Parameters.AddWithValue("@libro", cbLibro.SelectedValue);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Ejemplar guardado correctamente");
            CargarEjemplares();
        }




        // =========================
        // ELIMINAR
        // =========================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEjemplar.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvEjemplar.CurrentRow.Cells["id_ejemplar"].Value);

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Ejemplar WHERE id_ejemplar=@id",
                cn);

            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Ejemplar eliminado");
            CargarEjemplares();
        }

        // =========================
        // ACTUALIZAR
        // =========================
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvEjemplar.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvEjemplar.CurrentRow.Cells["id_ejemplar"].Value);

            SqlCommand cmd = new SqlCommand(
                "UPDATE Ejemplar SET codigo_ejemplar=@cod, estado_ejemplar=@est, id_libro=@lib WHERE id_ejemplar=@id",
                cn);

            cmd.Parameters.AddWithValue("@cod", txtCodigo.Text);
            cmd.Parameters.AddWithValue("@est", txtEstado.Text);
            cmd.Parameters.AddWithValue("@lib", cbLibro.SelectedValue);
            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Ejemplar actualizado");
            CargarEjemplares();
            Limpiar();
        }

        // =========================
        // CLICK EN GRID
        // =========================
        private void dgvEjemplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEjemplar.CurrentRow == null) return;

            txtCodigo.Text = dgvEjemplar.CurrentRow.Cells["codigo_ejemplar"].Value.ToString();
            txtEstado.Text = dgvEjemplar.CurrentRow.Cells["estado_ejemplar"].Value.ToString();
            cbLibro.SelectedValue = dgvEjemplar.CurrentRow.Cells["id_libro"].Value;
        }

        // =========================
        // LIMPIAR
        // =========================
        void Limpiar()
        {
            txtCodigo.Clear();
            txtEstado.Clear();
            if (cbLibro.Items.Count > 0)
                cbLibro.SelectedIndex = 0;
        }
    }
}
