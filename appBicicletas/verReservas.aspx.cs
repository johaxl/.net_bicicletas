using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class verReservas : System.Web.UI.Page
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
                cargarReservas();
            }
        }
        private void cargarReservas()
        {
            try
            {
                // Crear el comando para ejecutar el procedimiento almacenado
                SqlCommand comandoReservas = new SqlCommand("spSeleccionarReservas", conexion);
                comandoReservas.CommandType = CommandType.StoredProcedure;

                try
                {
                    conexion.Open();
                    SqlDataAdapter adaptador = new SqlDataAdapter(comandoReservas);
                    DataTable dataTableClientes = new DataTable();
                    adaptador.Fill(dataTableClientes);
                    gridViewReservas.DataSource = dataTableClientes;
                    gridViewReservas.DataBind();
                    conexion.Close();
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al consultar clientes: " + ex.Message;
                    lblMensaje.CssClass = "alert-danger";
                }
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

        protected void gridViewReservas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Pagar")
            {
                int idReserva = Convert.ToInt32(e.CommandArgument);
                actualizarEstadoReserva(idReserva, "Pagado");
                cargarReservas();
            }
        }

        private void actualizarEstadoReserva(int idReserva, string nuevoEstado)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("spActualizarEstadoReserva", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idReservas", idReserva);
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);

                    conexion.Open();
                    cmd.ExecuteNonQuery();
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al actualizar el estado de la reserva: " + ex.Message;
                lblMensaje.CssClass = "alert-danger";
            }
        }
    }
}
