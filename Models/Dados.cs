using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Inventario.Models
{
    public static class Db
    {
        public static SqlConnection Abrir()
        {
            var c = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventario"].ConnectionString);
            try
            {
                c.Open();
                return c;
            }
            catch (Exception)
            {
                c.Dispose();
                throw new Exception("Não foi possível abrir a conexão com o banco de dados.");
            }
        }

        public static string Chassi(string valor)
        {
            return (valor ?? "").Replace(" ", "").ToUpperInvariant();
        }

        // Minúsculas, sem acentos e sem espaços. Grave o usuário sempre neste formato.
        public static string Login(string valor)
        {
            var letras = (valor ?? "").Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                            && !char.IsWhiteSpace(c));
            return new string(letras.ToArray()).Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        // "há 2 dias", "há 3 h", "agora"...
        public static string HaQuanto(DateTime data)
        {
            var d = Agora() - data;
            if (d.TotalMinutes < 1) return "agora";
            if (d.TotalMinutes < 60) return "há " + (int)d.TotalMinutes + " min";
            if (d.TotalHours < 24) return "há " + (int)d.TotalHours + " h";
            if (d.TotalDays < 2) return "ontem";
            if (d.TotalDays < 30) return "há " + (int)d.TotalDays + " dias";
            if (d.TotalDays < 365) { var m = (int)(d.TotalDays / 30); return "há " + m + (m == 1 ? " mês" : " meses"); }
            var a = (int)(d.TotalDays / 365);
            return "há " + a + (a == 1 ? " ano" : " anos");
        }

        public static DateTime Agora()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "E. South America Standard Time");
        }
    }

    public static class Cartao
    {
        // Bloco "Chassi / observação / Está em" usado na pesquisa e no detalhe da movimentação
        public static string Veiculo(string chassi, string observacao, string local, string cidade, DateTime? desde)
        {
            Func<string, string> h = System.Net.WebUtility.HtmlEncode;
            var onde = local == null
                ? "<strong>Sem movimentação ativa</strong>"
                : "<strong>Está em: <small class='localCidade'>" + h(local) + " - " + h(cidade) + "</small></strong>"
                    + "<span>desde " + desde.Value.ToString("dd/MM/yyyy 'às' HH:mm") + "</span>";
            return "<section class='atual'>"
                + "<small>Chassi " + h(chassi) + "</small>"
                + "<small class='resumo-mov observacao'>" + h(observacao) + "</small>"
                + onde + "</section>";
        }
    }

    public class Veiculo
    {
        public int Id { get; set; }
        public string Chassi { get; set; }
        public string Observacao { get; set; }
    }

    public class Local
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public bool Ativo { get; set; }
        public int Veiculos { get; set; }
    }

    public class LocalVeiculo
    {
        public int LocalId { get; set; }
        public string Chassi { get; set; }
        public string Observacao { get; set; }
    }

    public class LocalRelatorio
    {
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public List<string> Veiculos { get; set; }
    }

    public class Movimentacao
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacao { get; set; }
        public bool Cancelada { get; set; }
        public int QuantidadeFotos { get; set; }
    }

    public class MovimentacaoGeral
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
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
                if (string.IsNullOrWhiteSpace(LocalAnterior))
                    return "Cadastro \u2192 " + Local + " - " + Cidade;
                return LocalAnterior + " - " + CidadeAnterior + " \u2192 " + Local + " - " + Cidade;
            }
        }
    }

    public static class MovimentacaoResumo
    {
        public static string ClasseData(MovimentacaoGeral movimentacao)
        {
            var hoje = Db.Agora().Date;
            var classe = "";

            if (movimentacao != null)
            {
                if (movimentacao.DataHora.Date == hoje)
                    classe = "movimentacao-hoje";
                else if (movimentacao.DataHora.Date == hoje.AddDays(-1))
                    classe = "movimentacao-ontem";
                else if (movimentacao.DataHora.Date < hoje)
                    classe = "movimentacao-anterior";

                if (movimentacao.Cancelada)
                    classe += " movimentacao-cancelada";
            }

            return classe;
        }

        public static string Html(MovimentacaoGeral movimentacao)
        {
            Func<string, string> h = System.Net.WebUtility.HtmlEncode;
            var html = new StringBuilder();
            html.Append("<div class='movimentacao-veiculo'><span><small class='rotulo'>Chassi</small><span class='chassi'>")
                .Append(h(movimentacao.Chassi)).Append("</span></span>");
            if (!string.IsNullOrWhiteSpace(movimentacao.VeiculoObservacao))
                html.Append("<span class='ocorrencia'>").Append(h(movimentacao.VeiculoObservacao)).Append("</span>");
            html.Append("</div><span>").Append(h(movimentacao.DataHora.ToString("dd/MM/yyyy 'às' HH:mm")));
            if (!string.IsNullOrWhiteSpace(movimentacao.Usuario))
                html.Append(" · ").Append(h(movimentacao.Usuario));
            html.Append("</span><strong class='movimentacao-trajeto'>").Append(h(movimentacao.Trajeto)).Append("</strong>");
            if (!string.IsNullOrWhiteSpace(movimentacao.Observacao))
                html.Append("<span>Observação: ").Append(h(movimentacao.Observacao)).Append("</span>");
            if (movimentacao.Cancelada)
                html.Append("<strong class='movimentacao-cancelada-label'>Movimentação cancelada</strong>");
            return html.ToString();
        }
    }

    public static class Versao
    {
        private static string _texto;

        // Lê o versao.txt (gravado pelo GitHub Action no formato versao|commit|data).
        // Sem o arquivo, como no desenvolvimento local, mostra a data de compilação.
        public static string Texto
        {
            get { return _texto ?? (_texto = Carregar()); }
        }

        private static string Carregar()
        {
            try
            {
                var caminho = System.Web.Hosting.HostingEnvironment.MapPath("~/versao.txt");
                if (caminho != null && System.IO.File.Exists(caminho))
                {
                    var p = System.IO.File.ReadAllText(caminho).Trim().Split('|');
                    if (p.Length == 3) return "v" + p[0] + " \u00b7 " + p[2] + " \u00b7 " + p[1];
                }
            }
            catch (Exception)
            {
            }
            var dll = System.IO.File.GetLastWriteTime(typeof(Versao).Assembly.Location);
            return "desenvolvimento \u00b7 " + dll.ToString("dd/MM/yyyy HH:mm");
        }
    }
}
