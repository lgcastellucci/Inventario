<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movimentacoes.aspx.cs" Inherits="Inventario.Movimentacoes" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Ultimas movimentações</h1>
    <asp:Panel ID="pnlVazio" runat="server" Visible="false">
        <p>Nenhuma movimentação registrada.</p>
    </asp:Panel>
    <asp:Repeater ID="rptMovimentacoes" runat="server">
        <HeaderTemplate>
            <p class="legenda-movimentacoes">
                <span class="movimentacao-hoje">Hoje</span>
                <span class="movimentacao-ontem">Ontem</span>
                <span class="movimentacao-anterior">Anterior</span>
            </p>
            <ul class="movimentacoes-gerais">
        </HeaderTemplate>
        <ItemTemplate>
            <li class='<%# Inventario.Models.MovimentacaoResumo.ClasseData((Inventario.Models.MovimentacaoGeral)Container.DataItem) %>'>
                <%# Inventario.Models.MovimentacaoResumo.Html((Inventario.Models.MovimentacaoGeral)Container.DataItem) %>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
