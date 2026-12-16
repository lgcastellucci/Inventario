using System;
using System.Configuration;
using System.Data.SqlClient;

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

        public static DateTime Agora()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "E. South America Standard Time");
        }
    }

    public class Local
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public bool Ativo { get; set; }
    }

    public class Passagem
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacao { get; set; }
        public bool Cancelada { get; set; }
    }
}
