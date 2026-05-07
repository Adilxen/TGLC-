<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="ExecutiveCardReplacement.aspx.cs" Inherits="Salon_Portal.ExecutiveCardReplacement, Salon Portal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Executive Card Replacement</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <asp:Label ID="lblMsg" runat="server" Visible="false" />

            <div class="row mt-3">
                <div class="col-md-4">
                    <asp:Label ID="lblMobile" runat="server" CssClass="form-label" Text="Customer Mobile" />
                    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="20" />
                </div>
                <div class="col-md-2 mt-4">
                    <asp:Button ID="btnFind" runat="server" Text="Find" CssClass="btn btn-dark" OnClick="btnFind_Click" />
                </div>
            </div>

            <asp:Panel ID="pnlDetails" runat="server" Visible="false" CssClass="mt-4">
                <asp:HiddenField ID="hdnCustomerId" runat="server" />
                <asp:HiddenField ID="hdnOldQrId" runat="server" />

                <div class="row">
                    <div class="col-md-6">
                        <asp:Label ID="lblCustomer" runat="server" CssClass="form-label fw-semibold" Text="Customer" />
                        <asp:Label ID="lblCustomerValue" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label ID="lblOldQr" runat="server" CssClass="form-label fw-semibold" Text="Current QR" />
                        <asp:Label ID="lblOldQrValue" runat="server" CssClass="form-control" />
                    </div>
                </div>

                <div class="row mt-3">
                    <div class="col-md-6">
                        <asp:Label ID="lblNewQr" runat="server" CssClass="form-label" Text="New QR (Unused)" />
                        <asp:DropDownList ID="ddlNewQr" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <asp:Label ID="lblReason" runat="server" CssClass="form-label" Text="Reason" />
                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" MaxLength="200" />
                    </div>
                </div>

                <div class="row mt-3">
                    <div class="col-md-3">
                        <asp:Label ID="lblStatus" runat="server" CssClass="form-label" Text="Old Card Status" />
                        <asp:DropDownList ID="ddlOldStatus" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Lost" Value="Lost" />
                            <asp:ListItem Text="Blocked" Value="Blocked" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3 mt-4">
                        <asp:Button ID="btnReplace" runat="server" Text="Replace Card" CssClass="btn btn-primary"
                            Style="background-color: black" OnClick="btnReplace_Click" />
                    </div>
                </div>
            </asp:Panel>
        </form>
    </div>
</asp:Content>
