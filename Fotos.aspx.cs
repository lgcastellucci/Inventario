using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class Fotos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            int movimentacaoId;
            if (!int.TryParse(Request.QueryString["id"], out movimentacaoId) || movimentacaoId <= 0)
            {
                Erro("Movimentação inválida.");
                return;
            }

            using (var db = Db.Abrir())
            {
                var movimentacao = db.QueryFirstOrDefault<MovimentacaoGeral>(
                    @"SELECT m.Id, m.VeiculoId, v.Chassi, v.Observacao AS VeiculoObservacao,
                              l.Nome AS Local, l.Cidade,
                              m.DataHora, m.Observacao, m.Cancelada, u.Nome AS Usuario,
                              lo_ant.LocalAnterior, lo_ant.CidadeAnterior
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      LEFT JOIN INV_Usuario u ON u.Id = m.UsuarioId
                      OUTER APPLY (
                             SELECT TOP 1 lo.Nome AS LocalAnterior, lo.Cidade AS CidadeAnterior
                             FROM INV_Movimentacao mo
                             JOIN INV_Local lo ON lo.Id = mo.LocalId
                             WHERE mo.VeiculoId = m.VeiculoId AND mo.Id < m.Id
                             ORDER BY mo.Id DESC
                      ) AS lo_ant
                      WHERE m.Id = @movimentacaoId", new { movimentacaoId });
                if (movimentacao == null)
                {
                    Erro("A movimentação não foi encontrada.");
                    return;
                }

                // Mesmo bloco da pesquisa: dados do veículo e onde ele está agora
                var atual = db.QueryFirstOrDefault<LocalAtual>(
                    @"SELECT TOP 1 l.Nome, l.Cidade, m.DataHora
                      FROM INV_Movimentacao m
                      JOIN INV_Local l ON l.Id = m.LocalId
                      WHERE m.VeiculoId = @VeiculoId AND m.Cancelada = 0
                      ORDER BY m.DataHora DESC, m.Id DESC", new { movimentacao.VeiculoId });
                litVeiculo.Text = Cartao.Veiculo(movimentacao.Chassi, movimentacao.VeiculoObservacao,
                    atual == null ? null : atual.Nome, atual == null ? null : atual.Cidade, atual == null ? (DateTime?)null : atual.DataHora);

                var classeData = MovimentacaoResumo.ClasseData(null);
                litMovimentacao.Text = "<section class='resumo-fotos " + classeData + "'>"
                    + "<span class='rotulo-mov'>Movimentação</span>"
                    + MovimentacaoResumo.Html(movimentacao)
                    + "</section>";

                lnkVoltar.NavigateUrl = "~/Default.aspx?chassi=" + Uri.EscapeDataString(movimentacao.Chassi);
                btnCancelar.Visible = !movimentacao.Cancelada;

                var imagens = db.Query<ImagemMovimentacao>(
                    @"SELECT ContentType, ImagemBase64
                      FROM INV_Movimentacao_Imagens
                      WHERE MovimentacaoId = @movimentacaoId ORDER BY Id", new { movimentacaoId }).ToList();
                if (imagens.Count == 0)
                {
                    litSemFotos.Text = "<p role='status'>Esta movimentação não possui fotos.</p>";
                    return;
                }

                var fotos = new List<FotoExibicao>();
                for (var indice = 0; indice < imagens.Count; indice++)
                {
                    var imagem = imagens[indice];
                    if (!TipoPermitido(imagem.ContentType))
                    {
                        Erro("Uma das imagens da movimentação possui um tipo inválido.");
                        return;
                    }

                    byte[] bytes;
                    try
                    {
                        bytes = Convert.FromBase64String(imagem.ImagemBase64 ?? "");
                    }
                    catch (FormatException)
                    {
                        Erro("Uma das imagens da movimentação está corrompida.");
                        return;
                    }

                    fotos.Add(new FotoExibicao
                    {
                        Url = "data:" + imagem.ContentType + ";base64," + Convert.ToBase64String(bytes),
                        Descricao = "Foto " + (indice + 1)
                    });
                }
                rptFotos.DataSource = fotos;
                rptFotos.DataBind();
            }
        }

        protected void Cancelar(object sender, EventArgs e)
        {
            int movimentacaoId;
            if (!int.TryParse(Request.QueryString["id"], out movimentacaoId) || movimentacaoId <= 0) return;
            string chassi;
            using (var db = Db.Abrir())
            {
                chassi = db.QueryFirstOrDefault<string>(
                    @"UPDATE INV_Movimentacao SET Cancelada = 1 WHERE Id = @movimentacaoId;
                      SELECT v.Chassi FROM INV_Movimentacao m JOIN INV_Veiculo v ON v.Id = m.VeiculoId WHERE m.Id = @movimentacaoId",
                    new { movimentacaoId });
            }
            Response.Redirect("~/Default.aspx?chassi=" + Uri.EscapeDataString(chassi ?? ""));
        }

        private static bool TipoPermitido(string tipo)
        {
            return string.Equals(tipo, "image/jpeg", StringComparison.OrdinalIgnoreCase)
                || string.Equals(tipo, "image/png", StringComparison.OrdinalIgnoreCase)
                || string.Equals(tipo, "image/gif", StringComparison.OrdinalIgnoreCase)
                || string.Equals(tipo, "image/webp", StringComparison.OrdinalIgnoreCase);
        }

        private void Erro(string mensagem)
        {
            litErro.Text = "<p class='erro' role='alert'>" + Server.HtmlEncode(mensagem) + "</p>";
        }

        private sealed class LocalAtual
        {
            public string Nome { get; set; }
            public string Cidade { get; set; }
            public DateTime DataHora { get; set; }
        }

        private sealed class ImagemMovimentacao
        {
            public string ContentType { get; set; }
            public string ImagemBase64 { get; set; }
        }

        private sealed class FotoExibicao
        {
            public string Url { get; set; }
            public string Descricao { get; set; }
        }
    }
}
