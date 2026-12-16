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
                litAtual.Text = atual == null
                    ? "<p>Nenhuma movimentação para este chassi.</p>"
                    : string.Format("<section class='atual'><span>{0} está em</span><strong>{1}</strong><span>{2}, desde {3:dd/MM/yyyy HH:mm}</span></section>",
                        Server.HtmlEncode(chassi), Server.HtmlEncode(atual.Nome), Server.HtmlEncode(atual.Cidade), atual.DataHora);

                lnkMovimentar.NavigateUrl = "~/Movimentar.aspx?chassi=" + Uri.EscapeDataString(chassi);
                lnkMovimentar.Visible = true;
                rptHistorico.Visible = lista.Count > 0;
                rptHistorico.DataSource = lista;
                rptHistorico.DataBind();
            }
        }
    }
}
