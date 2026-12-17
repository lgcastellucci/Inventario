using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using Inventario.Models;
using System.Data;
namespace Inventario
{
    public partial class Movimentar : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            txtChassi.Text = Db.Chassi(Request.QueryString["chassi"]);
            using (var db = Db.Abrir())
            {
                ddlLocal.DataSource = db.Query<Local>("SELECT * FROM INV_Local WHERE Ativo = 1 ORDER BY Nome").ToList();
                ddlLocal.DataBind();
                CarregarObservacaoVeiculo(db);
            }
        }

        private void CarregarObservacaoVeiculo(IDbConnection db, IDbTransaction tx = null)
        {
            var chassi = Db.Chassi(txtChassi.Text);
            var obs = chassi == "" ? null : db.Query<string>("SELECT ISNULL(Observacao, '') FROM INV_Veiculo WHERE Chassi = @chassi", new { chassi }, tx).ToList();
            var existe = obs != null && obs.Count > 0;
            txtObservacaoVeiculo.Enabled = !existe;
            txtChassi.Enabled = !existe;
            if (existe) txtObservacaoVeiculo.Text = obs[0];
        }

        protected void Salvar(object sender, EventArgs e)
        {
            var chassi = Db.Chassi(txtChassi.Text);
            var localId = int.Parse(ddlLocal.SelectedValue);
            if (chassi == "" || chassi.Length > 30 || localId == 0)
            {
                Erro("Informe o chassi (até 30 caracteres) e o local.");
                return;
            }

            using (var db = Db.Abrir())
            using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
            {
                var id = db.Query<int?>("SELECT Id FROM INV_Veiculo WHERE Chassi = @chassi", new { chassi }, tx).FirstOrDefault();
                CarregarObservacaoVeiculo(db, tx);
                if (id == null)
                {
                    if (!chkCadastrar.Checked)
                    {
                        pnlCadastrar.Visible = true;
                        Erro("Chassi não cadastrado. Confira o número e marque a opção para cadastrar.");
                        return;
                    }
                    id = db.ExecuteScalar<int>("INSERT INV_Veiculo (Chassi, Observacao) VALUES (@chassi, @obs); SELECT CAST(SCOPE_IDENTITY() AS INT)", new { chassi, obs = txtObservacaoVeiculo.Text.Trim() }, tx);
                }
                var atual = db.Query<int?>("SELECT LocalId FROM INV_vwLocalAtual WHERE VeiculoId = @id", new { id }, tx).FirstOrDefault();
                if (atual == localId)
                {
                    Erro("O veículo já está neste local.");
                    return;
                }
                var inseridos = db.Execute(
                    @"INSERT INV_Movimentacao (VeiculoId, LocalId, UsuarioId, DataHora, Observacao)
                      SELECT @id, l.Id, (SELECT Id FROM INV_Usuario WHERE Usuario = @usuario), @data, @observacao FROM INV_Local l WHERE l.Id = @localId AND l.Ativo = 1",
                    new { id, localId, usuario = User.Identity.Name, data = Db.Agora(), observacao = txtObservacao.Text.Trim() }, tx);
                if (inseridos == 0)
                {
                    Erro("Escolha um local ativo.");
                    return;
                }
                tx.Commit();
            }
            Response.Redirect("~/Default.aspx?chassi=" + Uri.EscapeDataString(chassi));
        }

        private void Erro(string mensagem)
        {
            litErro.Text = "<p class='erro' role='alert'>" + mensagem + "</p>";
        }
    }
}
