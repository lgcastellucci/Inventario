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
                    litAtual.Text += Cartao.Veiculo(veiculo.Chassi, veiculo.Observacao, atual.Nome, atual.Cidade, atual.DataHora);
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
