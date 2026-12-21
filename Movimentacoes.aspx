<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movimentacoes.aspx.cs" Inherits="Inventario.Movimentacoes" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Ultimas movimentações realizadas</h1>
    <asp:Panel ID="pnlVazio" runat="server" Visible="false">
        <p>Nenhuma movimentação registrada.</p>
    </asp:Panel>
    <asp:Repeater ID="rptMovimentacoes" runat="server">
        <HeaderTemplate>
            <p class="legenda-movimentacoes"><span class="movimentacao-hoje">Hoje</span><span class="movimentacao-ontem">Ontem</span><span class="movimentacao-anterior">Anterior</span></p>
            <ul class="movimentacoes-gerais">
        </HeaderTemplate>
        <ItemTemplate>
            <li class='<%# ClasseData(((Inventario.MovimentacaoGeral)Container.DataItem).DataHora, Hoje) + (((Inventario.MovimentacaoGeral)Container.DataItem).Cancelada ? " movimentacao-cancelada" : "") %>'>
                <div class="movimentacao-veiculo">
                    <span>
                        <small class="rotulo">Chassi</small><span class="chassi"><%#: ((Inventario.MovimentacaoGeral)Container.DataItem).Chassi %></span>
                    </span>
                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(((Inventario.MovimentacaoGeral)Container.DataItem).VeiculoObservacao) %>'>
                        <span class="ocorrencia"><%#: ((Inventario.MovimentacaoGeral)Container.DataItem).VeiculoObservacao %></span>
                    </asp:PlaceHolder>
                </div>
                <span><%#: ((Inventario.MovimentacaoGeral)Container.DataItem).DataHora.ToString("dd/MM/yyyy 'às' HH:mm") %><asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(((Inventario.MovimentacaoGeral)Container.DataItem).Usuario) %>'> · <%#: ((Inventario.MovimentacaoGeral)Container.DataItem).Usuario %></asp:PlaceHolder></span>
                <strong class="movimentacao-trajeto"><%#: ((Inventario.MovimentacaoGeral)Container.DataItem).Trajeto %></strong>
                <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(((Inventario.MovimentacaoGeral)Container.DataItem).Observacao) %>'>
                    <span>Observação: <%#: ((Inventario.MovimentacaoGeral)Container.DataItem).Observacao %></span>
                </asp:PlaceHolder>
                <asp:PlaceHolder runat="server" Visible='<%# ((Inventario.MovimentacaoGeral)Container.DataItem).Cancelada %>'>
                    <strong>Movimentação cancelada</strong>
                </asp:PlaceHolder>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
