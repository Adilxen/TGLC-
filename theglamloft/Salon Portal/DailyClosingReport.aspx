<%@ Page Language="C#" Async="true" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DailyClosingReport.aspx.cs"
    Inherits="Salon_Portal.DailyClosingReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                                <asp:Label ID="lblStartDate" runat="server" CssClass="form-label" Text="Start Date" />
                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" Width="350"
                                    TextMode="Date" />
                                <asp:Label ID="lblstartdatemsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblEndDate" runat="server" CssClass="form-label" Text="End Date" />
                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" Width="350"
                                    TextMode="Date" />
                                <asp:Label ID="lblenddatemsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="Label1" runat="server" CssClass="form-label" Text="Branch" />
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="350" Enabled="false">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" BackColor="black" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary" BackColor="black" />
                    </div>
                    <div class="mb-3 form-group mt-3" id="whatsappSection" runat="server" style="display:none;">
                        <asp:Button ID="btnSendToWhatsApp" runat="server" 
                            Text="Send PDF to WhatsApp" 
                            CssClass="btn btn-success" 
                            BackColor="green" 
                            OnClick="btnSendToWhatsApp_Click" />
                        <asp:Label ID="lblWhatsAppStatus" runat="server" CssClass="error-message" />
                    </div>
<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>


                    <div id="reportViewerContainer" style="width: 100%; height: 600px; overflow: auto; border: 1px solid #ccc;">

                        <rsweb:ReportViewer ID="ReportViewer15" runat="server"
                            Width="100%" Height="100%" SizeToReportContent="true"
                            ShowExportControls="false" ShowPrintButton="false">
                        </rsweb:ReportViewer>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>

    </div>

    <script type="text/javascript">
        function adjustReportViewerHeight() {
            var container = document.getElementById('reportViewerContainer');
            container.style.height = (window.innerHeight - 100) + 'px'; // Adjust 100px offset as needed
        }

        // Adjust height on page load and window resize
        window.onload = adjustReportViewerHeight;
        window.onresize = adjustReportViewerHeight;
    </script>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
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


