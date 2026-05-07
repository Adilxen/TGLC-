<%@ Page Language="C#" Async="true" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CallLogsDashboard.aspx.cs" Inherits="Salon_Portal.CallLogsDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .dashboard-shell .card {
            border: 1px solid #d9e1db;
            border-radius: 10px;
        }
        .dashboard-shell .card-header {
            background: #eef3ef;
            color: #5f7263;
            font-size: 0.85rem;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: .5px;
            border-bottom: 1px solid #d9e1db;
        }
        .filters-label {
            font-size: 0.78rem;
            color: #6c757d;
            margin-bottom: .2rem;
            display: block;
        }
        .summary-title {
            text-align: center;
            font-weight: 700;
            font-size: 1.5rem;
            margin: 0.35rem 0 0.9rem;
            color: #2f3a32;
        }
        .kpi-grid {
            border: 1px solid #d9e1db;
            border-radius: 8px;
            overflow: hidden;
            margin-bottom: 0.9rem;
        }
        .kpi-cell {
            padding: .7rem .3rem;
            text-align: center;
            border-right: 1px solid #d9e1db;
            background: #f8fbf9;
        }
        .kpi-cell:last-child { border-right: 0; }
        .kpi-label {
            color: #6e7f72;
            font-size: .75rem;
            text-transform: uppercase;
            font-weight: 600;
        }
        .kpi-value {
            font-size: 2rem;
            line-height: 1.1;
            font-weight: 700;
            color: #1e2e22;
        }
        .kpi-value.good { color: #2e7d32; }
        .kpi-value.bad { color: #b23a3a; }
        .summary-subtitle {
            font-weight: 700;
            color: #2b3a2e;
            margin: .35rem 0 .5rem;
            font-size: 1rem;
        }
        .summary-grid {
            border: 1px solid #d9e1db;
            border-radius: 8px;
            overflow: hidden;
        }
        .summary-scroll {
            max-height: 430px;
            overflow-y: auto;
            overflow-x: hidden;
        }
        .summary-grid .table {
            margin-bottom: 0;
            font-size: .92rem;
        }
        .summary-grid .table td {
            padding: .34rem .5rem;
            vertical-align: middle;
        }
        .summary-grid .table td:last-child {
            text-align: right;
            font-weight: 600;
        }
        .summary-row-title td:first-child {
            font-weight: 700;
        }
        .summary-card-head td {
            background: #edf2ee;
            border-top: 1px solid #d7ddd9;
            border-bottom: 1px solid #d7ddd9;
            padding: .5rem .62rem !important;
        }
        .summary-card-head td:first-child {
            width: 76%;
        }
        .summary-person-chip {
            display: inline-flex;
            align-items: center;
            gap: .55rem;
            font-weight: 700;
            color: #1f3124;
        }
        .summary-avatar {
            width: 28px;
            height: 28px;
            border-radius: 50%;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background: #10361d;
            color: #fff;
            font-size: .82rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: .2px;
        }
        .summary-ext {
            color: #78877b;
            font-size: .78rem;
            margin-left: .1rem;
            font-weight: 500;
        }
        .summary-calls {
            font-weight: 700;
            color: #1f3124;
            white-space: nowrap;
            font-size: 1.05rem;
        }
        .summary-card-metric td:first-child {
            color: #5d6f63;
            font-size: 1.85rem;
        }
        .summary-card-metric td {
            border-top: 1px solid #e0e4e1;
            background: #fcfdfc;
            padding: .5rem .62rem !important;
        }
        .summary-card-metric td:last-child {
            font-size: 1.85rem;
            font-weight: 600;
        }
        .summary-total-row td:first-child {
            font-weight: 700;
            color: #314435;
        }
        .summary-row-status td:first-child {
            font-weight: 700;
        }
        .summary-row-spacer td {
            background: #fbfdfb;
            height: 12px;
            padding: 0 !important;
        }
        .apply-btn {
            width: 100%;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4 dashboard-shell">
        <div class="sticky-heading">
            <h1 class="mt-1">Call Logs Dashboard</h1>
            <hr />
        </div>
        <form runat="server">
            <div class="card mt-2">
                <div class="card-header">Filters</div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-2">
                            <asp:Label ID="Label1" runat="server" Text="From Date" CssClass="filters-label" />
                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label2" runat="server" Text="To Date" CssClass="filters-label" />
                            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label3" runat="server" Text="Direction" CssClass="filters-label" />
                            <asp:DropDownList ID="ddlDirection" runat="server" CssClass="form-control">
                                <asp:ListItem Text="All" Value="" />
                                <asp:ListItem Text="Incoming" Value="Incoming" />
                                <asp:ListItem Text="Outgoing" Value="Outgoing" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label4" runat="server" Text="Status" CssClass="filters-label" />
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="LabelPersonExtension" runat="server" Text="Person / Extension" CssClass="filters-label" />
                            <asp:DropDownList ID="ddlPersonExtension" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label6" runat="server" Text="Master Number" CssClass="filters-label" />
                            <asp:DropDownList ID="ddlMaster" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mt-2">
                        <div class="col-md-2">
                            <asp:Button ID="btnApplyFilter" runat="server" Text="Apply Filter" CssClass="btn btn-dark apply-btn" OnClick="btnApplyFilter_Click" />
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnSendDashboardPdf" runat="server" Text="Send PDF" CssClass="btn btn-primary apply-btn"
                                OnClick="btnSendDashboardPdf_Click" OnClientClick="this.value = 'PDF Sending...';" />
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="lblPdfSendStatus" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mt-3">
                <div class="card-header">Dashboard Summary Section</div>
                <div class="card-body">
                    <div class="summary-title">Dashboard Summary Section</div>
                    <div class="row kpi-grid">
                        <div class="col-md-3 kpi-cell">
                            <div class="kpi-label">Total Calls</div>
                            <asp:Label ID="lblKpiTotalCalls" runat="server" CssClass="kpi-value" />
                        </div>
                        <div class="col-md-3 kpi-cell">
                            <div class="kpi-label">Answered</div>
                            <asp:Label ID="lblKpiAnsweredCalls" runat="server" CssClass="kpi-value good" />
                        </div>
                        <div class="col-md-3 kpi-cell">
                            <div class="kpi-label">Missed</div>
                            <asp:Label ID="lblKpiMissedCalls" runat="server" CssClass="kpi-value bad" />
                        </div>
                        <div class="col-md-3 kpi-cell">
                            <div class="kpi-label">Answer Rate</div>
                            <asp:Label ID="lblKpiAnswerRate" runat="server" CssClass="kpi-value good" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-6">
                            <div class="summary-subtitle">Incoming Calls</div>
                            <div class="gridview-scroll summary-grid summary-scroll">
                                <asp:GridView ID="grdIncomingSummary" runat="server" AutoGenerateColumns="false"
                                    ShowHeader="false" OnRowDataBound="grdIncomingSummary_RowDataBound"
                                    CssClass="table table-bordered table-sm mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="RowType" Visible="false" />
                                        <asp:BoundField DataField="Label" HtmlEncode="false" />
                                        <asp:BoundField DataField="Value" HtmlEncode="false" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="row mt-2" style="display:none;">
                                <div class="col-md-6"><asp:Label ID="lblIncomingTotal" runat="server" CssClass="form-control" /></div>
                                <div class="col-md-6"><asp:Label ID="lblIncomingAnswered" runat="server" CssClass="form-control" /></div>
                            </div>
                            <div class="row mt-2" style="display:none;">
                                <div class="col-md-6"><asp:Label ID="lblIncomingMissed" runat="server" CssClass="form-control" /></div>
                                <div class="col-md-6"><asp:Label ID="lblIncomingDuration" runat="server" CssClass="form-control" /></div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="summary-subtitle">Outgoing Calls</div>
                            <div class="gridview-scroll summary-grid summary-scroll">
                                <asp:GridView ID="grdOutgoingSummary" runat="server" AutoGenerateColumns="false"
                                    ShowHeader="false" OnRowDataBound="grdOutgoingSummary_RowDataBound"
                                    CssClass="table table-bordered table-sm mb-0">
                                    <Columns>
                                        <asp:BoundField DataField="RowType" Visible="false" />
                                        <asp:BoundField DataField="Label" HtmlEncode="false" />
                                        <asp:BoundField DataField="Value" HtmlEncode="false" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="row mt-2" style="display:none;">
                                <div class="col-md-6"><asp:Label ID="lblOutgoingTotal" runat="server" CssClass="form-control" /></div>
                                <div class="col-md-6"><asp:Label ID="lblOutgoingConnected" runat="server" CssClass="form-control" /></div>
                            </div>
                            <div class="row mt-2" style="display:none;">
                                <div class="col-md-6"><asp:Label ID="lblOutgoingHangup" runat="server" CssClass="form-control" /></div>
                                <div class="col-md-6"><asp:Label ID="lblOutgoingBusy" runat="server" CssClass="form-control" /></div>
                            </div>
                            <div class="row mt-2" style="display:none;">
                                <div class="col-md-6"><asp:Label ID="lblOutgoingNotAttended" runat="server" CssClass="form-control" /></div>
                                <div class="col-md-6"><asp:Label ID="lblOutgoingDuration" runat="server" CssClass="form-control" /></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mt-3">
                <div class="card-header">Dashboard Detail Section (Incoming)</div>
                <div class="card-body gridview-scroll">
                    <asp:GridView ID="grdIncomingDetail" runat="server" AutoGenerateColumns="true" CssClass="table table-striped" />
                </div>
            </div>

            <div class="card mt-3 mb-3">
                <div class="card-header">Dashboard Detail Section (Outgoing)</div>
                <div class="card-body gridview-scroll">
                    <asp:GridView ID="grdOutgoingDetail" runat="server" AutoGenerateColumns="true" CssClass="table table-striped" />
                </div>
            </div>
        </form>
    </div>
</asp:Content>
