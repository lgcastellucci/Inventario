<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Relatorios.aspx.cs" Inherits="Inventario.Relatorios" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Relatórios</h1>
    <button type="button" class="imprimir" onclick="window.print()">
        <svg width="20" height="20" aria-hidden="true">
            <use href="Content/icones/icones.svg#imprimir"></use></svg>
        Imprimir relat&oacute;rio</button>
    <div class="abas">
        <a id="abaLocais" runat="server" href="Relatorios.aspx?tipo=locais">Veículos por local</a>
        <a id="abaVeiculo" runat="server" href="Relatorios.aspx?tipo=veiculo">Movimentações do veículo</a>
    </div>

    <asp:Panel ID="pnlLocais" runat="server" Visible="false">
        <asp:Literal ID="litTotal" runat="server" />
        <asp:Repeater ID="rptLocais" runat="server">
            <ItemTemplate>
                <section class="relatorio-local">
                    <header>
                        <span>
                            <b><%# System.Web.HttpUtility.HtmlEncode(Eval("Nome")) %></b>
                            <small><%# System.Web.HttpUtility.HtmlEncode(Eval("Cidade")) %></small>
                        </span>
                        <strong class="qtd"><%# ((System.Collections.Generic.List<string>)Eval("Veiculos")).Count %></strong>
                    </header>
                    <asp:Repeater runat="server" DataSource='<%# Eval("Veiculos") %>'>
                        <HeaderTemplate>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li class="chassi"><%# System.Web.HttpUtility.HtmlEncode(Container.DataItem) %></li>
                        </ItemTemplate>
                        <FooterTemplate></ul></FooterTemplate>
                    </asp:Repeater>
                </section>
            </ItemTemplate>
        </asp:Repeater>
    </asp:Panel>

    <asp:Panel ID="pnlVeiculo" runat="server" Visible="false" DefaultButton="btnGerar">
        <label for="txtChassi">Chassi</label>
        <asp:TextBox ID="txtChassi" runat="server" CssClass="chassi" MaxLength="30" autocapitalize="characters" autocomplete="off" />
        <asp:Button ID="btnGerar" runat="server" Text="Gerar relatório" OnClick="Gerar" />
        <asp:Literal ID="litResumo" runat="server" />
        <asp:Repeater ID="rptMovimentos" runat="server">
            <HeaderTemplate>
                <h2>Movimentações</h2>
                <ul class="historico">
            </HeaderTemplate>
            <ItemTemplate>
                <li class='<%# (bool)Eval("Cancelada") ? "cancelada" : "" %>'>
                    <b><%# System.Web.HttpUtility.HtmlEncode(Eval("Nome")) %></b>
                    <small><%# System.Web.HttpUtility.HtmlEncode(Eval("Cidade")) %> &middot; <%# System.Web.HttpUtility.HtmlEncode(Eval("DataHora", "{0:dd/MM/yyyy HH:mm}")) %><%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace((string)Eval("Observacao")) %>'>
                        <small class="observacao"><%# System.Web.HttpUtility.HtmlEncode(Eval("Observacao")) %></small>
                    </asp:PlaceHolder>
                </li>
            </ItemTemplate>
            <FooterTemplate></ul></FooterTemplate>
        </asp:Repeater>
    </asp:Panel>
</asp:Content>
