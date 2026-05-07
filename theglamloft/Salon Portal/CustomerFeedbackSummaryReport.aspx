<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" Async="true" CodeBehind="CustomerFeedbackSummaryReport.aspx.cs" Inherits="Salon_Portal.CustomerFeedbackSummaryReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .summary-loader-overlay {
            position: fixed;
            inset: 0;
            background: rgba(15, 23, 42, 0.45);
            backdrop-filter: blur(1.5px);
            display: none;
            align-items: center;
            justify-content: center;
            z-index: 2100;
        }

        .summary-loader-overlay.active {
            display: flex;
        }

        .summary-loader-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 14px 30px rgba(0, 0, 0, 0.2);
            padding: 14px 18px;
            display: inline-flex;
            align-items: center;
            gap: 10px;
            min-width: 220px;
        }

        .summary-loader-spinner {
            width: 20px;
            height: 20px;
            border-radius: 50%;
            border: 3px solid #e5e7eb;
            border-top-color: #111827;
            animation: summaryLoaderSpin 0.8s linear infinite;
        }

        .summary-loader-text {
            font-size: 13px;
            color: #111827;
            font-weight: 600;
        }

        @keyframes summaryLoaderSpin {
            to {
                transform: rotate(360deg);
            }
        }
    </style>
    <script type="text/javascript">
        function showSummaryLoader() {
            var overlay = document.getElementById("summaryPageLoader");
            if (overlay) {
                overlay.classList.add("active");
            }
        }

        function hideSummaryLoader() {
            var overlay = document.getElementById("summaryPageLoader");
            if (overlay) {
                overlay.classList.remove("active");
            }
        }

        window.addEventListener("pageshow", function () {
            hideSummaryLoader();
        });

        window.addEventListener("load", function () {
            hideSummaryLoader();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div id="summaryPageLoader" class="summary-loader-overlay" aria-live="polite">
            <div class="summary-loader-card">
                <span class="summary-loader-spinner"></span>
                <span class="summary-loader-text">Preparing report...</span>
            </div>
        </div>
        <div class="sticky-heading">
            <h1 class="mt-1">Customer Feedback Summary Report</h1>
            <hr />
        </div>
        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <div class="row mb-3">
                <div class="col-sm-4 col-md-4">
                    <asp:Label ID="lblReportDate" runat="server" CssClass="form-label" Text="Report Date" />
                    <asp:TextBox ID="txtReportDate" runat="server" type="Date" CssClass="form-control" />
                    <asp:Label ID="lblDateMsg" runat="server" CssClass="error-message" />
                </div>
                <div class="col-sm-4 col-md-4">
                    <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control"></asp:DropDownList>
                    <asp:Label ID="lblBranchMsg" runat="server" CssClass="error-message" />
                </div>
                <div class="col-sm-4 col-md-4 d-flex align-items-end gap-2">
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" BackColor="Black" Text="Search" OnClientClick="showSummaryLoader();" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnBackToQueue" runat="server" CssClass="btn btn-primary" BackColor="Black" Text="Back To Queue" OnClientClick="showSummaryLoader();" OnClick="btnBackToQueue_Click" />
                </div>
            </div>

            <div id="whatsappSection" runat="server" style="display: none;">
                <asp:Button ID="btnSendToWhatsApp" runat="server" CssClass="btn btn-success" Text="Send PDF" OnClientClick="showSummaryLoader();" OnClick="btnSendToWhatsApp_Click" />
                <asp:Label ID="lblWhatsAppStatus" runat="server" CssClass="ms-2"></asp:Label>
            </div>

            <rsweb:ReportViewer ID="ReportViewerFeedbackSummary" runat="server" Width="100%" Height="850px" AsyncRendering="false" ShowExportControls="false">
                <LocalReport ReportPath="Reports\CustomerFeedbackSummary.rdlc"></LocalReport>
            </rsweb:ReportViewer>

            <div style="margin-top: 20px; text-align: center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found" CssClass="error-message" />
            </div>
        </form>
    </div>
</asp:Content>
