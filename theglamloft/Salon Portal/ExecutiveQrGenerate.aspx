<%@ Page Title="Executive QR Generation" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="ExecutiveQrGenerate.aspx.cs" Inherits="Salon_Portal.ExecutiveQrGenerate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Executive QR Generation</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <div class="row mt-2">
                <div class="col-md-6">
                    <asp:Label ID="lblBranch" runat="server" CssClass="form-label fw-semibold" Text="Branch" AssociatedControlID="ddlBranch" />
                    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select" Enabled="false"
                        OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged" />
                    <asp:Literal ID="litBranchHint" runat="server" EnableViewState="false" Visible="False" />
                </div>
            </div>

            <div class="row mt-3">
                <div class="col-md-6">
                    <asp:Label ID="lblQty" runat="server" CssClass="form-label fw-semibold" Text="Quantity (Count)" />
                    <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" MaxLength="4"
                        onkeypress="return event.charCode >= 48 && event.charCode <= 57" />
                    <asp:Label ID="lblMsg" runat="server" CssClass="error-message" Visible="false" />
                </div>
            </div>

            <div class="mt-3">
                <asp:Button ID="btnGenerate" runat="server" Text="Generate" CssClass="btn btn-dark"
                    OnClientClick="var b=this; setTimeout(function(){ b.disabled=true; b.value='Generating...'; }, 0);"
                    OnClick="btnGenerate_Click" UseSubmitBehavior="true" />
                <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-secondary"
                    OnClick="btnBack_Click" />
            </div>
        </form>
    </div>
</asp:Content>

