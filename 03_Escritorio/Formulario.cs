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
    public partial class Formulario : Form
    {
        SuperHeroe auxiliar = null;

        public Formulario(SuperHeroe heroe) 
        {
            auxiliar = heroe;
            InitializeComponent();
        }
        public Formulario()
        {
            InitializeComponent();
        }

        private void Formulario_Load(object sender, EventArgs e)
        {
            if (auxiliar != null)
            {
                this.Text = $"MODIFICAR {auxiliar.Nombre} ";
                lbl_id.Text = auxiliar.Id.ToString();
                txtNombre.Text = auxiliar.Nombre;
                txtEditorial.Text = auxiliar.EditorialId.ToString();
                txtFuerza.Text = auxiliar.Fuerza.ToString();
                txtVelocidad.Text = auxiliar.Velocidad.ToString();
                txtAltura.Text = auxiliar.Altura.ToString();
                txtPeso.Text = auxiliar.Peso.ToString();
                txtPeleasGanadas.Text = auxiliar.PeleasGanadas.ToString();
                txtUrl_Imagen.Text = auxiliar.UrlImagen;
                txtActivo.Text = auxiliar.Activo.ToString();
                //cargar imagen
                CargarImagenEnPictureBox(txtUrl_Imagen.Text);
                btnAceptar.Text = "MODIFICAR";

            }
            else
            {
                this.Text = "NUEVO SUPER HEROE ";
                lbl_id.Text = "Id AUTO INCREMENTAL";
                btnAceptar.Text = "GRABAR HEROE";
                CargarImagenEnPictureBox(txtUrl_Imagen.Text);
            }
        }
        // funcion cargar imagen
        private void CargarImagenEnPictureBox(string url)
        {
            try
            {
                if (!string.IsNullOrEmpty(url))
                {
                    pbxImagenHeroe.Load(url);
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
            pbxImagenHeroe.Load("https://picsum.photos/300");
        }

        private void btnTestImagen_Click(object sender, EventArgs e)
        {
            CargarImagenEnPictureBox(txtUrl_Imagen.Text);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            SuperHeroeNegocio negocio = new SuperHeroeNegocio();

            try
            {

                if (auxiliar == null)
                {
                    auxiliar = new SuperHeroe();
                }
                //  auxiliar.Id = int.Parse(lbl_id.Text);
                auxiliar.Nombre = txtNombre.Text;
                auxiliar.EditorialId = int.Parse(txtEditorial.Text);
                auxiliar.Fuerza = int.Parse(txtFuerza.Text);
                auxiliar.Velocidad = int.Parse(txtVelocidad.Text);
                auxiliar.Altura = decimal.Parse(txtAltura.Text);
                auxiliar.Peso = int.Parse(txtPeso.Text);
                auxiliar.PeleasGanadas = int.Parse(txtPeleasGanadas.Text);
                auxiliar.UrlImagen = txtUrl_Imagen.Text;

                if (auxiliar.Id == 0)
                {
                    // Si el ID es 0, es porque el objeto se acaba de crear (Alta)
                    if (negocio.Insertar(auxiliar))
                    {
                        MessageBox.Show("¡Súper Héroe registrado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); // Cierra la pantalla secundaria para volver a la grilla principal
                    }
                }
                else
                {
                    // Si ya tenía un ID asignado desde antes, es una Modificación
                    if (negocio.Modificar(auxiliar))
                    {
                        MessageBox.Show("¡Súper Héroe modificado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }

            }
            catch (Exception ex )
            {
                MessageBox.Show("Ocurrió un inconveniente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
        private bool ValidarCampos()
        {
            // 1. Validar Nombre (Texto obligatorio)
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El campo 'Nombre' es obligatorio.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // 2. Validar Editorial (Debe ser un número entero)
            if (!int.TryParse(txtEditorial.Text, out _))
            {
                MessageBox.Show("El campo 'Editorial' es obligatorio y debe ser un número entero.", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEditorial.Focus();
                return false;
            }

            // 3. Validar Fuerza (Debe ser un número entero)
            if (!int.TryParse(txtFuerza.Text, out _))
            {
                MessageBox.Show("El campo 'Fuerza' es obligatorio y debe ser un número entero (ej: 8).", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFuerza.Focus();
                return false;
            }
            // 3. Validar Velocidad (Debe ser un número entero)
            if (!int.TryParse(txtVelocidad.Text, out _))
            {
                MessageBox.Show("El campo 'Velocidad' es obligatorio y debe ser un número entero (ej: 8).", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVelocidad.Focus();
                return false;
            }

            // 4. Validar Altura (Debe ser un número decimal)
            if (!decimal.TryParse(txtAltura.Text, out _))
            {
                MessageBox.Show("El campo 'Altura' es obligatorio y debe ser un número decimal (ej: 1,85).", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAltura.Focus();
                return false;
            }

            // 5. Validar Peso (Debe ser un número entero)
            if (!int.TryParse(txtPeso.Text, out _))
            {
                MessageBox.Show("El campo 'Peso' es obligatorio y debe ser un número entero (ej: 90).", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            // 6. Validar Peleas Ganadas (Debe ser un número entero)
            if (!int.TryParse(txtPeleasGanadas.Text, out _))
            {
                MessageBox.Show("El campo 'Peleas Ganadas' es obligatorio y debe ser un número entero.", "Error de Tipo de Dato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeleasGanadas.Focus();
                return false;
            }

            // Si pasó todos los "filtros", significa que todo está perfecto
            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
