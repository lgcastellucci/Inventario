<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Veiculos.aspx.cs" Inherits="Inventario.Veiculos" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>
        <asp:Literal ID="litNome" runat="server" Mode="Encode" /></h1>
    <asp:Literal ID="litTotal" runat="server" />
    <asp:Repeater ID="rptVeiculos" runat="server">
        <HeaderTemplate>
            <ul class="veiculos">
        </HeaderTemplate>
        <ItemTemplate>
            <li><a href='Default.aspx?chassi=<%# Uri.EscapeDataString((string)Container.DataItem) %>'><span><small class="rotulo">Chassi</small><span class="chassi"><%#: Container.DataItem %></span></span><span class="seta" aria-hidden="true">&rsaquo;</span></a></li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>

</asp:Content>
