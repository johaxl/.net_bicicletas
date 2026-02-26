using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class verbicletas : System.Web.UI.Page
    {
        // Variables para conectar con la base de datos
        private string cadenaConexion;
        private SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Recuperamos la cadena de conexión desde el archivo de configuración
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);

            if (!IsPostBack)
            {
                // Llamamos al método que carga las bicicletas
                CargarBicicletas();
            }
            if (Request.QueryString["idBici"] != null)
            {
                MostrarImagen(Request.QueryString["idBici"]);
            }
        }

        private void CargarBicicletas()
        {
            try
            {
                // Abrir la conexión
                conexion.Open();

                // Crear el comando para ejecutar el procedimiento almacenado
                SqlCommand cmd = new SqlCommand("spSeleccionarBici", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                // Ejecutar el comando y obtener los resultados
                SqlDataReader reader = cmd.ExecuteReader();

                // Asignar los resultados al Repeater
                RepeaterBicicletas.DataSource = reader;
                RepeaterBicicletas.DataBind();
            }
            catch (Exception ex)
            {
                // Manejar excepciones
                Response.Write("Error: " + ex.Message);
            }
            finally
            {
                // Cerrar la conexión
                conexion.Close();
            }
        }
        protected void btn_buscar_Click(object sender, EventArgs e)
        {
            string sizeInput = txtBuscarMarca.Text.Trim();

            if (int.TryParse(sizeInput, out int sizeBici))  // Verifica si es un número entero válido
            {
                string conexionString = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;

                using (SqlConnection connection = new SqlConnection(conexionString))
                {
                    using (SqlCommand command = new SqlCommand("BuscarBicicletasPorTamaño", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@sizeBici", sizeBici);

                        try
                        {
                            connection.Open();
                            SqlDataReader reader = command.ExecuteReader();

                            if (reader.HasRows)
                            {
                                DataTable dt = new DataTable();
                                dt.Load(reader);
                                RepeaterBicicletas.DataSource = dt;
                                RepeaterBicicletas.DataBind();
                                lblMensaje.Visible = false;
                            }
                            else
                            {
                                RepeaterBicicletas.DataSource = null;
                                RepeaterBicicletas.DataBind();
                                lblMensaje.Visible = true;
                                lblMensaje.CssClass = "alert alert-warning";
                                lblMensaje.Text = "No se encontraron bicicletas con ese tamaño.";
                            }
                        }
                        catch (Exception ex)
                        {
                            lblMensaje.Visible = true;
                            lblMensaje.CssClass = "alert alert-danger";
                            lblMensaje.Text = "Error al buscar bicicletas: " + ex.Message;
                        }
                    }
                }
            }
            else
            {
                lblMensaje.Visible = true;
                lblMensaje.CssClass = "alert alert-warning";
                lblMensaje.Text = "Por favor, ingresa un valor numérico válido para el tamaño.";
            }
        }



        protected void RepeaterBicicletas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Reservar")
            {
                string idBici = e.CommandArgument.ToString();
                Response.Redirect($"realizarReserva.aspx?idBici={idBici}");
            }
        }
        private void MostrarImagen(string id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Preparando el comando para llamar al procedimiento almacenado
                SqlCommand cmd = new SqlCommand("spconsultarBicicleta", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Agregando parámetros al comando (puedes usar los valores que recibes
                cmd.Parameters.AddWithValue("@idBici", id);  // Aquí se usa el ID que pasas como parámetro

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Suponiendo que la imagen está en el campo "imagenBici"
                        if (reader["imagenBici"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])reader["imagenBici"];
                            Response.ContentType = "image/*";
                            Response.BinaryWrite(imageBytes);
                            Response.End();
                        }
                        else
                        {
                            Response.Write("Imagen no encontrada");
                        }
                    }
                    else
                    {
                        Response.Write("Bicicleta no encontrada");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("Error: " + ex.Message);
                }
            }
        }
    }
}