<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="LoanReport.aspx.cs" Inherits="Salon_Portal.LoanReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1"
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
                        <asp:Label ID="lblEmployeeCode" runat="server" CssClass="form-label" Text="Employee Code" />
                        <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="form-control" Width="350" />
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblEmployee" runat="server" CssClass="form-label" Text="Employees" />
                        <div><asp:DropDownList ID="ddlEmployees" runat="server" CssClass="form-control" Width="350"
                            >
                            <asp:ListItem Text="Please Select" Value="0" />
                        </asp:DropDownList></div>
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">                    
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <div><asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="350" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" /></div>
                        <div><asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" /></div>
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
                <LocalReport ReportPath="Reports\LoanReport.rdlc"></LocalReport>
            </rsweb:ReportViewer>
</ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlEmployees.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        }

        // Initialize Select2 on document ready
        $(document).ready(function () {
            initializeSelect2();
        });

        // Reinitialize Select2 after UpdatePanel updates
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            initializeSelect2();
        });
    </script>
</asp:Content>
