<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Veiculos.aspx.cs" Inherits="Inventario.Veiculos" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1 class="cabecalho-contagem">
        <asp:Literal ID="litNome" runat="server" Mode="Encode" />
        <span class="contador" title="Veículos neste local"><small>Qtd.</small><asp:Literal ID="litTotal" runat="server" /></span></h1>
    <asp:Repeater ID="rptVeiculos" runat="server">
        <HeaderTemplate>
            <ul class="veiculos">
        </HeaderTemplate>
        <ItemTemplate>
            <li>
                <a href='Default.aspx?chassi=<%# Uri.EscapeDataString(((Inventario.Models.LocalVeiculo)Container.DataItem).Chassi) %>'>
                    <span>
                        <small class="rotulo">Chassi</small><span class="chassi"><%# System.Web.HttpUtility.HtmlEncode(((Inventario.Models.LocalVeiculo)Container.DataItem).Chassi) %></span>
                    </span>
                    <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrWhiteSpace(((Inventario.Models.LocalVeiculo)Container.DataItem).Observacao) %>'>
                        <span class="ocorrencia"><%# System.Web.HttpUtility.HtmlEncode(((Inventario.Models.LocalVeiculo)Container.DataItem).Observacao) %></span>
                    </asp:PlaceHolder>
                    <span class="seta" aria-hidden="true">&rsaquo;</span>
                </a>
            </li>
        </ItemTemplate>
        <FooterTemplate>
            </ul>
        </FooterTemplate>
    </asp:Repeater>

</asp:Content>
