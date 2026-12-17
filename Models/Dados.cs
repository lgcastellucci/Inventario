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
            c.Open();
            return c;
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

        public static DateTime Agora()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "E. South America Standard Time");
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

    public class Passagem
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacao { get; set; }
        public bool Cancelada { get; set; }
        public int QuantidadeFotos { get; set; }
    }
}
