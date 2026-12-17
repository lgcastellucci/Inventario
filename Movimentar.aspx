<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movimentar.aspx.cs" Inherits="Inventario.Movimentar" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Movimentar veículo</h1>
    <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
    <label for="txtChassi">Chassi</label>
    <asp:TextBox ID="txtChassi" runat="server" CssClass="chassi" MaxLength="30" autocapitalize="characters" autocomplete="off" />
    <label for="txtObservacaoVeiculo">Observação do chassi/veículo (opcional)</label>
    <asp:TextBox ID="txtObservacaoVeiculo" runat="server" MaxLength="200" />
    <label for="ddlLocal">Foi para</label>
    <asp:DropDownList ID="ddlLocal" runat="server" AppendDataBoundItems="true" DataTextField="Nome" DataValueField="Id">
        <asp:ListItem Value="0" Text="Escolha o local" />
    </asp:DropDownList>
    <label for="txtObservacao">Observação (opcional)</label>
    <asp:TextBox ID="txtObservacao" runat="server" MaxLength="200" />
    <label>Fotos (opcional, até 5)</label>
    <button type="button" id="btnCamera" class="botao">Tirar foto</button>
    <button type="button" id="btnGaleria" class="botao">Escolher da galeria</button>
    <input type="file" id="inputCamera" accept="image/*" capture="environment" hidden />
    <input type="file" id="inputGaleria" accept="image/*" multiple hidden />
    <div id="fotosMsg" class="erro" role="alert" hidden></div>
    <div id="fotosPrev" class="fotos-prev"></div>
    <input type="hidden" id="hfFotos" name="hfFotos" value="<%= Server.HtmlEncode(Request.Form["hfFotos"] ?? "") %>" />
    <asp:Panel ID="pnlCadastrar" runat="server" Visible="false">
        <asp:CheckBox ID="chkCadastrar" runat="server" CssClass="marcar" Text="Cadastrar este chassi" />
    </asp:Panel>
    <asp:Button ID="btnSalvar" runat="server" Text="Salvar movimentação" OnClick="Salvar" />

    <style>
        .fotos-prev {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin-top: 12px
        }

            .fotos-prev .foto {
                width: calc(50% - 4px)
            }

            .fotos-prev img {
                width: 100%;
                height: 140px;
                object-fit: cover;
                border-radius: 8px;
                display: block
            }

            .fotos-prev button {
                width: 100%;
                min-height: 40px;
                margin-top: 4px
            }
    </style>
    <script>
        (function () {
            var MAX = 5, LADO = 1600;
            var hf = document.getElementById('hfFotos');
            var prev = document.getElementById('fotosPrev');
            var msg = document.getElementById('fotosMsg');
            var salvar = document.getElementById('btnSalvar');
            var fotos = hf.value ? hf.value.split('|').filter(Boolean) : [];
            var pendentes = 0;

            function aviso(t) { msg.textContent = t || ''; msg.hidden = !t; }
            function atualizar() {
                hf.value = fotos.join('|');
                salvar.disabled = pendentes > 0;
                prev.innerHTML = '';
                fotos.forEach(function (d, i) {
                    var box = document.createElement('div'); box.className = 'foto';
                    var img = new Image(); img.src = d; img.alt = 'Foto ' + (i + 1);
                    var rm = document.createElement('button'); rm.type = 'button'; rm.className = 'botao'; rm.textContent = 'Remover';
                    rm.onclick = function () { fotos.splice(i, 1); aviso(''); atualizar(); };
                    box.appendChild(img); box.appendChild(rm); prev.appendChild(box);
                });
            }
            function carregar(file) {
                if (window.createImageBitmap) return createImageBitmap(file);
                return new Promise(function (ok, falha) {
                    var url = URL.createObjectURL(file), img = new Image();
                    img.onload = function () { URL.revokeObjectURL(url); ok(img); };
                    img.onerror = function () { falha(); };
                    img.src = url;
                });
            }
            // Reduz para no máximo 1600px e converte para JPEG (foto de celular tem vários MB).
            function reduzir(file) {
                return carregar(file).then(function (bmp) {
                    var w = bmp.width, h = bmp.height, s = Math.min(1, LADO / Math.max(w, h));
                    var c = document.createElement('canvas');
                    c.width = Math.round(w * s); c.height = Math.round(h * s);
                    c.getContext('2d').drawImage(bmp, 0, 0, c.width, c.height);
                    var q = 0.85, d;
                    do { d = c.toDataURL('image/jpeg', q); q -= 0.1; } while (d.length > 2e6 && q > 0.3);
                    return d;
                });
            }
            function adicionar(lista) {
                aviso('');
                var arquivos = Array.prototype.slice.call(lista);
                arquivos.forEach(function (f) {
                    if (fotos.length + pendentes >= MAX) { aviso('Máximo de ' + MAX + ' fotos por movimentação.'); return; }
                    pendentes++; atualizar();
                    reduzir(f).then(function (d) { fotos.push(d); })
                        .catch(function () { aviso('Não foi possível ler uma das fotos.'); })
                        .then(function () { pendentes--; atualizar(); });
                });
            }
            function ligar(btn, input) {
                document.getElementById(btn).onclick = function () { input.click(); };
                input.onchange = function () { var l = input.files; adicionar(l); input.value = ''; };
            }
            ligar('btnCamera', document.getElementById('inputCamera'));
            ligar('btnGaleria', document.getElementById('inputGaleria'));
            atualizar();
        })();
    </script>
</asp:Content>
