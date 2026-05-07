<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CustomerHistoryReport.aspx.cs"
    Inherits="Salon_Portal.CustomerHistoryReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlrpttype.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlEmployeeName.ClientID %>").select2({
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
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblReportType" runat="server" Text="Report Type" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlrpttype" runat="server" CssClass="form-control" Width="450">
                            <asp:ListItem Text="Please Select" Value="0" />
                            <asp:ListItem Text="Appointment History" Value="1" />
                            <asp:ListItem Text="Service History" Value="2" />
                            <asp:ListItem Text="Product History" Value="3" />
                        </asp:DropDownList></div>
                        <div><asp:Label ID="lblddlrpttypeMessage" runat="server" Text="" CssClass="error-message" /></div>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEmployeeName" runat="server" Text="Customers" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlEmployeeName" runat="server" CssClass="form-control" Width="450">
                        </asp:DropDownList></div>
                    </div>
                </div>
            </div>

            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblStartDate" runat="server" Text="Start Date" CssClass="form-label" />
                        <asp:TextBox ID="txtstartdate" runat="server" CssClass="form-control" TextMode="Date"
                            Width="450" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblenddate" runat="server" Text="End Date" CssClass="form-label" />
                        <asp:TextBox ID="txtenddate" runat="server" CssClass="form-control" TextMode="Date"
                            Width="450" />
                    </div>
                </div>
            </div>
            <%--<div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-4 col-md-4">
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                        <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" />
                    </div>
                </div>
            </div>--%>
            <div>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary"
                    BackColor="Black" OnClick="btnSearch_Click" />
            </div>
            <div style="margin-top: 30px; text-align:center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="False" Text="Sorry! No Records Found" CssClass="error-message" />
            </div>
                <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
                <rsweb:ReportViewer ID="ReportViewer12" runat="server" Height="450px" Width="1000px"></rsweb:ReportViewer>
</ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlrpttype.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlEmployeeName.ClientID %>").select2({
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

