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
                var movimentacao = db.QueryFirstOrDefault<MovimentacaoFotos>(
                    @"SELECT m.Id, m.VeiculoId, v.Chassi, v.Observacao AS ObservacaoVeiculo, 
                             l.Nome AS LocalNome, l.Cidade AS LocalCidade,
                             m.DataHora, m.Observacao, m.Cancelada, u.Nome AS Usuario,
                             lo_ant.LocalAnteriorNome, lo_ant.LocalAnteriorCidade
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      LEFT JOIN INV_Usuario u ON u.Id = m.UsuarioId
                      OUTER APPLY (
                             SELECT TOP 1 lo.Nome AS LocalAnteriorNome, lo.Cidade AS LocalAnteriorCidade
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
                litVeiculo.Text = Cartao.Veiculo(movimentacao.Chassi, movimentacao.ObservacaoVeiculo,
                    atual == null ? null : atual.Nome, atual == null ? null : atual.Cidade, atual == null ? (DateTime?)null : atual.DataHora);


                var anterior = Server.HtmlEncode(movimentacao.LocalAnteriorNome);
                var cidadeAnterior = Server.HtmlEncode(movimentacao.LocalAnteriorCidade);
                var destino = Server.HtmlEncode(movimentacao.LocalNome);
                var cidade = Server.HtmlEncode(movimentacao.LocalCidade);

                string trajeto;
                if (string.IsNullOrWhiteSpace(movimentacao.LocalAnteriorNome))
                    trajeto = "Cadastro" + " &rarr; " + destino + " - " + cidade;
                else
                    trajeto = anterior + " - " + cidadeAnterior + " &rarr; " + destino + " - " + cidade;

                var detalhe = "<section class='resumo-fotos'>"
                    + "<span class='rotulo-mov'>Movimentação" + (movimentacao.Cancelada ? " · cancelada" : "") + "</span>"
                    + "<strong>" + trajeto + "</strong>"
                    + "<span>" + movimentacao.DataHora.ToString("dd/MM/yyyy 'às' HH:mm")
                    + (string.IsNullOrWhiteSpace(movimentacao.Usuario) ? "" : " · por " + Server.HtmlEncode(movimentacao.Usuario)) + "</span>";
                if (!string.IsNullOrWhiteSpace(movimentacao.Observacao))
                {
                    detalhe += "<p class='observacao'>" + Server.HtmlEncode(movimentacao.Observacao) + "</p>";
                }
                litMovimentacao.Text = detalhe + "</section>";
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

        private sealed class MovimentacaoFotos
        {
            public int Id { get; set; }
            public int VeiculoId { get; set; }
            public string Chassi { get; set; }
            public string ObservacaoVeiculo { get; set; }
            public string LocalAnteriorNome { get; set; }
            public string LocalAnteriorCidade { get; set; }
            public string LocalNome { get; set; }
            public string LocalCidade { get; set; }
            public DateTime DataHora { get; set; }
            public string Observacao { get; set; }
            public bool Cancelada { get; set; }
            public string Usuario { get; set; }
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
