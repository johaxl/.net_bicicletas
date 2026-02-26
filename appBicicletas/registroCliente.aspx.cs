using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class registroCliente : System.Web.UI.Page
    {
        string cadenaConexion;
        SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                if (txtPass.Text == txtPassConf.Text)
                {
                    this.ingresarCliente(
                        txtCedula.Text,
                        txtNombres.Text,
                        txtApellidos.Text,
                        txtTelf.Text,
                        txtEmail.Text,
                        txtPass.Text,
                        "Cliente");
                }
                else
                {
                    lblMensaje.Text = "Las contraseñas no coinciden.";
                    lblMensaje.CssClass = "alert alert-danger";
                }
            }
        }

        private bool ValidarCampos()
        {
            // Verificar que no estén vacíos
            if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelf.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                lblMensaje.Text = "Todos los campos son obligatorios.";
                lblMensaje.CssClass = "alert alert-danger";
                return false;
            }

            // Validar cédula de 10 dígitos
            if (txtCedula.Text.Length != 10 || !Regex.IsMatch(txtCedula.Text, @"^\d{10}$"))
            {
                lblMensaje.Text = "La cédula debe tener exactamente 10 dígitos.";
                lblMensaje.CssClass = "alert alert-danger";
                return false;
            }

            // Validar correo electrónico
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblMensaje.Text = "El correo electrónico no tiene un formato válido.";
                lblMensaje.CssClass = "alert alert-danger";
                return false;
            }

            // Validar número de teléfono 10 dígitos)
            if (txtTelf.Text.Length != 10 || !Regex.IsMatch(txtTelf.Text, @"^\d{10}$"))
            {
                lblMensaje.Text = "El teléfono debe tener exactamente 10 dígitos.";
                lblMensaje.CssClass = "alert alert-danger";
                return false;
            }

            return true;
        }

        public void limpiarCampos()
        {
            txtCedula.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtTelf.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            txtPassConf.Text = "";
            txtCedula.Focus();
        }

        public void ingresarCliente(string cedula, string nombres, string apellidos,
            string telefono, string email, string password, string perfil)
        {
            SqlCommand comandoInsertar = new SqlCommand("spInsertarUsuario", this.conexion);
            comandoInsertar.CommandType = System.Data.CommandType.StoredProcedure;
            comandoInsertar.Parameters.AddWithValue("@cedUsu", cedula);
            comandoInsertar.Parameters.AddWithValue("@nomUsu", nombres);
            comandoInsertar.Parameters.AddWithValue("@apeUsu", apellidos);
            comandoInsertar.Parameters.AddWithValue("@numUsu", telefono);
            comandoInsertar.Parameters.AddWithValue("@mailUsu", email);
            comandoInsertar.Parameters.AddWithValue("@passUsu", password);
            comandoInsertar.Parameters.AddWithValue("@perfilUsu", perfil);

            try
            {
                conexion.Open();
                comandoInsertar.ExecuteNonQuery();
                conexion.Close();
                limpiarCampos();
                Response.Redirect("Default.aspx");
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al registrar el cliente: " + ex.Message;
                lblMensaje.CssClass = "alert alert-danger";
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            Response.Redirect("iniciarSesion.aspx");
        }
    }
}