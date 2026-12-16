<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Inventario.Default" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Onde está o veículo?</h1>
    <asp:Panel runat="server" DefaultButton="btnPesquisar">
        <label for="txtChassi">Chassi</label>
        <asp:TextBox ID="txtChassi" runat="server" CssClass="chassi" MaxLength="30" autocapitalize="characters" autocomplete="off" />
        <asp:Button ID="btnPesquisar" runat="server" Text="Pesquisar" OnClick="Pesquisar" />
    </asp:Panel>
    <asp:Literal ID="litAtual" runat="server" />
    <asp:HyperLink ID="lnkMovimentar" runat="server" CssClass="botao" Text="Movimentar este veículo" Visible="false" />
    <asp:Repeater ID="rptHistorico" runat="server" OnItemCommand="Cancelar">
        <HeaderTemplate>
            <h2>Histórico</h2>
            <ul class="historico">
        </HeaderTemplate>
        <ItemTemplate>
            <li class='<%# (bool)Eval("Cancelada") ? "cancelada" : "" %>'>
                <b><%#: Eval("Nome") %></b>
                <small><%#: Eval("Cidade") %>, <%#: Eval("DataHora", "{0:dd/MM/yyyy HH:mm}") %><%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                <small><%#: Eval("Observacao") %></small>
                <asp:LinkButton runat="server" CssClass="link" Text="Cancelar" CommandArgument='<%# Eval("Id") %>' Visible='<%# !(bool)Eval("Cancelada") %>' OnClientClick="return confirm('Cancelar esta movimentação?');" />
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
