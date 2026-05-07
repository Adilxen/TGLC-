<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CustomerFeedbackQueue.aspx.cs" Inherits="Salon_Portal.CustomerFeedbackQueue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-loader-overlay {
            position: fixed;
            inset: 0;
            background: rgba(15, 23, 42, 0.45);
            backdrop-filter: blur(1.5px);
            display: none;
            align-items: center;
            justify-content: center;
            z-index: 2000;
        }

        .page-loader-overlay.active {
            display: flex;
        }

        .page-loader-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 14px 30px rgba(0, 0, 0, 0.2);
            padding: 14px 18px;
            display: inline-flex;
            align-items: center;
            gap: 10px;
            min-width: 220px;
        }

        .page-loader-spinner {
            width: 20px;
            height: 20px;
            border-radius: 50%;
            border: 3px solid #e5e7eb;
            border-top-color: #111827;
            animation: pageLoaderSpin 0.8s linear infinite;
        }

        .page-loader-text {
            font-size: 13px;
            color: #111827;
            font-weight: 600;
        }

        @keyframes pageLoaderSpin {
            to {
                transform: rotate(360deg);
            }
        }

        .feedback-page .sticky-heading {
            margin-top: 0;
            padding-top: 0;
        }

        .feedback-page .sticky-heading h1 {
            margin-top: 0 !important;
            margin-bottom: 6px;
        }

        #feedbackGridContainer {
            overflow-x: auto;
            overflow-y: auto;
            max-height: 540px;
            border: 1px solid #dee2e6;
        }

        .feedback-grid table {
            white-space: nowrap;
            width: max-content;
            min-width: 100%;
        }

        .feedback-grid th,
        .feedback-grid td {
            white-space: nowrap;
            vertical-align: top;
        }

        .feedback-grid thead th,
        .feedback-grid tr.feedback-sticky-header th {
            position: sticky;
            top: 0;
            z-index: 3;
            background-color: #6c757d;
            color: #fff;
        }

        .feedback-grid textarea {
            min-height: 60px;
            min-width: 260px;
        }

        .phone-visibility-toggle {
            border: none;
            background: transparent;
            color: #111827;
            cursor: pointer;
            padding: 0;
            font-size: 15px;
            line-height: 1;
        }

        .phone-value {
            display: none;
            font-weight: 600;
            letter-spacing: 0.2px;
        }

    </style>
    <script type="text/javascript">
        var queueLoaderHooksBound = false;

        function showQueueLoader() {
            var overlay = document.getElementById("queuePageLoader");
            if (overlay) {
                overlay.classList.add("active");
            }
        }

        function hideQueueLoader() {
            var overlay = document.getElementById("queuePageLoader");
            if (overlay) {
                overlay.classList.remove("active");
            }
        }

        function blockGridCopy(e) {
            if (e.ctrlKey && (e.key === "c" || e.key === "C")) {
                e.preventDefault();
                return false;
            }
            return true;
        }

        function togglePhoneValue(button) {
            var rowContainer = button.closest(".phone-cell");
            if (!rowContainer) {
                return false;
            }

            var currentPhoneValue = rowContainer.querySelector(".phone-value");
            var currentIcon = button.querySelector("i");
            if (!currentPhoneValue) {
                return false;
            }

            var isCurrentlyVisible = currentPhoneValue.style.display === "inline-block";
            var allPhoneValues = document.querySelectorAll(".phone-value");
            var allPhoneIcons = document.querySelectorAll(".phone-visibility-toggle");

            for (var i = 0; i < allPhoneValues.length; i++) {
                allPhoneValues[i].style.display = "none";
            }

            for (var j = 0; j < allPhoneIcons.length; j++) {
                allPhoneIcons[j].setAttribute("data-visible", "false");
                var icon = allPhoneIcons[j].querySelector(".icon-eye-toggle");
                if (icon) {
                    icon.classList.remove("fa-eye-slash");
                    icon.classList.add("fa-eye");
                }
            }

            // Second click on same row should re-hide it.
            if (isCurrentlyVisible) {
                return false;
            }

            currentPhoneValue.style.display = "inline-block";
            button.setAttribute("data-visible", "true");
            if (currentIcon) {
                currentIcon.classList.remove("fa-eye");
                currentIcon.classList.add("fa-eye-slash");
            }
            return false;
        }

        document.addEventListener("DOMContentLoaded", function () {
            var container = document.getElementById("feedbackGridContainer");
            if (!container) {
                return;
            }

            container.addEventListener("copy", function (e) { e.preventDefault(); });
            container.addEventListener("cut", function (e) { e.preventDefault(); });
            container.addEventListener("contextmenu", function (e) { e.preventDefault(); });
            container.addEventListener("keydown", blockGridCopy);
        });

        function initQueueLoaderHooks() {
            if (queueLoaderHooksBound) {
                return;
            }

            if (typeof (Sys) === "undefined" || !Sys.WebForms || !Sys.WebForms.PageRequestManager) {
                return;
            }

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_beginRequest(function () { showQueueLoader(); });
            prm.add_endRequest(function () { hideQueueLoader(); });
            queueLoaderHooksBound = true;
        }

        document.addEventListener("DOMContentLoaded", function () {
            initQueueLoaderHooks();
        });

        window.addEventListener("load", function () {
            hideQueueLoader();
            initQueueLoaderHooks();
        });

        if (typeof (Sys) !== "undefined" && Sys.Application) {
            Sys.Application.add_load(function () {
                hideQueueLoader();
                initQueueLoaderHooks();
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4 feedback-page">
        <div id="queuePageLoader" class="page-loader-overlay" aria-live="polite">
            <div class="page-loader-card">
                <span class="page-loader-spinner"></span>
                <span class="page-loader-text">Loading feedback queue...</span>
            </div>
        </div>
        <div class="sticky-heading">
            <h1>Customer Feedback Queue</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="row mb-3">
                        <div class="col-md-4">
                            <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label"></asp:Label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control"></asp:DropDownList>
                            <asp:Label ID="lblBranchMsg" runat="server" CssClass="error-message"></asp:Label>
                        </div>
                        <div class="col-md-8 d-flex align-items-end gap-2">
                            <asp:Button ID="btnRefresh" runat="server" Text="Refresh Queue" CssClass="btn btn-primary" BackColor="Black" OnClientClick="showQueueLoader();" OnClick="btnRefresh_Click" />
                            <asp:Button ID="btnOpenSummary" runat="server" Text="Open Summary Report" CssClass="btn btn-primary" BackColor="Black" OnClientClick="showQueueLoader();" OnClick="btnOpenSummary_Click" />
                            <asp:Label ID="lblMessage" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div id="feedbackGridContainer" class="gridview-scroll feedback-grid">
                        <asp:GridView ID="grdFeedbackQueue" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-striped" HeaderStyle-CssClass="feedback-sticky-header"
                            DataKeyNames="CustomerFeedback_Id" OnRowCommand="grdFeedbackQueue_RowCommand"
                            OnRowDataBound="grdFeedbackQueue_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="Date" DataField="Date" DataFormatString="{0:yyyy-MM-dd}" />
                                <asp:BoundField HeaderText="Customer Name" DataField="Customer_Name" />
                                <asp:TemplateField HeaderText="Customer Phone No">
                                    <ItemTemplate>
                                        <span class="phone-cell">
                                            <button type="button" class="phone-visibility-toggle" data-visible="false" title="Show/Hide Number" onclick="return togglePhoneValue(this);">
                                                <i class="fa-solid fa-eye icon-eye-toggle" aria-hidden="true"></i>
                                            </button>
                                            <span class="phone-value"><%# Eval("Customer_Phone_No") %></span>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Sale No" DataField="Sale_No" />
                                <asp:BoundField HeaderText="Services" DataField="Services" />

                                <asp:TemplateField HeaderText="Feedback Collected Person Name">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlReceptionist" runat="server" CssClass="form-control">
                                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Feedback">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFeedback" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="1000"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:Button ID="btnSubmitFeedback" runat="server" CssClass="btn btn-primary"
                                            BackColor="Black" Text="Submit" CommandName="SubmitFeedback"
                                            OnClientClick="showQueueLoader();"
                                            CommandArgument='<%# Container.DataItemIndex %>' />
                                        <asp:Label ID="lblRowError" runat="server" CssClass="error-message d-block"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="text-center mt-3">
                        <asp:Label ID="lblNoRecords" runat="server" Text="No pending records found." Visible="false" CssClass="error-message"></asp:Label>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
