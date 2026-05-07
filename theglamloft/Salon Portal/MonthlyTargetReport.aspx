<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MonthlyTargetReport.aspx.cs"
    Inherits="Salon_Portal.MonthlyTargetReport1" %>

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
            <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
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
                        <asp:Label ID="lblStartDate" runat="server" CssClass="form-label" Text="Month" />
                        <asp:TextBox ID="txtStartDate" runat="server" type="month" CssClass="form-control"
                            Width="350"
                            class="form-control" MaxLength="13" />
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblEmployee" runat="server" CssClass="form-label" Text="Employees" />
                        <div><asp:DropDownList ID="ddlEmployees" runat="server" CssClass="form-control" Width="350" >
                            <asp:ListItem Text="Please Select" Value="0" />
                        </asp:DropDownList></div>
                    </div>
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <div><asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="350" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" /></div>
                        <div><asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" /></div>
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    
                    <%--<div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="form-label" Text="End Date" />
                        <asp:TextBox ID="txtEndDate" runat="server" type="Date" CssClass="form-control"
                            Width="450"
                            class="form-control" MaxLength="13" />
                    </div>--%>
                </div>
                <div>
                    <asp:Button ID="btnSaerch" runat="server" CssClass="btn btn-primary" Text="Search"
                        BackColor="black" OnClick="btnSaerch_Click" />
                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" BackColor="Black" Text="Reset" OnClick="btnReset_Click" />
                    <asp:Label ID="lblmsg" runat="server" Text="" Font-Bold="true" />
                </div>
                <div style="margin-top: 30px; text-align:center">
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="False" Text="Sorry! No Records Found" CssClass="error-message" />
                </div>
                <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
                <rsweb:ReportViewer ID="ReportViewer4" runat="server" Height="500px" Width="1200px"></rsweb:ReportViewer>
            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlEmployees.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlbranch.ClientID %>").select2({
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

