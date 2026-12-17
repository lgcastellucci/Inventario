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
            int movimentacaoId;
            if (!int.TryParse(Request.QueryString["id"], out movimentacaoId) || movimentacaoId <= 0)
            {
                Erro("Movimentação inválida.");
                return;
            }

            using (var db = Db.Abrir())
            {
                var movimentacao = db.QueryFirstOrDefault<MovimentacaoFotos>(
                    @"SELECT m.Id, v.Chassi, l.Nome + N' - ' + l.Cidade AS Nome, m.DataHora, m.Observacao, m.Cancelada
                      FROM INV_Movimentacao m
                      JOIN INV_Veiculo v ON v.Id = m.VeiculoId
                      JOIN INV_Local l ON l.Id = m.LocalId
                      WHERE m.Id = @movimentacaoId", new { movimentacaoId });
                if (movimentacao == null)
                {
                    Erro("A movimentação não foi encontrada.");
                    return;
                }

                litMovimentacao.Text = string.Format(
                    "<p class='resumo-fotos'><strong>{0}</strong> · {1:dd/MM/yyyy HH:mm} · Chassi {2}{3}</p>",
                    Server.HtmlEncode(movimentacao.Nome), movimentacao.DataHora,
                    Server.HtmlEncode(movimentacao.Chassi),
                    movimentacao.Cancelada ? " · cancelada" : "");
                lnkVoltar.NavigateUrl = "~/Default.aspx?chassi=" + Uri.EscapeDataString(movimentacao.Chassi);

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
            public string Chassi { get; set; }
            public string Nome { get; set; }
            public DateTime DataHora { get; set; }
            public string Observacao { get; set; }
            public bool Cancelada { get; set; }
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
