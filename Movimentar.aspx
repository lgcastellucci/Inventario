<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movimentar.aspx.cs" Inherits="Inventario.Movimentar" %>

<asp:Content ContentPlaceHolderID="Conteudo" runat="server">
    <h1>Movimentar veículo</h1>
    <asp:Literal ID="litErro" runat="server" EnableViewState="false" />
    <label for="txtChassi">Chassi</label>
    <asp:TextBox ID="txtChassi" runat="server" CssClass="chassi" MaxLength="30" autocapitalize="characters" autocomplete="off" />
    <label for="txtObservacaoVeiculo">Observação do chassi/veículo (opcional)</label>
    <asp:TextBox ID="txtObservacaoVeiculo" runat="server" MaxLength="200" />
    <label for="ddlLocal">Foi para</label>
    <asp:DropDownList ID="ddlLocal" runat="server" AppendDataBoundItems="true" DataTextField="Nome" DataValueField="Id">
        <asp:ListItem Value="0" Text="Escolha o local" />
    </asp:DropDownList>
    <label for="txtObservacao">Observação (opcional)</label>
    <asp:TextBox ID="txtObservacao" runat="server" MaxLength="200" />
    <asp:Panel ID="pnlCadastrar" runat="server" Visible="false">
        <asp:CheckBox ID="chkCadastrar" runat="server" CssClass="marcar" Text="Cadastrar este chassi" />
    </asp:Panel>
    <asp:Button ID="btnSalvar" runat="server" Text="Salvar movimentação" OnClick="Salvar" />
</asp:Content>
