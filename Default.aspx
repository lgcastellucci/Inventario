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
                <small><%#: Eval("Cidade") %> &middot; <%#: Inventario.Models.Db.HaQuanto((DateTime)Eval("DataHora")) %> &middot; <span class="data-abs"><%#: Eval("DataHora", "{0:dd/MM/yyyy HH:mm}") %></span><%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                <small><%#: Eval("Observacao") %></small>
                <div class="historico-acoes">
                    <asp:HyperLink runat="server" CssClass="ver-fotos" Text='<%# (int)Eval("QuantidadeFotos") == 1 ? "Ver foto" : "Ver fotos (" + Eval("QuantidadeFotos") + ")" %>' NavigateUrl='<%# Eval("Id", "~/Fotos.aspx?id={0}") %>' Visible='<%# (int)Eval("QuantidadeFotos") > 0 %>' />
                    <span class="sem-fotos" Visible='<%# (int)Eval("QuantidadeFotos") == 0 %>' runat="server">Sem fotos</span>
                    <asp:LinkButton runat="server" CssClass="link cancelar-movimentacao" Text="Cancelar" ToolTip="Cancelar movimentação" aria-label="Cancelar movimentação" CommandArgument='<%# Eval("Id") %>' Visible='<%# !(bool)Eval("Cancelada") %>' OnClientClick="return confirm('Cancelar esta movimentação?');" />
                </div>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
