using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class verClientes : System.Web.UI.Page
    {
        string cadenaConexion;
        SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);

            if (!IsPostBack)
            {
                consultarClientes();
            }
        }

        public void consultarClientes()
        {
            SqlCommand seleccionarClientes = new SqlCommand("spSeleccionarUsuarios", conexion);
            seleccionarClientes.CommandType = CommandType.StoredProcedure;

            try
            {
                conexion.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(seleccionarClientes);
                DataTable dataTableClientes = new DataTable();
                adaptador.Fill(dataTableClientes);
                gridViewClientes.DataSource = dataTableClientes;
                gridViewClientes.DataBind();
                conexion.Close();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al consultar clientes: " + ex.Message;
                lblMensaje.CssClass = "alert-danger";
            }
        }

        protected void gridViewClientes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gridViewClientes.EditIndex = e.NewEditIndex;
            consultarClientes();
        }

        protected void gridViewClientes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gridViewClientes.EditIndex = -1;
            consultarClientes();
        }

        protected void gridViewClientes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string cedula = gridViewClientes.DataKeys[e.RowIndex].Value.ToString();
            string nombre = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string apellido = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string telefono = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string correo = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string password = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
            string perfil = ((TextBox)gridViewClientes.Rows[e.RowIndex].Cells[6].Controls[0]).Text;

            SqlCommand actualizarCliente = new SqlCommand("spActualizarUsuario", conexion);
            actualizarCliente.CommandType = CommandType.StoredProcedure;
            actualizarCliente.Parameters.AddWithValue("@cedUsu", cedula);
            actualizarCliente.Parameters.AddWithValue("@nomUsu", nombre);
            actualizarCliente.Parameters.AddWithValue("@apeUsu", apellido);
            actualizarCliente.Parameters.AddWithValue("@numUsu", telefono);
            actualizarCliente.Parameters.AddWithValue("@mailUsu", correo);
            actualizarCliente.Parameters.AddWithValue("@passUsu", password);
            actualizarCliente.Parameters.AddWithValue("@perfilUsu", perfil);

            try
            {
                conexion.Open();
                actualizarCliente.ExecuteNonQuery();
                conexion.Close();
                lblMensaje.Text = "Cliente actualizado correctamente.";
                lblMensaje.CssClass = "alert-success";
                gridViewClientes.EditIndex = -1;
                consultarClientes();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al actualizar cliente: " + ex.Message;
                lblMensaje.CssClass = "alert-danger";
            }
        }

        protected void gridViewClientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string cedula = gridViewClientes.DataKeys[e.RowIndex].Value.ToString();

            SqlCommand eliminarCliente = new SqlCommand("spEliminarUsuario", conexion);
            eliminarCliente.CommandType = CommandType.StoredProcedure;
            eliminarCliente.Parameters.AddWithValue("@cedUsu", cedula);

            try
            {
                conexion.Open();
                eliminarCliente.ExecuteNonQuery();
                conexion.Close();
                lblMensaje.Text = "Cliente eliminado correctamente.";
                lblMensaje.CssClass = "alert-success";
                consultarClientes();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al eliminar cliente: " + ex.Message;
                lblMensaje.CssClass = "alert-danger";
            }
        }
    }
}