<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Inventario.Default" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">

    <asp:Panel ID="pnlPesquisa" runat="server" DefaultButton="btnPesquisar">
        <h1>Onde está o veículo?</h1>
        <label for="txtChassi">Chassi</label>
        <asp:TextBox ID="txtChassi" runat="server" CssClass="chassi" MaxLength="30" autocapitalize="characters" autocomplete="off" />
        <asp:Button ID="btnPesquisar" runat="server" Text="Pesquisar" OnClick="Pesquisar" />
    </asp:Panel>
    <asp:Literal ID="litAtual" runat="server" />
    <asp:HyperLink ID="lnkMovimentar" runat="server" CssClass="botao" Text="Movimentar veículo" Visible="false" />
    <asp:Repeater ID="rptHistorico" runat="server" OnItemCommand="Cancelar">
        <HeaderTemplate>
            <h2>Histórico</h2>
            <ul class="historico">
        </HeaderTemplate>
        <ItemTemplate>
            <li class='<%# (bool)Eval("Cancelada") ? "cancelada" : "" %><%# (int)Eval("Id") == IdAtual ? " atual-passo" : "" %>'>
                <b><%#: Eval("Nome") %></b>
                <small><%#: Eval("Cidade") %> &middot; <%#: Eval("DataHora", "{0:dd/MM/yyyy HH:mm}") %><%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                <small><%#: Eval("Observacao") %></small>
                <asp:LinkButton runat="server" CssClass="link" Text="&#10005;" ToolTip="Cancelar movimentação" aria-label="Cancelar movimentação" CommandArgument='<%# Eval("Id") %>' Visible='<%# !(bool)Eval("Cancelada") %>' OnClientClick="return confirm('Cancelar esta movimentação?');" />
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
