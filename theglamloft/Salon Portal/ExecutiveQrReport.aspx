<%@ Page Title="Executive QR Report" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="ExecutiveQrReport.aspx.cs" Inherits="Salon_Portal.ExecutiveQrReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .exec-qr-report .exec-qr-page-title {
            font-size: 1.5rem;
            font-weight: 600;
            letter-spacing: -0.02em;
            margin-bottom: 0;
        }
        .exec-qr-report .exec-qr-filters {
            border: 1px solid #dee2e6;
            border-radius: 0.5rem;
            background: #fff;
            box-shadow: 0 0.0625rem 0.25rem rgba(0, 0, 0, 0.05);
        }
        .exec-qr-report .exec-qr-filters__head {
            background: #212529;
            color: #fff;
            font-size: 0.8125rem;
            font-weight: 600;
            letter-spacing: 0.06em;
            padding: 0.625rem 1rem;
            text-transform: uppercase;
        }
        .exec-qr-report .exec-qr-filters .form-label {
            font-size: 0.8125rem;
            font-weight: 600;
            color: #495057;
            margin-bottom: 0.375rem;
        }
        .exec-qr-report .exec-qr-filters .form-control,
        .exec-qr-report .exec-qr-filters .form-select {
            font-size: 0.875rem;
            border-color: #ced4da;
        }
        .exec-qr-report .exec-qr-toolbar {
            display: flex;
            flex-direction: row;
            flex-wrap: wrap;
            align-items: center;
            justify-content: flex-end;
            gap: 0.5rem;
            margin-top: 1rem;
            padding-top: 1rem;
            border-top: 1px solid #e9ecef;
        }
        .exec-qr-report .exec-qr-toolbar input[type="submit"],
        .exec-qr-report .exec-qr-toolbar input[type="button"] {
            flex: 0 0 auto;
            width: auto !important;
            min-width: 8.5rem;
            height: 2.375rem;
            padding: 0.375rem 1rem;
            line-height: 1.5;
            white-space: nowrap;
        }
        .exec-qr-report .exec-qr-section {
            border: 1px solid #dee2e6;
            border-radius: 0.5rem;
            background: #fff;
            box-shadow: 0 0.0625rem 0.25rem rgba(0, 0, 0, 0.05);
            margin-top: 1rem;
        }
        .exec-qr-report .exec-qr-section__head {
            background: #212529;
            color: #fff;
            font-size: 0.8125rem;
            font-weight: 600;
            letter-spacing: 0.06em;
            padding: 0.625rem 1rem;
            text-transform: uppercase;
            border-radius: 0.5rem 0.5rem 0 0;
        }
        .exec-qr-report .exec-qr-summary-row {
            display: flex;
            flex-wrap: wrap;
            gap: 0.75rem;
            padding: 1rem;
        }
        .exec-qr-report .exec-qr-stat {
            flex: 1 1 7rem;
            min-width: 7rem;
            border: 1px solid #e9ecef;
            border-radius: 0.375rem;
            padding: 0.625rem 0.75rem;
            text-align: center;
        }
        .exec-qr-report .exec-qr-stat__label {
            font-size: 0.6875rem;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 0.04em;
            color: #6c757d;
            margin-bottom: 0.25rem;
        }
        .exec-qr-report .exec-qr-stat__value {
            font-size: 1.375rem;
            font-weight: 700;
            line-height: 1.2;
        }
        .exec-qr-report .exec-qr-stat--total    .exec-qr-stat__value { color: #212529; }
        .exec-qr-report .exec-qr-stat--unused   .exec-qr-stat__value { color: #6c757d; }
        .exec-qr-report .exec-qr-stat--assigned .exec-qr-stat__value { color: #198754; }
        .exec-qr-report .exec-qr-stat--blocked  .exec-qr-stat__value { color: #dc3545; }
        .exec-qr-report .exec-qr-stat--lost     .exec-qr-stat__value { color: #fd7e14; }
        .exec-qr-report .exec-qr-grid-info {
            font-size: 0.8125rem;
            color: #6c757d;
            padding: 0.75rem 1rem 0;
        }
        .exec-qr-report .exec-qr-grid-wrap {
            padding: 0 1rem 1rem;
            overflow-x: auto;
        }
        .exec-qr-report .exec-qr-grid-wrap table {
            font-size: 0.8125rem;
        }
        .exec-qr-report .exec-qr-viewer-wrap {
            border: 1px solid #dee2e6;
            border-radius: 0.5rem;
            overflow: hidden;
            background: #fff;
            margin-top: 1rem;
        }
        .exec-qr-report .select2-container {
            display: block;
        }
        .exec-qr-report .select2-container--default .select2-selection--single {
            min-height: 38px;
            border: 1px solid #ced4da !important;
            border-radius: 0.375rem !important;
            background-color: #fff;
        }
        .exec-qr-report .select2-container--default .select2-selection--single .select2-selection__rendered {
            line-height: 36px;
            padding-left: 0.75rem;
            padding-right: 2rem;
            font-size: 0.875rem;
        }
        .exec-qr-report .select2-container--default .select2-selection--single .select2-selection__arrow {
            height: 36px;
        }
        .exec-qr-report .select2-container--default.select2-container--focus .select2-selection--single,
        .exec-qr-report .select2-container--default.select2-container--open .select2-selection--single {
            border-color: #86b7fe !important;
            box-shadow: 0 0 0 0.2rem rgba(13, 110, 253, 0.15);
        }
    </style>
    <script type="text/javascript">
        function execQrReportInitSelect2() {
            if (typeof $ === 'undefined' || !$.fn.select2) return;
            var $root = $(".exec-qr-report");
            var $b = $("#<%= ddlBatch.ClientID %>");
            var $s = $("#<%= ddlQrStatus.ClientID %>");
            if ($b.length && !$b.data('select2')) {
                $b.select2({
                    placeholder: "Search or select batch...",
                    allowClear: true,
                    width: '100%',
                    dropdownParent: $root
                });
            }
            if ($s.length && !$s.data('select2')) {
                $s.select2({
                    placeholder: "Status...",
                    allowClear: false,
                    width: '100%',
                    minimumResultsForSearch: 0,
                    dropdownParent: $root
                });
            }
        }
        if (window.addEventListener) {
            window.addEventListener('load', execQrReportInitSelect2, false);
        } else {
            window.attachEvent('onload', execQrReportInitSelect2);
        }
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4 exec-qr-report">
        <div class="sticky-heading mb-3">
            <h1 class="mt-1 exec-qr-page-title">
                <asp:Literal ID="litReportTitle" runat="server" Text="Executive QR report" />
            </h1>
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <asp:Label ID="lblMsg" runat="server" Visible="false" CssClass="d-none" />

            <div class="exec-qr-filters mb-3">
                <div class="exec-qr-filters__head">Filters</div>
                <div class="card-body p-3">
                    <div class="row g-3 align-items-end">
                        <div class="col-12 col-md-6 col-xl-3">
                            <asp:Label ID="lblWorkBranch" runat="server" CssClass="form-label" Text="Branch" AssociatedControlID="ddlWorkBranch" />
                            <asp:DropDownList ID="ddlWorkBranch" runat="server" CssClass="form-select" Enabled="false"
                                OnSelectedIndexChanged="ddlWorkBranch_SelectedIndexChanged" />
                            <asp:Literal ID="litWorkBranchHint" runat="server" EnableViewState="false" Visible="False" />
                        </div>
                        <div class="col-12 col-md-6 col-xl-3">
                            <asp:Label ID="lblBatch" runat="server" CssClass="form-label" Text="Batch" AssociatedControlID="ddlBatch" />
                            <asp:DropDownList ID="ddlBatch" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-6 col-md-3 col-xl-2">
                            <asp:Label ID="lblGenFrom" runat="server" CssClass="form-label" Text="Generated from" AssociatedControlID="txtBatchGenFrom" />
                            <asp:TextBox ID="txtBatchGenFrom" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-6 col-md-3 col-xl-2">
                            <asp:Label ID="lblGenTo" runat="server" CssClass="form-label" Text="Generated to" AssociatedControlID="txtBatchGenTo" />
                            <asp:TextBox ID="txtBatchGenTo" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-12 col-md-12 col-xl-5">
                            <asp:Label ID="lblQrStatus" runat="server" CssClass="form-label" Text="QR status" AssociatedControlID="ddlQrStatus" />
                            <asp:DropDownList ID="ddlQrStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="All statuses" Selected="True" />
                                <asp:ListItem Value="Unused" Text="Unused" />
                                <asp:ListItem Value="Assigned" Text="Assigned" />
                                <asp:ListItem Value="Blocked" Text="Blocked" />
                                <asp:ListItem Value="Lost" Text="Lost" />
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="exec-qr-toolbar">
                        <asp:Button ID="btnLoadBatch" runat="server" Text="Load report" CssClass="btn btn-dark"
                            OnClick="btnLoadBatch_Click" />
                        <asp:Button ID="btnExportPdf" runat="server" Text="Export PDF" CssClass="btn btn-outline-dark"
                            OnClick="btnExportPdf_Click" />
                        <asp:Button ID="btnExportWord" runat="server" Text="Export Word" CssClass="btn btn-outline-secondary"
                            OnClick="btnExportWord_Click" />
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlSummary" runat="server" Visible="false">
                <div class="exec-qr-section">
                    <div class="exec-qr-section__head">Batch Inventory Summary</div>
                    <div class="exec-qr-summary-row">
                        <div class="exec-qr-stat exec-qr-stat--total">
                            <div class="exec-qr-stat__label">Total</div>
                            <div class="exec-qr-stat__value"><asp:Literal ID="litTotal" runat="server" Text="0" /></div>
                        </div>
                        <div class="exec-qr-stat exec-qr-stat--unused">
                            <div class="exec-qr-stat__label">Unused</div>
                            <div class="exec-qr-stat__value"><asp:Literal ID="litUnused" runat="server" Text="0" /></div>
                        </div>
                        <div class="exec-qr-stat exec-qr-stat--assigned">
                            <div class="exec-qr-stat__label">Assigned</div>
                            <div class="exec-qr-stat__value"><asp:Literal ID="litAssigned" runat="server" Text="0" /></div>
                        </div>
                        <div class="exec-qr-stat exec-qr-stat--blocked">
                            <div class="exec-qr-stat__label">Blocked</div>
                            <div class="exec-qr-stat__value"><asp:Literal ID="litBlocked" runat="server" Text="0" /></div>
                        </div>
                        <div class="exec-qr-stat exec-qr-stat--lost">
                            <div class="exec-qr-stat__label">Lost</div>
                            <div class="exec-qr-stat__value"><asp:Literal ID="litLost" runat="server" Text="0" /></div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlTracking" runat="server" Visible="false">
                <div class="exec-qr-section">
                    <div class="exec-qr-section__head">QR Tracking Details</div>
                    <div class="exec-qr-grid-info">
                        <asp:Literal ID="litFilteredCount" runat="server" />
                    </div>
                    <div class="exec-qr-grid-wrap">
                        <asp:GridView ID="gvTracking" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-striped table-hover mb-0" HeaderStyle-CssClass="bg-light sticky-top"
                            EmptyDataText="No records found.">
                            <Columns>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="QrCode" HeaderText="QR Code" />
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <span class='<%# GetStatusBadgeCss(Eval("QrStatus")) %>'><%# Eval("QrStatus") %></span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="BatchNo" HeaderText="Batch" />
                                <asp:TemplateField HeaderText="Generated">
                                    <ItemTemplate><%# FormatGeneratedAtForDisplay(Eval("GeneratedAt")) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer">
                                    <ItemTemplate><%# FormatNullDash(Eval("AssignedCustomerName")) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mobile">
                                    <ItemTemplate><%# FormatNullDash(Eval("AssignedMobile")) %></ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </asp:Panel>

            <div class="exec-qr-section" style="margin-top: 1rem;">
                <div class="exec-qr-section__head">Print Preview <span class="fw-normal text-white-50" style="font-size: 0.75rem; text-transform: none;">- Unused codes only</span></div>
            </div>
            <div class="exec-qr-viewer-wrap" style="margin-top: 0; border-top: none; border-radius: 0 0 0.5rem 0.5rem;">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="700px" />
            </div>
        </form>
    </div>
</asp:Content>

