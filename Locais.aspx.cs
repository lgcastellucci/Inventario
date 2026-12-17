using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using Inventario.Models;
using System.Data.SqlClient;
namespace Inventario
{
    public partial class Locais : Page
    {
        private int Id
        {
            get { int id; int.TryParse(Request.QueryString["id"], out id); return id; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            using (var db = Db.Abrir())
            {
                var lista = db.Query<Local>(@"SELECT l.*, (SELECT COUNT(*) FROM INV_vwLocalAtual a WHERE a.LocalId = l.Id) AS Veiculos
                                              FROM INV_Local l ORDER BY l.Ativo DESC, l.Nome").ToList();
                var local = lista.FirstOrDefault(l => l.Id == Id);
                if (local != null)
                {
                    txtNome.Text = local.Nome;
                    txtCidade.Text = local.Cidade;
                    chkAtivo.Checked = local.Ativo;
                }
                rptLocais.DataSource = lista;
                rptLocais.DataBind();
            }
        }

        protected void Salvar(object sender, EventArgs e)
        {
            var local = new Local { Id = Id, Nome = txtNome.Text.Trim(), Cidade = txtCidade.Text.Trim(), Ativo = chkAtivo.Checked };
            if (local.Nome == "" || local.Cidade == "")
            {
                Erro("Preencha nome e cidade.");
                return;
            }
            try
            {
                using (var db = Db.Abrir())
                {
                    db.Execute(local.Id == 0
                        ? "INSERT INV_Local (Nome, Cidade, Ativo) VALUES (@Nome, @Cidade, @Ativo)"
                        : "UPDATE INV_Local SET Nome=@Nome, Cidade=@Cidade, Ativo=@Ativo WHERE Id=@Id", local);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number != 2627 && ex.Number != 2601) throw;
                Erro("Já existe um local com esse nome.");
                return;
            }
            Response.Redirect("~/Locais.aspx");
        }

        private void Erro(string mensagem)
        {
            litErro.Text = "<p class='erro' role='alert'>" + mensagem + "</p>";
        }
    }
}
