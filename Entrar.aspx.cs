using System;
using System.Web.UI;
using System.Web.Security;
using Dapper;
using Inventario.Models;
namespace Inventario
{
    public partial class Entrar : Page
    {
        protected void Acessar(object sender, EventArgs e)
        {
            const string sql = "SELECT Usuario FROM INV_Usuario WHERE Usuario = @usuario AND Senha = @senha";
            using (var db = Db.Abrir())
            {
                var usuario = db.QueryFirstOrDefault<string>(sql, new { usuario = txtUsuario.Text, senha = txtSenha.Text });
                if (!string.IsNullOrEmpty(usuario))
                {
                    FormsAuthentication.SetAuthCookie(usuario, true);
                    Response.Redirect("~/Default.aspx");
                }
            }
            System.Threading.Thread.Sleep(1500);
            litErro.Text = "<p class='erro' role='alert'>Usuário ou senha incorretos.</p>";
        }
    }
}
