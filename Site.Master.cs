using System;
using System.Web.Security;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        public string NomeUsuario { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                using (var db = Db.Abrir())
                {
                    NomeUsuario = db.QueryFirstOrDefault<string>(
                        "SELECT Nome FROM INV_Usuario WHERE Usuario = @usuario",
                        new { usuario = Context.User.Identity.Name });
                    db.Execute(
                        "INSERT INTO INV_LogAcesso (Usuario, Pagina, Metodo, DataHora) VALUES (@usuario, @pagina, @metodo, @dataHora)",
                        new { usuario = Context.User.Identity.Name, pagina = Request.AppRelativeCurrentExecutionFilePath, metodo = Request.HttpMethod, dataHora = Db.Agora() });
                }

                if (string.IsNullOrWhiteSpace(NomeUsuario))
                {
                    throw new InvalidOperationException("O usuário autenticado não possui um nome de exibição cadastrado.");
                }
            }
        }

        protected void Sair(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect(FormsAuthentication.LoginUrl);
        }
    }
}
