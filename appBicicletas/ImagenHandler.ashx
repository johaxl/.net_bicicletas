<%@ WebHandler Language="C#" Class="ImagenHandler" %>

using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class ImagenHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string idBici = context.Request.QueryString["id"];  // Obtener el idBici desde la query string

        if (!string.IsNullOrEmpty(idBici))
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexionBicicletas"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spconsultarBicicleta", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idBici", idBici);
                cmd.Parameters.AddWithValue("@marcaBici", DBNull.Value);  // Pasamos NULL a los demás parámetros
                cmd.Parameters.AddWithValue("@modeloBici", DBNull.Value);
                cmd.Parameters.AddWithValue("@disponibilidadBici", DBNull.Value);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        if (reader["imagenBici"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])reader["imagenBici"];
                            context.Response.ContentType = "image/jpeg";  // Asegúrate de cambiar el tipo MIME si usas otro tipo de imagen (png, gif, etc.)
                            context.Response.BinaryWrite(imageBytes);
                        }
                        else
                        {
                            context.Response.Write("Imagen no encontrada.");
                        }
                    }
                    else
                    {
                        context.Response.Write("Bicicleta no encontrada.");
                    }
                }
                catch (Exception ex)
                {
                    context.Response.Write("Error: " + ex.Message);
                }
            }
        }
        else
        {
            context.Response.Write("ID de bicicleta no proporcionado.");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
