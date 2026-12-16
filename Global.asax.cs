using System;
using System.Web;

namespace Inventario
{
    public class Aplicacao : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            if (!Request.IsLocal && !Request.IsSecureConnection)
                Response.Redirect("https://" + Request.Url.Host + Request.RawUrl);
        }
    }
}
