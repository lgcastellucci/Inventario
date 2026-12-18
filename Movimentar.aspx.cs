using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using Inventario.Models;
using System.Data;
namespace Inventario
{
    public partial class Movimentar : Page
    {
        private const int MaxFotos = 5;
        private const int MaxBytesFoto = 5 * 1024 * 1024;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            txtChassi.Text = Db.Chassi(Request.QueryString["chassi"]);
            using (var db = Db.Abrir())
            {
                ddlLocal.DataSource = db.Query<Local>("SELECT Id, Nome + N' - ' + Cidade AS Nome FROM INV_Local WHERE Ativo = 1 ORDER BY Nome, Cidade").ToList();
                ddlLocal.DataBind();
                CarregarObservacaoVeiculo(db);
            }
        }

        private void CarregarObservacaoVeiculo(IDbConnection db, IDbTransaction tx = null)
        {
            var chassi = Db.Chassi(txtChassi.Text);
            var obs = chassi == "" ? null : db.Query<string>("SELECT ISNULL(Observacao, '') FROM INV_Veiculo WHERE Chassi = @chassi", new { chassi }, tx).ToList();
            var existe = obs != null && obs.Count > 0;
            txtObservacaoVeiculo.Enabled = !existe;
            txtChassi.Enabled = !existe;
            if (existe) txtObservacaoVeiculo.Text = obs[0];
        }

        protected void Salvar(object sender, EventArgs e)
        {
            var chassi = Db.Chassi(txtChassi.Text);
            var localId = int.Parse(ddlLocal.SelectedValue);
            if (chassi == "" || chassi.Length > 30)
            {
                Erro("Informe o chassi (até 30 caracteres) e o local.");
                return;
            }
            if (localId == 0)
            {
                Erro("Informe o local.");
                return;
            }

            string erroFotos;
            var fotos = LerFotos(out erroFotos);
            if (erroFotos != null)
            {
                Erro(erroFotos);
                return;
            }

            using (var db = Db.Abrir())
            using (var tx = db.BeginTransaction(IsolationLevel.Serializable))
            {
                var id = db.Query<int?>("SELECT Id FROM INV_Veiculo WHERE Chassi = @chassi", new { chassi }, tx).FirstOrDefault();
                CarregarObservacaoVeiculo(db, tx);
                if (id == null)
                {
                    if (!chkCadastrar.Checked)
                    {
                        pnlCadastrar.Visible = true;
                        Erro("Chassi não cadastrado. Confira o número e marque a opção para cadastrar.");
                        return;
                    }
                    id = db.ExecuteScalar<int>("INSERT INV_Veiculo (Chassi, Observacao) VALUES (@chassi, @obs); SELECT CAST(SCOPE_IDENTITY() AS INT)", new { chassi, obs = txtObservacaoVeiculo.Text.Trim() }, tx);
                }
                var atual = db.Query<int?>("SELECT LocalId FROM INV_vwLocalAtual WHERE VeiculoId = @id", new { id }, tx).FirstOrDefault();
                if (atual == localId)
                {
                    Erro("O veículo já está neste local.");
                    return;
                }
                var movimentacaoId = db.Query<int?>(
                    @"INSERT INV_Movimentacao (VeiculoId, LocalId, UsuarioId, DataHora, Observacao)
                      SELECT @id, l.Id, (SELECT Id FROM INV_Usuario WHERE Usuario = @usuario), @data, @observacao FROM INV_Local l WHERE l.Id = @localId AND l.Ativo = 1;
                      SELECT CASE WHEN @@ROWCOUNT = 0 THEN NULL ELSE CAST(SCOPE_IDENTITY() AS INT) END",
                    new { id, localId, usuario = User.Identity.Name, data = Db.Agora(), observacao = txtObservacao.Text.Trim() }, tx).FirstOrDefault();
                if (movimentacaoId == null)
                {
                    Erro("Escolha um local ativo.");
                    return;
                }
                foreach (var foto in fotos)
                {
                    db.Execute(
                        "INSERT INV_Movimentacao_Imagens (MovimentacaoId, ContentType, ImagemBase64) VALUES (@movimentacaoId, @contentType, @base64)",
                        new { movimentacaoId, contentType = foto.Item1, base64 = foto.Item2 }, tx);
                }
                tx.Commit();
            }
            Response.Redirect("~/Default.aspx?ok=1&chassi=" + Uri.EscapeDataString(chassi));
        }

        // As fotos chegam do navegador já reduzidas, em base64 (data URI), separadas por "|".
        // Confere o tipo real pelo conteúdo e o tamanho antes de gravar.
        private List<Tuple<string, string>> LerFotos(out string erro)
        {
            erro = null;
            var lista = new List<Tuple<string, string>>();
            var campo = Request.Form["hfFotos"];
            if (string.IsNullOrWhiteSpace(campo)) return lista;

            var itens = campo.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (itens.Length > MaxFotos)
            {
                erro = "Envie no máximo " + MaxFotos + " fotos por movimentação.";
                return lista;
            }
            foreach (var item in itens)
            {
                var virgula = item.IndexOf(',');
                var base64 = item.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && virgula >= 0 ? item.Substring(virgula + 1) : item;
                byte[] bytes;
                try { bytes = Convert.FromBase64String(base64); }
                catch (FormatException)
                {
                    erro = "Foto inválida. Tire ou escolha a foto novamente.";
                    return lista;
                }
                if (bytes.Length > MaxBytesFoto)
                {
                    erro = "Cada foto pode ter no máximo " + (MaxBytesFoto / 1024 / 1024) + " MB.";
                    return lista;
                }
                var tipo = TipoImagem(bytes);
                if (tipo == null)
                {
                    erro = "Arquivo inválido. Envie apenas imagens JPG, PNG, GIF ou WEBP.";
                    return lista;
                }
                lista.Add(Tuple.Create(tipo, Convert.ToBase64String(bytes)));
            }
            return lista;
        }

        private static string TipoImagem(byte[] b)
        {
            if (b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return "image/jpeg";
            if (b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return "image/png";
            if (b.Length > 6 && b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x38) return "image/gif";
            if (b.Length > 12 && b[0] == 0x52 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x46
                && b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50) return "image/webp";
            return null;
        }

        private void Erro(string mensagem)
        {
            litErro.Text = "<p class='erro' role='alert'>" + mensagem + "</p>";
        }
    }
}
