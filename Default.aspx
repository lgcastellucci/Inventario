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

    <asp:Repeater ID="rptHistorico" runat="server">
        <HeaderTemplate>
            <h2>Histórico</h2>
            <ul class="historico historico-interativo">
        </HeaderTemplate>
        <ItemTemplate>
            <li class='<%# (bool)Eval("Cancelada") ? "cancelada" : "" %><%# (int)Eval("Id") > 0 && (int)Eval("Id") == IdAtual ? " atual-passo" : "" %>'>
                <asp:PlaceHolder runat="server" Visible='<%# (int)Eval("Id") == 0 %>'>
                    <b><%# System.Web.HttpUtility.HtmlEncode(Eval("Nome")) %></b>
                </asp:PlaceHolder>
                <asp:PlaceHolder runat="server" Visible='<%# (int)Eval("Id") > 0 %>'>
                    <a class="mov-link" href='<%# Eval("Id", "Fotos.aspx?id={0}") %>'>
                        <span class="mov-info">
                            <b><%# System.Web.HttpUtility.HtmlEncode(Eval("Nome")) %></b>
                            <span class="so-leitor" runat="server" visible='<%# (int)Eval("Id") == IdAtual %>'>Local atual</span>
                            <small><%# System.Web.HttpUtility.HtmlEncode(Eval("Cidade")) %><asp:PlaceHolder runat="server" Visible='<%# (DateTime)Eval("DataHora") != DateTime.MinValue %>'>&middot; <%# System.Web.HttpUtility.HtmlEncode(Inventario.Models.Db.HaQuanto((DateTime)Eval("DataHora"))) %> &middot; <span class="data-abs"><%# System.Web.HttpUtility.HtmlEncode(Eval("DataHora", "{0:dd/MM/yyyy HH:mm}")) %></span></asp:PlaceHolder>
                                <%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                            <small><%# System.Web.HttpUtility.HtmlEncode(Eval("Observacao")) %></small>
                        </span>
                        <span class="mov-lado">
                            <span class="mov-fotos" runat="server" visible='<%# (int)Eval("QuantidadeFotos") > 0 %>' title="Possui fotos">
                                <svg width="18" height="18" aria-hidden="true">
                                    <use href="Content/icones/icones.svg#camera"></use></svg>
                                <%# Eval("QuantidadeFotos") %><span class="so-leitor"> foto(s)</span>
                            </span>
                            <span class="mov-seta" aria-hidden="true">&rsaquo;</span>
                        </span>
                    </a>
                </asp:PlaceHolder>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
