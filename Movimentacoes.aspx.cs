using System;
using System.Linq;
using System.Web.UI;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class Movimentacoes : Page
    {
        protected DateTime Hoje { get; private set; }

        public static string ClasseData(DateTime data, DateTime hoje)
        {
            if (data.Date == hoje.Date) return "movimentacao-hoje";
            if (data.Date == hoje.Date.AddDays(-1)) return "movimentacao-ontem";
            if (data.Date < hoje.Date) return "movimentacao-anterior";
            return "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            Hoje = Db.Agora().Date;

            using (var db = Db.Abrir())
            {
                var movimentacoes = db.Query<MovimentacaoGeral>(
                    @"SELECT v.Chassi, v.Observacao AS VeiculoObservacao,
                             l.Nome AS Local, l.Cidade, m.DataHora, m.Observacao,
                             m.Cancelada, u.Nome AS Usuario,
                             ant.LocalAnterior, ant.CidadeAnterior
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      LEFT JOIN INV_Usuario u ON u.Id = m.UsuarioId
                      OUTER APPLY (
                                    SELECT TOP 1 l1.Nome AS LocalAnterior, l1.Cidade AS CidadeAnterior
                                    FROM INV_Movimentacao m1
                                    JOIN INV_Local l1 ON l1.Id = m1.LocalId
                                    WHERE m1.VeiculoId = m.VeiculoId AND m1.Id < m.Id
                                    ORDER BY m1.DataHora DESC, m1.Id DESC
                      ) AS ant
                      ORDER BY m.DataHora DESC, m.Id DESC").ToList();

                pnlVazio.Visible = movimentacoes.Count == 0;
                rptMovimentacoes.DataSource = movimentacoes;
                rptMovimentacoes.DataBind();
            }
        }
    }

    public class MovimentacaoGeral
    {
        public string Chassi { get; set; }
        public string VeiculoObservacao { get; set; }
        public string Local { get; set; }
        public string Cidade { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacao { get; set; }
        public bool Cancelada { get; set; }
        public string Usuario { get; set; }
        public string LocalAnterior { get; set; }
        public string CidadeAnterior { get; set; }
        public string Trajeto
        {
            get
            {
                string trajeto;
                if (string.IsNullOrWhiteSpace(LocalAnterior))
                    trajeto = "Cadastro" + " \u2192 " + Local + " - " + Cidade;
                else
                    trajeto = LocalAnterior + " - " + CidadeAnterior + " \u2192 " + Local + " - " + Cidade;

                return trajeto;
            }
        }
    }
}
