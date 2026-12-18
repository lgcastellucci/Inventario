using System;
using System.Linq;
using System.Web.UI;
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

        private bool Formulario
        {
            get { return Id > 0 || Request.QueryString["novo"] == "1"; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlLista.Visible = !Formulario;
            pnlCadastro.Visible = Formulario;
            litTitulo.Text = Id > 0 ? "Editar local" : "Novo local";
            if (IsPostBack) return;
            using (var db = Db.Abrir())
            {
                if (Formulario)
                {
                    var local = Id == 0 ? null : db.Query<Local>("SELECT * FROM INV_Local WHERE Id = @Id", new { Id }).FirstOrDefault();
                    if (Id > 0 && local == null)
                    {
                        Response.Redirect("~/Locais.aspx");
                        return;
                    }
                    if (local != null)
                    {
                        txtNome.Text = local.Nome;
                        txtCidade.Text = local.Cidade;
                        chkAtivo.Checked = local.Ativo;
                    }
                    return;
                }
                var lista = db.Query<Local>(@"SELECT l.*, (SELECT COUNT(*) FROM INV_vwLocalAtual a WHERE a.LocalId = l.Id) AS Veiculos
                                              FROM INV_Local l ORDER BY l.Ativo DESC, l.Nome").ToList();
                litQuantidadeLocais.Text = lista.Count.ToString();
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
                Erro("Já existe um local com esse nome nessa cidade.");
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
