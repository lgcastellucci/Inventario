using System;
using System.Linq;
using System.Web.UI;
using Dapper;
using Inventario.Models;

namespace Inventario
{
    public partial class Veiculos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            int.TryParse(Request.QueryString["id"], out id);
            using (var db = Db.Abrir())
            {
                litNome.Text = db.Query<string>("SELECT Nome + N' - ' + Cidade FROM INV_Local WHERE Id = @id", new { id }).FirstOrDefault();
                var lista = db.Query<LocalVeiculo>(
                    "SELECT v.Chassi, ISNULL(v.Observacao, '') AS Observacao FROM INV_vwLocalAtual a JOIN INV_Veiculo v ON v.Id = a.VeiculoId WHERE a.LocalId = @id ORDER BY v.Chassi",
                    new { id }).ToList();
                litTotal.Text = "<p class=\"total\">Veículos neste local: <b>" + lista.Count + "</b></p>";
                rptVeiculos.DataSource = lista;
                rptVeiculos.DataBind();
            }
        }
    }
}
