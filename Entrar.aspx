<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Entrar.aspx.cs" Inherits="Inventario.Entrar" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Inventário de automóveis</h1>
    <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
    <label for="txtUsuario">Usuário</label>
    <asp:TextBox ID="txtUsuario" runat="server" autocapitalize="none" autocorrect="off" spellcheck="false" autocomplete="username" />
    <label for="txtSenha">Senha</label>
    <div class="senha-campo">
        <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" autocomplete="current-password" />
        <button id="btnMostrarSenha" type="button" class="mostrar-senha" aria-label="Mostrar senha" aria-pressed="false" title="Mostrar senha">
            <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                <g id="iconeOlho"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12z" /><circle cx="12" cy="12" r="3" /></g>
                <g id="iconeOlhoCortado" style="display:none"><path d="M3 3l18 18M10.6 5.2A11 11 0 0 1 12 5c6.5 0 10 7 10 7a17 17 0 0 1-3.1 4.1M6.2 6.2C3.5 8.2 2 12 2 12s3.5 7 10 7a10 10 0 0 0 4-.8M9.9 9.9a3 3 0 0 0 4.2 4.2" /></g>
            </svg>
        </button>
    </div>
    <asp:Button ID="btnEntrar" runat="server" Text="Entrar" OnClick="Acessar" />

    <script>
        (function () {
            var campo = document.getElementById('<%= txtSenha.ClientID %>');
            var botao = document.getElementById('btnMostrarSenha');
            var iconeOlho = document.getElementById('iconeOlho');
            var iconeOlhoCortado = document.getElementById('iconeOlhoCortado');

            botao.addEventListener('click', function () {
                var mostrar = campo.type === 'password';
                campo.type = mostrar ? 'text' : 'password';
                botao.setAttribute('aria-pressed', mostrar ? 'true' : 'false');
                botao.setAttribute('aria-label', mostrar ? 'Ocultar senha' : 'Mostrar senha');
                botao.title = mostrar ? 'Ocultar senha' : 'Mostrar senha';
                iconeOlho.style.display = mostrar ? 'none' : '';
                iconeOlhoCortado.style.display = mostrar ? '' : 'none';
            });
        })();
    </script>
</asp:Content>
