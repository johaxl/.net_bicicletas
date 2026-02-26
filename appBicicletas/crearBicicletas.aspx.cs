using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class crearBicicletas : System.Web.UI.Page
    {
        string cadenaConexion;
        SqlConnection conexion;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;
            this.conexion = new SqlConnection(cadenaConexion);

            if (!IsPostBack)
            {
                consultarBicicletas();
            }

            if (Request.QueryString["handler"] == "MostrarImagen" && Request.QueryString["id"] != null)
            {
                MostrarImagen(Request.QueryString["id"]);
            }
        }

        protected void btnCrearRegistro_Click(object sender, EventArgs e)
        {
            Response.Redirect("registroBicicletas.aspx");
        }

        // Método para consultar todas las bicicletas y mostrarlas en el GridView
        public void consultarBicicletas()
        {
            SqlCommand comandoConsultar = new SqlCommand("spSeleccionarBici", this.conexion);
            comandoConsultar.CommandType = CommandType.StoredProcedure;

            try
            {
                this.conexion.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(comandoConsultar);
                DataTable dataTableBicicletas = new DataTable();
                adaptador.Fill(dataTableBicicletas);

                gvBicicletas.DataSource = dataTableBicicletas;
                gvBicicletas.DataBind();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                this.conexion.Close();
            }
        }

        private void MostrarImagen(string id)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                SqlCommand cmd = new SqlCommand("spconsultarBicicleta", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idBici", id);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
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

        // Eventos para editar y actualizar filas en el GridView
        protected void gvBicicletas_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvBicicletas.EditIndex = e.NewEditIndex;
            consultarBicicletas();
        }

        protected void gvBicicletas_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int idBici = Convert.ToInt32(gvBicicletas.DataKeys[e.RowIndex].Value);
            string marca = ((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string modelo = ((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            int size = Convert.ToInt32(((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[3].Controls[0]).Text);
            float peso = float.Parse(((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[4].Controls[0]).Text);
            string categoria = ((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
            string color = ((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[6].Controls[0]).Text;
            int descuento = Convert.ToInt32(((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[7].Controls[0]).Text);
            string disponibilidad = ((TextBox)gvBicicletas.Rows[e.RowIndex].Cells[8].Controls[0]).Text;

            FileUpload fuImagen = (FileUpload)gvBicicletas.Rows[e.RowIndex].FindControl("fuImagen");
            byte[] imagenBytes = null;

            if (fuImagen != null && fuImagen.HasFile)
            {
                imagenBytes = fuImagen.FileBytes;
            }

            try
            {
                SqlCommand cmd = new SqlCommand("spActualizarBici", this.conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idBici", idBici);
                cmd.Parameters.AddWithValue("@marcaBici", marca);
                cmd.Parameters.AddWithValue("@modeloBici", modelo);
                cmd.Parameters.AddWithValue("@sizeBici", size);
                cmd.Parameters.AddWithValue("@pesoBici", peso);
                cmd.Parameters.AddWithValue("@catBici", categoria);
                cmd.Parameters.AddWithValue("@colorBici", color);
                cmd.Parameters.AddWithValue("@descuBici", descuento);
                cmd.Parameters.AddWithValue("@dispBici", disponibilidad);

                if (imagenBytes != null)
                {
                    cmd.Parameters.AddWithValue("@imagenBici", imagenBytes);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@imagenBici", DBNull.Value);
                }

                this.conexion.Open();
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
            }
            finally
            {
                this.conexion.Close();
                gvBicicletas.EditIndex = -1;
                consultarBicicletas();
            }
        }



        protected void gvBicicletas_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvBicicletas.EditIndex = -1;
            consultarBicicletas();
        }

        protected void gvBicicletas_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < gvBicicletas.DataKeys.Count)
            {
                int idBici = Convert.ToInt32(gvBicicletas.DataKeys[e.RowIndex].Value);

                try
                {
                    using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                    {
                        SqlCommand comandoEliminar = new SqlCommand("spEliminarBici", conexion);
                        comandoEliminar.CommandType = CommandType.StoredProcedure;
                        comandoEliminar.Parameters.AddWithValue("@idBici", idBici);

                        conexion.Open();
                        comandoEliminar.ExecuteNonQuery();
                    }

                    // Recarga el GridView después de eliminar
                    consultarBicicletas();
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
            }
        }
    }
}
