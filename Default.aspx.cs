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
            Response.Redirect("~/Default.aspx?chassi=" + Uri.EscapeDataString(Db.Chassi(Request.QueryString["chassi"])));
        }

        private void Carregar()
        {
            var chassi = Db.Chassi(Request.QueryString["chassi"]);
            if (chassi == "") return;
            using (var db = Db.Abrir())
            {
                var lista = db.Query<Passagem>(
                    @"SELECT m.Id, l.Nome, l.Cidade, m.DataHora, m.Observacao, m.Cancelada,
                             (SELECT COUNT(1) FROM INV_Movimentacao_Imagens i WHERE i.MovimentacaoId = m.Id) AS QuantidadeFotos
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      WHERE v.Chassi = @chassi ORDER BY m.DataHora DESC, m.Id DESC", new { chassi }).ToList();

                var atual = lista.FirstOrDefault(p => !p.Cancelada);
                IdAtual = atual == null ? 0 : atual.Id;

                var veiculo = db.Query<Veiculo>(
                    @"SELECT Id, Chassi, Observacao
                      FROM INV_Veiculo
                      WHERE Chassi = @chassi", new { chassi }).FirstOrDefault();

                if (atual == null)
                {
                    litAtual.Text = "<p>Nenhuma movimentação para este chassi.</p>";
                }
                else
                {
                    litAtual.Text = "";
                    if (Request.QueryString["ok"] == "1")
                    {
                        litAtual.Text = "<p class='aviso-ok' role='status'>Movido para " + Server.HtmlEncode(atual.Nome) + " - " + Server.HtmlEncode(atual.Cidade) + "</p>";
                    }
                    litAtual.Text = litAtual.Text + "<section class='atual'>";
                    litAtual.Text = litAtual.Text + "<small>Chassi " + Server.HtmlEncode(veiculo.Chassi) + "</small>";
                    litAtual.Text = litAtual.Text + "<small class='resumo-mov observacao'>" + Server.HtmlEncode(veiculo.Observacao) + "</small>";
                    litAtual.Text = litAtual.Text + "<strong>Está em: <small class='localCidade'>" + Server.HtmlEncode(atual.Nome) + " - " + Server.HtmlEncode(atual.Cidade) + "</small></strong>";
                    litAtual.Text = litAtual.Text + "<span>desde " + atual.DataHora.ToString("dd/MM/yyyy 'às' HH:mm") + "</span>";
                    litAtual.Text = litAtual.Text + "</section>";
                }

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
