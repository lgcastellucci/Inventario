<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Fotos.aspx.cs" Inherits="Inventario.Fotos" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Fotos da movimentação</h1>
    <asp:Literal ID="litMovimentacao" runat="server" />
    <asp:Literal ID="litErro" runat="server" />
    <asp:Repeater ID="rptFotos" runat="server">
        <HeaderTemplate><div class="galeria-movimentacao"></HeaderTemplate>
        <ItemTemplate>
            <figure>
                <img data-ampliar src="<%#: Eval("Url") %>" alt="<%#: Eval("Descricao") %>" />
                <figcaption><%#: Eval("Descricao") %></figcaption>
            </figure>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>
    <asp:Literal ID="litSemFotos" runat="server" />
    <asp:HyperLink ID="lnkVoltar" runat="server" CssClass="botao" Text="Voltar ao histórico" />
</asp:Content>
