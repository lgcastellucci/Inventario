using System;
using System.Linq;
using System.Web.UI;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class Relatorios : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var veiculo = Request.QueryString["tipo"] == "veiculo";
            pnlVeiculo.Visible = veiculo;
            pnlLocais.Visible = !veiculo;
            abaVeiculo.Attributes["class"] = veiculo ? "ativa" : "";
            abaLocais.Attributes["class"] = veiculo ? "" : "ativa";
            if (IsPostBack) return;

            if (veiculo)
            {
                var chassi = Db.Chassi(Request.QueryString["chassi"]);
                txtChassi.Text = chassi;
                if (chassi != "") CarregarVeiculo(chassi);
            }
            else
            {
                CarregarLocais();
            }
        }

        protected void Gerar(object sender, EventArgs e)
        {
            Response.Redirect("~/Relatorios.aspx?tipo=veiculo&chassi=" + Uri.EscapeDataString(Db.Chassi(txtChassi.Text)));
        }

        private void CarregarLocais()
        {
            using (var db = Db.Abrir())
            {
                var locais = db.Query<Local>("SELECT Id, Nome, Cidade, Ativo FROM INV_Local ORDER BY Nome").ToList();
                var veiculos = db.Query<LocalVeiculo>(
                    @"SELECT a.LocalId, v.Chassi
                      FROM INV_vwLocalAtual a JOIN INV_Veiculo v ON v.Id = a.VeiculoId
                      ORDER BY v.Chassi").ToList();

                var porLocal = veiculos.GroupBy(v => v.LocalId)
                    .ToDictionary(g => g.Key, g => g.Select(v => v.Chassi).ToList());

                // Somente locais que contêm veículos
                var relatorio = locais.Where(l => porLocal.ContainsKey(l.Id))
                    .Select(l => new LocalRelatorio { Nome = l.Nome, Cidade = l.Cidade, Veiculos = porLocal[l.Id] })
                    .ToList();

                litTotal.Text = "<p>Total de veículos: " + veiculos.Count + "</p>"
                    + (relatorio.Count == 0 ? "<p>Nenhum local possui veículos.</p>" : "");
                rptLocais.DataSource = relatorio;
                rptLocais.DataBind();
            }
        }

        private void CarregarVeiculo(string chassi)
        {
            using (var db = Db.Abrir())
            {
                var movimentacoes = db.Query<Movimentacao>(
                    @"SELECT m.Id, l.Nome, l.Cidade, m.DataHora, m.Observacao, m.Cancelada
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      WHERE v.Chassi = @chassi ORDER BY m.DataHora DESC, m.Id DESC", new { chassi }).ToList();

                if (movimentacoes.Count == 0)
                {
                    litResumo.Text = "<p class='erro' role='alert'>Nenhuma movimentação para este chassi.</p>";
                    return;
                }

                var obsVeiculo = db.Query<string>("SELECT Observacao FROM INV_Veiculo WHERE Chassi = @chassi", new { chassi }).FirstOrDefault();
                var atual = movimentacoes.FirstOrDefault(p => !p.Cancelada);
                var validas = movimentacoes.Count(p => !p.Cancelada);
                var total = movimentacoes.Count;
                var canceladas = total - validas;
                var resumo = total + (total == 1 ? " movimentação" : " movimentações") + (canceladas == 0 ? "" : " (" + canceladas + (canceladas == 1 ? " cancelada)" : " canceladas)"));
                litResumo.Text = string.Format(
                    "<section class='atual'><small>Chassi</small><strong>{0}</strong>{3}<span>{1}</span><small class='resumo-mov'>{2}</small></section>",
                    Server.HtmlEncode(chassi),
                    atual == null ? "Sem local atual" : "Local atual: " + Server.HtmlEncode(atual.Nome + " - " + atual.Cidade),
                    resumo,
                    string.IsNullOrWhiteSpace(obsVeiculo) ? "" : "<small class='resumo-mov observacao'>Observação do veículo: " + Server.HtmlEncode(obsVeiculo) + "</small>");


                rptMovimentos.DataSource = movimentacoes;
                rptMovimentos.DataBind();
            }
        }
    }
}
