<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DailySaleReport.aspx.cs"
    Inherits="Salon_Portal.DailySaleReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>
<%@ Register TagPrefix="rsweb" Namespace="Microsoft.Reporting.WebForms" Assembly="Microsoft.ReportViewer.WebForms" %>

<%--<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server"></rsweb:ReportViewer>
        </div>
    </form>
</body>
</html>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlEmployees.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <style>
        .custom-report-viewer {
            height: 466px; /* Adjust to your preferred height */
            overflow: auto; /* Allows scrolling if content overflows */
        }
    </style>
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
            <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>--%>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblServiceNo" runat="server" CssClass="form-label" Text="Sale No" />
                        <asp:TextBox ID="txtServiceNo" runat="server" CssClass="form-control" Width="350" />
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblStartDate" runat="server" CssClass="form-label" Text="Start Date" />
                        <asp:TextBox ID="txtStartDate" runat="server" type="Date" CssClass="form-control" Width="350"
                            class="form-control" MaxLength="13" />
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="form-label" Text=" End Date" />
                        <asp:TextBox ID="txtEndDate" runat="server" type="Date" CssClass="form-control"
                            Width="350"
                            class="form-control" MaxLength="13" />
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblEmployee" runat="server" CssClass="form-label" Text="Employees" />
                        <div>
                            <asp:DropDownList ID="ddlEmployees" runat="server" CssClass="form-control" Width="350">
                                <asp:ListItem Text="Please Select" Value="0" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <div>
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="350" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" />
                        </div>
                        <div>
                            <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" />
                        </div>
                    </div>
                </div>
            </div>
            <div>
                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Search"
                    BackColor="black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                    BackColor="black" OnClick="btnReset_Click" />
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
                    ClientIDMode="AutoID" Width="100%" Height="500px" AsyncRendering="False" style="margin-top: 0px">
                    <LocalReport ReportPath="Reports\SalesReport.rdlc"></LocalReport>
                </rsweb:ReportViewer>
            </div>
            <div style="margin-top: 30px; text-align: center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="False" Text="Sorry! No Records Found" CssClass="error-message" />
            </div>
            <div class="custom-report-container" style="height: 466px;">
            </div>
            <%--</ContentTemplate>
                </asp:UpdatePanel>--%>
        </form>
    </div>
</asp:Content>
