using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class Default : Page
    {
        protected int IdAtual { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtChassi.Text = Db.Chassi(Request.QueryString["chassi"]);
                Carregar();
            }
        }

        protected void Pesquisar(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx?chassi=" + Uri.EscapeDataString(Db.Chassi(txtChassi.Text)));
        }

        protected void Cancelar(object source, RepeaterCommandEventArgs e)
        {
            using (var db = Db.Abrir())
            {
                db.Execute("UPDATE INV_Movimentacao SET Cancelada = 1 WHERE Id = @id", new { id = Convert.ToInt32(e.CommandArgument) });
            }
            Response.Redirect(Request.RawUrl);
        }

        private void Carregar()
        {
            var chassi = Db.Chassi(Request.QueryString["chassi"]);
            if (chassi == "") return;
            using (var db = Db.Abrir())
            {
                var lista = db.Query<Passagem>(
                    @"SELECT m.Id, l.Nome, l.Cidade, m.DataHora, m.Observacao, m.Cancelada
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      WHERE v.Chassi = @chassi ORDER BY m.DataHora DESC, m.Id DESC", new { chassi }).ToList();

                var atual = lista.FirstOrDefault(p => !p.Cancelada);
                IdAtual = atual == null ? 0 : atual.Id;
                litAtual.Text = atual == null
                    ? "<p>Nenhuma movimentação para este chassi.</p>"
                    : string.Format("<section class='atual'><small>Chassi {2}</small><strong>{0}</strong><span>desde {1:dd/MM/yyyy 'às' HH:mm}</span></section>",
                        Server.HtmlEncode(atual.Nome), atual.DataHora, Server.HtmlEncode(chassi));

                lnkMovimentar.NavigateUrl = "~/Movimentar.aspx?chassi=" + Uri.EscapeDataString(chassi);
                lnkMovimentar.Visible = true;

                var encontrado = lista.Count > 0;
                pnlPesquisa.Visible = !encontrado;
                rptHistorico.Visible = encontrado;
                rptHistorico.DataSource = lista;
                rptHistorico.DataBind();
            }
        }
    }
}
