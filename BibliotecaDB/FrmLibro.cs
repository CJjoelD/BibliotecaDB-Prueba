using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BibliotecaDB
{
    public partial class FrmLibro : Form
    {
        SqlConnection cn = new SqlConnection("Server=.;Database=BibliotecaDB;Integrated Security=true");

        public FrmLibro()
        {
            InitializeComponent();
        }

        // =========================
        // LOAD DEL FORM
        // =========================
        private void FrmLibro_Load(object sender, EventArgs e)
        {
            CargarCategoria();
            CargarEditorial();
            CargarLibros();
        }

        // =========================
        // CARGAR LIBROS
        // =========================
        void CargarLibros()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Libro", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvLibros.DataSource = dt;
        }

        // =========================
        // CARGAR CATEGORIAS
        // =========================
        void CargarCategoria()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Categoria", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbCategoria.DataSource = dt;
            cbCategoria.DisplayMember = "descripcion_categoria";
            cbCategoria.ValueMember = "id_categoria";
        }

        // =========================
        // CARGAR EDITORIALES
        // =========================
        void CargarEditorial()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Editorial", cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cbEditorial.DataSource = dt;
            cbEditorial.DisplayMember = "nombre_editorial";
            cbEditorial.ValueMember = "id_editorial";
        }

        // =========================
        // GUARDAR
        // =========================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int anio, volumen, paginas;

            if (!int.TryParse(txtAnio.Text, out anio) ||
                !int.TryParse(txtVolumen.Text, out volumen) ||
                !int.TryParse(txtPaginas.Text, out paginas))
            {
                MessageBox.Show("Año, Volumen y Páginas deben ser números");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Libro (titulo_libro, anio_libro, volumen_libro, idioma_libro, num_pag_libro, id_categoria, id_editorial) " +
                "VALUES (@titulo,@anio,@vol,@idioma,@pag,@cat,@edi)", cn);

            cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text);
            cmd.Parameters.AddWithValue("@anio", anio);
            cmd.Parameters.AddWithValue("@vol", volumen);
            cmd.Parameters.AddWithValue("@idioma", txtIdioma.Text);
            cmd.Parameters.AddWithValue("@pag", paginas);
            cmd.Parameters.AddWithValue("@cat", cbCategoria.SelectedValue);
            cmd.Parameters.AddWithValue("@edi", cbEditorial.SelectedValue);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Libro guardado correctamente");
            CargarLibros();
            Limpiar();
        }


        // =========================
        // ACTUALIZAR
        // =========================
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvLibros.CurrentRow.Cells["id_libro"].Value);

            SqlCommand cmd = new SqlCommand(
                "UPDATE Libro SET titulo_libro=@titulo, anio_libro=@anio, volumen_libro=@vol, idioma_libro=@idioma, num_pag_libro=@pag, id_categoria=@cat, id_editorial=@edi WHERE id_libro=@id", cn);

            cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text);
            cmd.Parameters.AddWithValue("@anio", txtAnio.Text);
            cmd.Parameters.AddWithValue("@vol", txtVolumen.Text);
            cmd.Parameters.AddWithValue("@idioma", txtIdioma.Text);
            cmd.Parameters.AddWithValue("@pag", txtPaginas.Text);
            cmd.Parameters.AddWithValue("@cat", cbCategoria.SelectedValue);
            cmd.Parameters.AddWithValue("@edi", cbEditorial.SelectedValue);
            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Libro actualizado correctamente");
            CargarLibros();
            Limpiar();
        }

        // =========================
        // ELIMINAR
        // =========================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvLibros.CurrentRow.Cells["id_libro"].Value);

            SqlCommand cmd = new SqlCommand("DELETE FROM Libro WHERE id_libro=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Libro eliminado correctamente");
            CargarLibros();
            Limpiar();
        }

        // =========================
        // SELECCIONAR FILA
        // =========================
        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];

            txtTitulo.Text = fila.Cells["titulo_libro"].Value.ToString();
            txtAnio.Text = fila.Cells["anio_libro"].Value.ToString();
            txtVolumen.Text = fila.Cells["volumen_libro"].Value.ToString();
            txtIdioma.Text = fila.Cells["idioma_libro"].Value.ToString();
            txtPaginas.Text = fila.Cells["num_pag_libro"].Value.ToString();

            cbCategoria.SelectedValue = fila.Cells["id_categoria"].Value;
            cbEditorial.SelectedValue = fila.Cells["id_editorial"].Value;
        }

        // =========================
        // LIMPIAR CAMPOS
        // =========================
        void Limpiar()
        {
            txtTitulo.Clear();
            txtAnio.Clear();
            txtVolumen.Clear();
            txtIdioma.Clear();
            txtPaginas.Clear();
        }
    }
}
