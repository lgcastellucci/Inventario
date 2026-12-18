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
            <li class='<%# (bool)Eval("Cancelada") ? "cancelada" : "" %><%# (int)Eval("Id") == IdAtual ? " atual-passo" : "" %>'>
                <a class="mov-link" href='<%# Eval("Id", "Fotos.aspx?id={0}") %>'>
                    <span class="mov-info">
                        <b><%#: Eval("Nome") %></b>
                        <span class="so-leitor" runat="server" visible='<%# (int)Eval("Id") == IdAtual %>'>Local atual</span>
                        <small><%#: Eval("Cidade") %> &middot; <%#: Inventario.Models.Db.HaQuanto((DateTime)Eval("DataHora")) %> &middot; <span class="data-abs"><%#: Eval("DataHora", "{0:dd/MM/yyyy HH:mm}") %></span><%# (bool)Eval("Cancelada") ? " (cancelada)" : "" %></small>
                        <small><%#: Eval("Observacao") %></small>
                    </span>
                    <span class="mov-lado">
                        <span class="mov-fotos" runat="server" visible='<%# (int)Eval("QuantidadeFotos") > 0 %>' title="Possui fotos">
                            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z" /><circle cx="12" cy="13" r="4" /></svg>
                            <%# Eval("QuantidadeFotos") %><span class="so-leitor"> foto(s)</span>
                        </span>
                        <span class="mov-seta" aria-hidden="true">&rsaquo;</span>
                    </span>
                </a>
            </li>
        </ItemTemplate>
        <FooterTemplate></ul></FooterTemplate>
    </asp:Repeater>
</asp:Content>
