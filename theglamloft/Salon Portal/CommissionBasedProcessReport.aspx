<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CommissionBasedProcessReport.aspx.cs" Inherits="Salon_Portal.CommissionBasedProcessReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <form runat="server">

            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" 
                    DisplayAfter="0">
                    <ProgressTemplate>
                        <div class="modal" id="modal">
                            <div class="center">
                                <img src="Images_Server/Loader.gif" />
                            </div>
                        </div>
                        <script type="text/javascript">
                            // Show the modal and center elements when the update starts
                            document.querySelector('.modal').style.display = 'block';
                            document.querySelector('.center').style.display = 'block';
                        </script>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblStartDate" runat="server" CssClass="form-label" Text="Month" />
                        <asp:TextBox ID="txtStartDate" runat="server" type="month" CssClass="form-control"
                            Width="350"
                            class="form-control" MaxLength="13" />
                        <div>
                    <asp:Label ID="lblErrorMsg" runat="server" ForeColor="Red" Font-Bold="true" />
                </div>
                    </div>
                     <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="350" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" />
                        <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" />
                    </div>
                </div>
            </div>
            <div>
                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Search"
                    BackColor="black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                    BackColor="black" OnClick="btnReset_Click" />
            </div>
            <div style="margin-top: 30px; text-align:center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="False" Text="Sorry! No Records Found" CssClass="error-message" />
            </div>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server"
                BackColor="" InternalBorderStyle="Solid" InternalBorderColor="204, 204, 204"
                InternalBorderWidth="1px" ToolBarItemBorderStyle="Solid" ToolbarDividerColor=""
                ToolBarItemBorderColor="" ToolBarItemBorderWidth="1px" ToolBarItemPressedBorderStyle="Solid"
                ToolBarItemPressedBorderColor="51, 102, 153" ToolBarItemPressedBorderWidth="1px"
                ToolbarHoverBackgroundColor="" ToolBarItemHoverBackColor="" HighlightBackgroundColor=""
                ToolBarItemPressedHoverBackColor="153, 187, 226" SplitterBackColor="" ToolbarForegroundDisabledColor=""
                LinkDisabledColor="" ToolbarForegroundColor="" LinkActiveColor="" ToolbarHoverForegroundColor=""
                LinkActiveHoverColor="" PrimaryButtonBackgroundColor="" PrimaryButtonForegroundColor=""
                PrimaryButtonHoverBackgroundColor="" PrimaryButtonHoverForegroundColor="" SecondaryButtonBackgroundColor=""
                SecondaryButtonForegroundColor="" SecondaryButtonHoverBackgroundColor="" SecondaryButtonHoverForegroundColor=""
                ClientIDMode="AutoID" Width="1000px" Height="500px" AsyncRendering="False">
                <LocalReport ReportPath="Reports/CommissionBasedProcessReport.rdlc"></LocalReport>
            </rsweb:ReportViewer>
</ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
