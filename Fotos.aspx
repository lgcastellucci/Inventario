<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Fotos.aspx.cs" Inherits="Inventario.Fotos" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <asp:Literal ID="litErro" runat="server" />
    <asp:Literal ID="litVeiculo" runat="server" />

    <div class="cabecalho-movimentacao">
        <h2>Detalhe da movimentação</h2>
        <button id="btnCancelar" runat="server" type="submit" class="cancelar-movimentacao" visible="false" causesvalidation="false" title="Cancelar movimentação" aria-label="Cancelar movimentação" onclick="if (!confirm('Cancelar esta movimentação?')) return false;" onserverclick="Cancelar">
            <svg width="20" height="20" aria-hidden="true">
                <use href="Content/icones/icones.svg#lixeira"></use>
            </svg>
        </button>
    </div>
    <asp:Literal ID="litMovimentacao" runat="server" />
    <asp:Repeater ID="rptFotos" runat="server">
        <HeaderTemplate>
            <h2>Fotos</h2>
            <div class="galeria-movimentacao">
        </HeaderTemplate>
        <ItemTemplate>
            <figure>
                <img data-ampliar src="<%# System.Web.HttpUtility.HtmlEncode(Eval("Url")) %>" alt="<%# System.Web.HttpUtility.HtmlEncode(Eval("Descricao")) %>" />
                <figcaption><%# System.Web.HttpUtility.HtmlEncode(Eval("Descricao")) %></figcaption>
            </figure>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>
    <asp:Literal ID="litSemFotos" runat="server" />
    <asp:HyperLink ID="lnkVoltar" runat="server" CssClass="botao" Text="Voltar ao histórico" />
</asp:Content>
