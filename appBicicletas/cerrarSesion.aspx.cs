using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appBicicletas
{
    public partial class cerrarSesion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear(); // Eliminar todas las variables de sesión
            Session.Abandon(); // Cerrar la sesión
            Response.Redirect("iniciarSesion.aspx"); // Redirigir a iniciar sesión

        }
    }
}