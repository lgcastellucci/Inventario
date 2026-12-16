using System;
using System.Web.UI;
using System.Configuration;
using System.Web.Security;
namespace Inventario
{
    public partial class Entrar : Page
    {
        protected void Acessar(object sender, EventArgs e)
        {
            var usuario = ConfigurationManager.AppSettings["Usuario"];
            var senha = ConfigurationManager.AppSettings["Senha"];
            if (!string.IsNullOrEmpty(senha) && txtUsuario.Text == usuario && txtSenha.Text == senha)
            {
                FormsAuthentication.SetAuthCookie(usuario, true);
                Response.Redirect("~/Default.aspx");
            }
            System.Threading.Thread.Sleep(1500);
            litErro.Text = "<p class='erro' role='alert'>Usuário ou senha incorretos.</p>";
        }
    }
}
