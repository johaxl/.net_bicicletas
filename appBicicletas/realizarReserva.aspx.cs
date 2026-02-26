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
    public partial class realizarReserva : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["CedulaUsuario"] != null)
                {
                    txtCedula.Text = Session["CedulaUsuario"].ToString();
                }
                else
                {
                    Response.Redirect("iniciarSesion.aspx");
                }

                string idBici = Request.QueryString["idBici"];
                if (!string.IsNullOrEmpty(idBici))
                {
                    cargarDatosBicicleta(idBici);
                }
            }
        }
        protected void CalcularTarifa(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFechIni.Text) && !string.IsNullOrEmpty(txtFechFin.Text) && !string.IsNullOrEmpty(txtPrecio.Text))
            {
                DateTime fechaInicio;
                DateTime fechaFin;
                float precio = Convert.ToSingle(txtPrecio.Text);

                if (DateTime.TryParse(txtFechIni.Text, out fechaInicio) && DateTime.TryParse(txtFechFin.Text, out fechaFin))
                {
                    if (fechaFin >= fechaInicio)
                    {
                        int dias = (fechaFin - fechaInicio).Days + 1;
                        txtTarifa.Text = (dias * precio).ToString("0.00");
                    }
                    else
                    {
                        txtTarifa.Text = "0.00";
                        lblMensaje.Text = "La fecha de finalización debe ser mayor a la de inicio.";
                        lblMensaje.CssClass = "alert alert-warning";
                    }
                }
            }
        }

        private void cargarDatosBicicleta(string idBici)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand("BuscarBicicletaPorID", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@idBici", int.Parse(idBici));

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        txtNombreBicicleta.Text = reader["marcaBici"].ToString();
                        txtModelo.Text = reader["modeloBici"].ToString();
                        txtSize.Text = reader["sizeBici"].ToString();
                        txtCat.Text = reader["catBici"].ToString();
                        txtColor.Text = reader["colorBici"].ToString();
                        txtPrecio.Text = reader["precio"].ToString();
                        txtTarifa.Text = "";
                    }
                    else
                    {
                        lblMensaje.CssClass = "alert alert-warning";
                        lblMensaje.Text = "No se encontró la bicicleta.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.CssClass = "alert alert-danger";
                lblMensaje.Text = "Ocurrió un error: " + ex.Message;
            }
        }
        protected void btnReservar_Click(object sender, EventArgs e)
        {
            string cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("spInsertarReserva", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@cedUsuario", txtCedula.Text);
                cmd.Parameters.AddWithValue("@idBicicleta", Request.QueryString["idBici"]);
                cmd.Parameters.AddWithValue("@fechIni", txtFechIni.Text);
                cmd.Parameters.AddWithValue("@fechFin", txtFechFin.Text);
                cmd.Parameters.AddWithValue("@montoReservas", float.Parse(txtTarifa.Text));
                cmd.Parameters.AddWithValue("@metodoPagoReservas", dropDownListPago.SelectedValue);
                cmd.Parameters.AddWithValue("@promoReservas", "Sin promoción");
                cmd.Parameters.AddWithValue("@estado", "Pendiente"); 

                try
                {
                    conexion.Open();
                    cmd.ExecuteNonQuery();
                    lblMensaje.Text = "Reserva registrada con éxito en estado Pendiente.";
                    lblMensaje.CssClass = "alert alert-success";
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al registrar la reserva: " + ex.Message;
                    lblMensaje.CssClass = "alert alert-danger";
                }
            }
        }
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("verbicletas.aspx");
        }
       
    }
}