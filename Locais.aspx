<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Locais.aspx.cs" Inherits="Inventario.Locais" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <asp:Panel ID="pnlLista" runat="server">
        <h1>Locais</h1>
        <a class="botao" href="Locais.aspx?novo=1">Novo local</a>
        <asp:Repeater ID="rptLocais" runat="server">
            <HeaderTemplate>
                <ul class="locais">
            </HeaderTemplate>
            <ItemTemplate>
                <li class='<%# (bool)Eval("Ativo") ? "" : "inativo" %>'>
                    <a class="local-info" href='Veiculos.aspx?id=<%# Eval("Id") %>'>
                        <span>
                            <b><%#: Eval("Nome") %></b>
                            <small><%#: Eval("Cidade") %><%# (bool)Eval("Ativo") ? "" : " (inativo)" %></small>
                        </span>
                        <strong class="qtd" title="Veículos neste local"><%# Eval("Veiculos") %></strong>
                    </a>
                    <a class="local-editar" href='Locais.aspx?id=<%# Eval("Id") %>' title="Editar" aria-label="Editar local">&#9998;</a>
                </li>
            </ItemTemplate>
            <FooterTemplate></ul></FooterTemplate>
        </asp:Repeater>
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
