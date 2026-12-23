<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Locais.aspx.cs" Inherits="Inventario.Locais" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <asp:Panel ID="pnlLista" runat="server">
        <h1 class="cabecalho-contagem">Locais <span class="contador" title="Locais cadastrados"><small>Qtd.</small><asp:Literal ID="litQuantidadeLocais" runat="server" /></span></h1>
        <asp:Repeater ID="rptLocais" runat="server">
            <HeaderTemplate>
                <ul class="locais">
            </HeaderTemplate>
            <ItemTemplate>
                <li class='<%# (bool)Eval("Ativo") ? "" : "inativo" %>'>
                    <a class="local-info" href='Veiculos.aspx?id=<%# Eval("Id") %>'>
                        <span>
                            <b><%# System.Web.HttpUtility.HtmlEncode(Eval("Nome")) %></b>
                            <small><%# System.Web.HttpUtility.HtmlEncode(Eval("Cidade")) %><%# (bool)Eval("Ativo") ? "" : " (inativo)" %></small>
                        </span>
                        <strong class="qtd" title="Veículos neste local"><%# Eval("Veiculos") %></strong>
                    </a>
                    <a class="local-editar" href='Locais.aspx?id=<%# Eval("Id") %>' title="Editar" aria-label="Editar local">
                        <svg width="18" height="18" aria-hidden="true">
                            <use href="Content/icones/icones.svg#editar"></use></svg></a>
                </li>
            </ItemTemplate>
            <FooterTemplate></ul></FooterTemplate>
        </asp:Repeater>
        <a class="botao" href="Locais.aspx?novo=1">Novo local</a>
    </asp:Panel>

    <asp:Panel ID="pnlCadastro" runat="server" Visible="false">
        <h1>
            <asp:Literal ID="litTitulo" runat="server" /></h1>
        <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
        <label for="txtNome">Nome</label>
        <asp:TextBox ID="txtNome" runat="server" MaxLength="80" />
        <label for="txtCidade">Cidade</label>
        <asp:TextBox ID="txtCidade" runat="server" MaxLength="60" />
        <asp:CheckBox ID="chkAtivo" runat="server" CssClass="marcar" Text="Ativo" Checked="true" />
        <asp:Button ID="btnSalvar" runat="server" Text="Salvar local" OnClick="Salvar" />
    </asp:Panel>
</asp:Content>
