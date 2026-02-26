using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class registroBicicletas : System.Web.UI.Page
    {
        //variables para conectar con SqlServer
        string cadenaConexion;
        SqlConnection conexion;
        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            Response.Redirect("crearBicicletas.aspx");
        }
        public void crearBici(string marca, string modelo, int tama, float peso,
            string categoria, string color, int descuento, string disponibilidad, byte[] imagenBytes, float precio)
        {
            //Crear comando para llamar al SP
            SqlCommand comandoInsertar = new SqlCommand("spInsertarBici", this.conexion);
            //Definiendo el tipo de sentencia SQL
            comandoInsertar.CommandType = System.Data.CommandType.StoredProcedure;
            //Enviar los datos del formulario
            comandoInsertar.Parameters.AddWithValue("@marcaBici", marca);
            comandoInsertar.Parameters.AddWithValue("@modeloBici",  modelo);
            comandoInsertar.Parameters.AddWithValue("@sizeBici", tama);
            comandoInsertar.Parameters.AddWithValue("@pesoBici", peso);
            comandoInsertar.Parameters.AddWithValue("@catBici", categoria);
            comandoInsertar.Parameters.AddWithValue("@colorBici", color);
            comandoInsertar.Parameters.AddWithValue("@descuBici", descuento);
            comandoInsertar.Parameters.AddWithValue("@dispBici", disponibilidad);
            comandoInsertar.Parameters.AddWithValue("@precio", precio);
            if (imagenBytes != null && imagenBytes.Length > 0)
            {
                comandoInsertar.Parameters.AddWithValue("@imagenBici", imagenBytes);
            }
            else
            {
                comandoInsertar.Parameters.AddWithValue("@imagenBici", DBNull.Value); 
            }

            try
            {
                conexion.Open(); // Abriendo conexión
                comandoInsertar.ExecuteNonQuery();
                conexion.Close(); // Cerrar conexión
                Response.Redirect("crearBicicletas.aspx");
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.CssClass = "text-danger"; // Agrega la clase de estilo para errores
            }
        }
        protected void btnCrear_Click(object sender, EventArgs e)
        {
            // Validación de campos
            if (string.IsNullOrEmpty(txtMarca.Text) || string.IsNullOrEmpty(txtModelo.Text) ||
                string.IsNullOrEmpty(txtSize.Text) || string.IsNullOrEmpty(txtPeso.Text) ||
                ddlCategoria.SelectedIndex == 0 || string.IsNullOrEmpty(txtColor.Text) ||
                ddlDescuento.SelectedIndex == 0 || ddlDisponibilidad.SelectedIndex == 0 ||
                string.IsNullOrEmpty(txtPrecio.Text))
            {
                lblMensaje.Text = "Por favor, complete todos los campos.";
                lblMensaje.CssClass = "text-danger";
                return;
            }

            // Validar el tamaño y el peso con intervalos realistas
            int size;
            float peso;
            float precio;

            if (!int.TryParse(txtSize.Text, out size) || size < 12 || size > 29)
            {
                lblMensaje.Text = "Error: El tamaño debe estar entre 12 y 29 pulgadas.";
                lblMensaje.CssClass = "text-danger";
                return;
            }

            if (!float.TryParse(txtPeso.Text, out peso) || peso < 5 || peso > 25)
            {
                lblMensaje.Text = "Error: El peso debe estar entre 5 y 25 kg.";
                lblMensaje.CssClass = "text-danger";
                return;
            }

            if (!float.TryParse(txtPrecio.Text, out precio) || precio < 0 || precio > 50)
            {
                lblMensaje.Text = "Error: El precio debe estar entre 1 y 50 dólares.";
                lblMensaje.CssClass = "text-danger";
                return;
            }

            // Cargar la imagen en bytes
            byte[] imagenBytes = null;
            if (fileImagen.HasFile)
            {
                imagenBytes = fileImagen.FileBytes;
            }

            try
            {
                this.crearBici(
                    txtMarca.Text,
                    txtModelo.Text,
                    size,  // Validado entre 12 y 29
                    peso,  // Validado entre 5 y 25
                    ddlCategoria.SelectedValue,
                    txtColor.Text,
                    Convert.ToInt32(ddlDescuento.SelectedValue),
                    ddlDisponibilidad.SelectedValue,
                    imagenBytes,
                    precio
                );

                lblMensaje.Text = "Bicicleta creada con éxito.";
                lblMensaje.CssClass = "text-success";

                LimpiarCampos();
            }
            catch (FormatException ex)
            {
                lblMensaje.Text = "Error de formato en los datos ingresados: " + ex.Message;
                lblMensaje.CssClass = "text-danger";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                lblMensaje.CssClass = "text-danger";
            }
        }


        // Método para limpiar los campos
        private void LimpiarCampos()
        {
            txtMarca.Text = "";
            txtModelo.Text = "";
            txtSize.Text = "";
            txtPeso.Text = "";
            ddlCategoria.SelectedIndex = 0;
            txtColor.Text = "";
            ddlDescuento.SelectedIndex = 0;
            ddlDisponibilidad.SelectedIndex = 0;
            txtPrecio.Text = "";
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("crearBicicletas.aspx");
        }
    }
}