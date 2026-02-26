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
    public partial class iniciarSesion : System.Web.UI.Page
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
            txtEmail.Text = "";
            txtPass.Text = "";
            txtEmail.Focus();
            Response.Redirect("registroCliente.aspx");
        }
        public Boolean validarCliente(string email, string password)
        {
            string cedula = null; // Variable para guardar la cédula
            //Crear comando para llamar al SP
            SqlCommand comandoValidar = new SqlCommand("spUsuarioEspecifico", this.conexion);
            //Definiendo el tipo de sentencia SQL
            comandoValidar.CommandType = System.Data.CommandType.StoredProcedure;
            //Enviar los datos del formulario
            comandoValidar.Parameters.AddWithValue("@email", email);
            comandoValidar.Parameters.AddWithValue("@passUsu", password);
            try
            {
                conexion.Open(); //Abriendo conexion
                var resultado = comandoValidar.ExecuteScalar();
                if (resultado != null)
                {
                    conexion.Close(); //Cerrar conexion
                    return true; // Cliente encontrado
                }
                else
                {
                    lblMensaje.Text = "Error: No se encuentra al cliente";
                    conexion.Close(); //Cerrar conexion
                    return false;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
                return false;
            }
        }
        public string ObtenerCedulaCliente(string email, string password)
        {
            string cedula = null; // Variable para guardar la cédula

            SqlCommand comando = new SqlCommand("spUsuarioEspecifico", this.conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@email", email);
            comando.Parameters.AddWithValue("@passUsu", password);

            try
            {
                conexion.Open();
                SqlDataReader reader = comando.ExecuteReader();
                if (reader.Read()) // Si hay resultados
                {
                    cedula = reader["cedUsu"].ToString(); // Obtiene la cédula del cliente
                }
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }

            return cedula; // Devuelve la cédula (o null si no encontró)
        }
        public string obtenerPerfil(string email, string password)
        {
            string perfil = null;

            // Crear comando para llamar al SP
            SqlCommand comandoValidar = new SqlCommand("spUsuarioEspecifico", this.conexion);
            comandoValidar.CommandType = System.Data.CommandType.StoredProcedure;
            comandoValidar.Parameters.AddWithValue("@email", email);
            comandoValidar.Parameters.AddWithValue("@passUsu", password);

            try
            {
                conexion.Open();
                SqlDataReader reader = comandoValidar.ExecuteReader();

                if (reader.Read())  // Si encontró el usuario
                {
                    perfil = reader["perfilUsu"].ToString();  // Obtener el perfil
                }

                reader.Close();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }

            return perfil;
        }

        protected void btnIngresar_Click1(object sender, EventArgs e)
        {
            string cedula = ObtenerCedulaCliente(txtEmail.Text, txtPass.Text);
            string perfil = obtenerPerfil(txtEmail.Text, txtPass.Text);

            if (!string.IsNullOrEmpty(cedula) && !string.IsNullOrEmpty(perfil)) // Si encontró la cédula
            {
                if (this.validarCliente(txtEmail.Text, txtPass.Text))
                {
                    Session["CedulaUsuario"] = cedula; // Guardar en sesión
                    Session["perfil"] = perfil;
                    lblMensaje.Text = "";
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                lblMensaje.Text = "Error: No se encuentra al cliente";
            }
        }
    }
}