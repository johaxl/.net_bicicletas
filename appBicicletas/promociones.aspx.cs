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
    public partial class promociones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPromociones();
            }
        }

        private void CargarPromociones()
        {
            string cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("spBuscarBicisConDescuento", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    conexion.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        RepeaterPromociones.DataSource = reader;
                        RepeaterPromociones.DataBind();
                    }
                    else
                    {
                        lblMensaje.Text = "No hay promociones disponibles en este momento.";
                        lblMensaje.CssClass = "text-warning";
                    }
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al cargar las promociones: " + ex.Message;
                    lblMensaje.CssClass = "text-danger";
                }
            }
        }
        protected void RepeaterPromociones_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Reservar")
            {
                string idBici = e.CommandArgument.ToString();
                Response.Redirect("realizarReserva.aspx?idBici=" + idBici);
            }
        }

    }
}