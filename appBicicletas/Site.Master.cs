using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar si hay una sesión activa
                string perfil = Session["perfil"] as string;

                if (string.IsNullOrEmpty(perfil)) // Si no hay sesión, asignar "Cliente" por defecto
                {
                    Session["perfil"] = "Cliente";
                }

                // Control de visibilidad según perfil
                bool esAdmin = Session["perfil"] != null && Session["perfil"].ToString() == "Administrador";

                linkVerBicicletas.Visible = esAdmin;
                linkVerClientes.Visible = esAdmin;
                linkVerReservas.Visible = esAdmin;

                // Cambiar el enlace de sesión
                if (Session["perfil"] != null && Session["perfil"].ToString() != "Cliente")
                {
                    linkIniciarSesion.InnerText = "Cerrar sesión";
                    linkIniciarSesion.HRef = "cerrarSesion.aspx"; // Redirigir a la página que cierra sesión
                }
                else
                {
                    linkIniciarSesion.InnerText = "Iniciar sesión";
                    linkIniciarSesion.HRef = "iniciarSesion.aspx"; // Redirigir a la página de inicio de sesión
                }
            }
        }
    }
}