<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Entrar.aspx.cs" Inherits="Inventario.Entrar" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Inventário de automóveis</h1>
    <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
    <label for="txtUsuario">Usuário</label>
    <asp:TextBox ID="txtUsuario" runat="server" autocapitalize="none" autocorrect="off" spellcheck="false" autocomplete="username" />
    <label for="txtSenha">Senha</label>
    <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" autocomplete="current-password" />
    <label class="marcar">
        <input type="checkbox" onchange="document.getElementById('txtSenha').type = this.checked ? 'text' : 'password';" />
        Mostrar senha
    </label>
    <asp:Button ID="btnEntrar" runat="server" Text="Entrar" OnClick="Acessar" />
</asp:Content>
