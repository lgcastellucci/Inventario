<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Entrar.aspx.cs" Inherits="Inventario.Entrar" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Inventário de automóveis</h1>
    <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
    <label for="txtUsuario">Usuário</label>
    <asp:TextBox ID="txtUsuario" runat="server" autocapitalize="none" />
    <label for="txtSenha">Senha</label>
    <asp:TextBox ID="txtSenha" runat="server" TextMode="Password" />
    <asp:Button ID="btnEntrar" runat="server" Text="Entrar" OnClick="Acessar" />
</asp:Content>
