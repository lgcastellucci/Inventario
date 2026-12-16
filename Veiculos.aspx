<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Veiculos.aspx.cs" Inherits="Inventario.Veiculos" %>
<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
<h1><asp:Literal ID="litNome" runat="server" Mode="Encode" /></h1>
<asp:Repeater ID="rptVeiculos" runat="server">
  <HeaderTemplate><ul></HeaderTemplate>
  <ItemTemplate>
    <li><a class="chassi" href='Default.aspx?chassi=<%# Uri.EscapeDataString((string)Container.DataItem) %>'><%#: Container.DataItem %></a></li>
  </ItemTemplate>
  <FooterTemplate></ul></FooterTemplate>
</asp:Repeater>
<p><asp:Literal ID="litTotal" runat="server" /></p>
</asp:Content>
