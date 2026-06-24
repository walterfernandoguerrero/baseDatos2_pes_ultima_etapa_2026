using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _01_Entidades;
using _02_Negocio;


namespace _03_Escritorio
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void Inicio_Load(object sender, EventArgs e)
        {
            try
            {
                SuperHeroeNegocio super_heroe_negocio = new SuperHeroeNegocio();

                // 1. Traemos la lista desde Clever Cloud
                List<SuperHeroe> lista = super_heroe_negocio.ListarActivos();

                dgvSuperHeroes.DataSource = null;

                dgvSuperHeroes.DataSource = lista;

                // Ocultamos las columnas que no queremos que el usuario vea
                //dgvSuperHeroes.Columns["Id"].Visible = false;
                //dgvSuperHeroes.Columns["Nombre"].Visible = false;
                dgvSuperHeroes.Columns["EditorialID"].Visible = false;
                dgvSuperHeroes.Columns["UrlImagen"].Visible = false;
                dgvSuperHeroes.Columns["Activo"].Visible = false;

                dgvSuperHeroes.Columns["Velocidad"].DataPropertyName = "Velocidad";

                ConfigurarDisenioGrilla();
                ConfigurarEstilosControles();

                // 4. TRUCO DE SELECCIÓN: Validamos que la lista no esté vacía
                if (lista != null && lista.Count > 0)
                {
                    // le decimos a la Fila completa que se seleccione visualmente.
                    dgvSuperHeroes.Rows[0].Selected = true;

                    // Obtenemos el primer héroe directamente de la lista
                    SuperHeroe primerHeroe = lista[0];

                    // Llamamos a nuestro método encargado de dibujar (evita duplicar código)
                    CargarImagenEnPictureBox(primerHeroe.UrlImagen);
                    lblNombre.Text = (primerHeroe.Nombre).ToUpper();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de carga", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    
        private void dgvSuperHeroes_SelectionChanged(object sender, EventArgs e)
            {
                // Validamos que haya una fila seleccionada actualmente por el usuario
                if (dgvSuperHeroes.CurrentRow != null && dgvSuperHeroes.CurrentRow.DataBoundItem != null)
                {
                    // Capturamos el objeto que está detrás de esa fila
                    SuperHeroe heroeSeleccionado = (SuperHeroe)dgvSuperHeroes.CurrentRow.DataBoundItem;

                    // Mandamos la URL al método de dibujo
                    CargarImagenEnPictureBox(heroeSeleccionado.UrlImagen);
                    lblNombre.Text = (heroeSeleccionado.Nombre).ToUpper();
                }   
            }
        private void CargarImagenEnPictureBox(string url)
        {
            try
            {
                if (!string.IsNullOrEmpty(url))
                {
                    pictureBoxHeroe.Load(url);
                }
                else
                {
                    CargarImagenAlternativa();
                }
            }
            catch (Exception)
            {
                // Si la URL de Clever Cloud está rota o da timeout, cae acá
                CargarImagenAlternativa();
            }
        }

        private void CargarImagenAlternativa()
        {
            // Usamos el servicio de imágenes aleatorias temporales de 300x300
            pictureBoxHeroe.Load("https://picsum.photos/300");
        }
        private void ConfigurarDisenioGrilla()
        {
            // Colores de Fondo Generales
            dgvSuperHeroes.BackgroundColor = Color.White;
            dgvSuperHeroes.BorderStyle = BorderStyle.None;
            dgvSuperHeroes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSuperHeroes.GridColor = Color.FromArgb(230, 230, 230);

            // Estilo de las Filas (Datos)
            dgvSuperHeroes.RowHeadersVisible = false;
            dgvSuperHeroes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuperHeroes.MultiSelect = false;
            dgvSuperHeroes.RowTemplate.Height = 35;

            // Estilo por defecto de las celdas
            DataGridViewCellStyle estiloCeldas = new DataGridViewCellStyle();
            estiloCeldas.BackColor = Color.White;
            estiloCeldas.ForeColor = Color.FromArgb(50, 50, 50);
            estiloCeldas.SelectionBackColor = Color.FromArgb(230, 242, 255);
            estiloCeldas.SelectionForeColor = Color.FromArgb(0, 102, 204);
            estiloCeldas.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvSuperHeroes.DefaultCellStyle = estiloCeldas;

            // Estilo del Encabezado (Títulos)
            dgvSuperHeroes.EnableHeadersVisualStyles = false;
            DataGridViewCellStyle estiloCabecera = new DataGridViewCellStyle();
            estiloCabecera.BackColor = Color.FromArgb(45, 52, 54); // Gris oscuro premium
            estiloCabecera.ForeColor = Color.White;
            estiloCabecera.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            estiloCabecera.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloCabecera.SelectionBackColor = Color.FromArgb(45, 52, 54); // Evita el gris claro al hacer foco
            estiloCabecera.SelectionForeColor = Color.White;
            dgvSuperHeroes.ColumnHeadersDefaultCellStyle = estiloCabecera;
            dgvSuperHeroes.ColumnHeadersHeight = 40;

            // Nombres amigables para las columnas visibles
            if (dgvSuperHeroes.Columns["Id"] != null) dgvSuperHeroes.Columns["Id"].HeaderText = "Código";
            if (dgvSuperHeroes.Columns["PeleasGanadas"] != null) dgvSuperHeroes.Columns["PeleasGanadas"].HeaderText = "Peleas Ganadas";
            if (dgvSuperHeroes.Columns["EditorialId"] != null) dgvSuperHeroes.Columns["EditorialId"].HeaderText = "Editorial";

            // Ajuste automático al ancho del formulario
            dgvSuperHeroes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void ConfigurarEstilosControles()
        {
            // ============================================================
            // 1. TÍTULO SEPARADO (Corregido para que no rompa la grilla)
            // ============================================================
            Label lblTituloGrilla = new Label();
            lblTituloGrilla.Text = "Lista de Súper Héroes Activos";
            lblTituloGrilla.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTituloGrilla.ForeColor = Color.FromArgb(45, 52, 54);
            lblTituloGrilla.AutoSize = true;

            // CAMBIO CLAVE: Le damos coordenadas fijas en el formulario.
            // Lo ubicamos bien arriba a la izquierda de la ventana, sin usar el Location de la grilla.
            lblTituloGrilla.Location = new Point(25, 20);

            this.Controls.Add(lblTituloGrilla);

            // ============================================================
            // 2. ESTILO PARA EL NOMBRE DEL HÉROE
            // ============================================================
            lblNombre.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(45, 52, 54);
            lblNombre.TextAlign = ContentAlignment.MiddleCenter;

            // ============================================================
            // 3. ESTILO PARA EL PICTURE BOX (Efecto recuadro limpio)
            // ============================================================
            pictureBoxHeroe.BackColor = Color.White;
            pictureBoxHeroe.BorderStyle = BorderStyle.FixedSingle; // Un borde fino y elegante
            pictureBoxHeroe.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void dgvSuperHeroes_DoubleClick(object sender, EventArgs e)
        {
            SuperHeroe heroeSeleccionado = (SuperHeroe)dgvSuperHeroes.CurrentRow.DataBoundItem;
            Formulario formulario = new Formulario(heroeSeleccionado);
            formulario.ShowDialog();
            RecargarGrilla();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Formulario formulario = new Formulario();
            formulario.ShowDialog();
            RecargarGrilla();
        }
        private void RecargarGrilla()
        {
            try
            {
                SuperHeroeNegocio negocio = new SuperHeroeNegocio();

                dgvSuperHeroes.DataSource = null;
                // Llamás a tu método de negocio que hace el SELECT en la base de datos
                dgvSuperHeroes.DataSource = negocio.ListarActivos();

                dgvSuperHeroes.Columns["EditorialID"].Visible = false;
                dgvSuperHeroes.Columns["UrlImagen"].Visible = false;
                dgvSuperHeroes.Columns["Activo"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la grilla: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvSuperHeroes.CurrentRow != null && dgvSuperHeroes.CurrentRow.DataBoundItem != null)
            {
                // Capturamos el objeto que está detrás de esa fila
                SuperHeroe heroeSeleccionado = (SuperHeroe)dgvSuperHeroes.CurrentRow.DataBoundItem;
                Formulario formulario = new Formulario(heroeSeleccionado);
                formulario.ShowDialog();
                RecargarGrilla();

            }
        }
    }
}