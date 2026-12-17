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
            const string sql = "SELECT Usuario, Senha FROM INV_Usuario WHERE Usuario = @usuario";
            using (var db = Db.Abrir())
            {
                var conta = db.QueryFirstOrDefault(sql, new { usuario = Db.Login(txtUsuario.Text) });
                // A senha é comparada aqui para diferenciar maiúsculas, minúsculas, acentos e espaços
                if (conta != null && string.Equals((string)conta.Senha, txtSenha.Text, StringComparison.Ordinal))
                {
                    FormsAuthentication.SetAuthCookie((string)conta.Usuario, true);
                    Response.Redirect("~/Default.aspx");
                }
            }
            System.Threading.Thread.Sleep(1500);
            litErro.Text = "<p class='erro' role='alert'>Usuário ou senha incorretos.</p>";
        }
    }
}
