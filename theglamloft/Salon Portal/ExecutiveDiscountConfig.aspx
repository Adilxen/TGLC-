<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="ExecutiveDiscountConfig.aspx.cs" Inherits="Salon_Portal.ExecutiveDiscountConfig, Salon Portal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <style type="text/css">
        /* Executive Discount - black & white theme (matches SB Admin / project primary buttons) */
        .exec-wrap { max-width: 1600px; margin: 0 auto; }
        .exec-header {
            border: 1px solid #dee2e6; border-radius: 8px;
            background: #fff;
            padding: 14px 18px; margin-bottom: 14px;
        }
        .exec-title { margin: 0; font-size: 1.35rem; font-weight: 700; color: #212529; }
        .exec-tabs {
            border: 1px solid #dee2e6; border-radius: 8px; background: #fff; padding: 6px;
            margin-bottom: 14px; display: flex; flex-wrap: wrap; gap: 6px; align-items: center;
        }
        .exec-tabs .nav-link {
            border: 0; border-radius: 6px; color: #495057; font-weight: 600; padding: 8px 14px;
        }
        .exec-tabs .nav-link.active { background: #212529; color: #fff; box-shadow: none; }
        .exec-tabs .nav-link:hover:not(.active) { background: #f8f9fa; color: #212529; }
        .exec-card {
            border: 1px solid #dee2e6; border-radius: 8px; overflow: hidden; margin-bottom: 14px; background: #fff;
        }
        .exec-card-header {
            padding: 10px 14px; font-weight: 700; color: #212529; background: #f8f9fa;
            border-bottom: 1px solid #dee2e6;
        }
        .exec-card-body { padding: 14px; }
        .exec-grid .table { margin-bottom: 0; }
        .exec-grid .table thead th {
            background: #f8f9fa; color: #495057; font-size: 0.82rem; text-transform: uppercase;
            letter-spacing: 0.03em; border-bottom: 1px solid #dee2e6;
        }
        .exec-note { font-size: 0.82rem; color: #6c757d; margin-top: 6px; }
        .exec-feedback .alert { word-break: break-word; margin-bottom: 0.75rem; }
        .exec-apply-toolbar { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; margin-bottom: 12px; }

        /* Apply discount modal - B&W (matches project / SB Admin) */
        #applyDiscountModal {
            font-size: 0.875rem;
            line-height: 1.45;
        }
        #applyDiscountModal .modal-content.exec-apply-modal {
            border-radius: 8px;
            overflow: hidden;
            border: 1px solid #dee2e6;
        }
        #applyDiscountModal .exec-apply-modal__header {
            background: #f8f9fa;
            padding: 0.6rem 0.85rem;
            border-bottom: 1px solid #dee2e6;
        }
        #applyDiscountModal .exec-apply-modal__icon-wrap {
            width: 34px; height: 34px; border-radius: 6px;
            background: #fff;
            color: #212529;
            display: flex; align-items: center; justify-content: center;
            font-size: 0.9rem; flex-shrink: 0;
            border: 1px solid #ced4da;
        }
        #applyDiscountModal .exec-apply-modal__eyebrow {
            font-size: 0.625rem; letter-spacing: .1em; text-transform: uppercase;
            color: #6c757d;
            font-weight: 700;
        }
        #applyDiscountModal .exec-apply-modal__title {
            font-size: 1rem;
            font-weight: 700;
            margin: 0;
        }
        #applyDiscountModal .exec-apply-modal__body {
            padding: 0.75rem 0.85rem 0.85rem;
            background: #fff;
        }
        #applyDiscountModal .modal-footer.exec-apply-modal__footer {
            background: #f8f9fa;
            border-top: 1px solid #dee2e6;
            padding: 0.55rem 0.85rem;
            display: flex !important;
            flex-direction: row !important;
            flex-wrap: nowrap !important;
            justify-content: flex-end !important;
            align-items: center !important;
            gap: 0.5rem;
        }
        #applyDiscountModal .modal-footer.exec-apply-modal__footer > * {
            margin: 0 !important;
            flex: 0 0 auto !important;
            align-self: center !important;
            width: auto !important;
            max-width: none !important;
        }
        #applyDiscountModal .modal-footer .btn-sm {
            padding: 0.35rem 0.75rem;
            font-size: 0.8125rem;
            line-height: 1.4;
        }
        #applyDiscountModal .modal-footer .btn-dark {
            display: inline-flex !important;
            align-items: center;
            justify-content: center;
            white-space: nowrap;
        }
        #applyDiscountModal .modal-footer .btn-outline-secondary {
            display: inline-flex !important;
            align-items: center;
            justify-content: center;
            white-space: nowrap;
        }
        .exec-apply-target-card {
            display: flex;
            align-items: stretch;
            gap: 0;
            margin-bottom: 0.85rem;
            border-radius: 8px;
            overflow: hidden;
            border: 1px solid #dee2e6;
            background: #fff;
            box-shadow: 0 1px 2px rgba(0, 0, 0, 0.05);
        }
        .exec-apply-target-card__accent {
            width: 4px;
            flex-shrink: 0;
            background: #212529;
        }
        .exec-apply-target-card__inner {
            display: flex;
            align-items: flex-start;
            gap: 0.6rem;
            padding: 0.65rem 0.85rem 0.7rem 0.8rem;
            flex: 1;
            min-width: 0;
        }
        .exec-apply-target-card__icon {
            width: 32px;
            height: 32px;
            border-radius: 6px;
            background: #f8f9fa;
            color: #212529;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 0.85rem;
            flex-shrink: 0;
            border: 1px solid #dee2e6;
        }
        .exec-apply-target-card__label {
            font-size: 0.625rem;
            font-weight: 700;
            letter-spacing: 0.08em;
            text-transform: uppercase;
            color: #6c757d;
            margin-bottom: 0.15rem;
        }
        .exec-apply-target-card__value {
            font-size: 0.875rem;
            font-weight: 700;
            color: #212529;
            line-height: 1.35;
            word-break: break-word;
        }
        .exec-apply-step-heading {
            display: flex; gap: 0.5rem; align-items: flex-start; margin-bottom: 0.55rem;
        }
        .exec-apply-step-badge {
            flex-shrink: 0; width: 1.35rem; height: 1.35rem; border-radius: 4px;
            background: #212529; color: #fff; font-size: 0.68rem; font-weight: 800;
            display: flex; align-items: center; justify-content: center; line-height: 1;
            margin-top: 1px;
        }
        .exec-apply-step-title { display: block; font-weight: 700; color: #212529; font-size: 0.8125rem; }
        .exec-apply-step-hint { display: block; font-size: 0.75rem; color: #6c757d; margin-top: 0.1rem; line-height: 1.35; }
        .exec-apply-choice-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 0.5rem;
            list-style: none; padding: 0; margin: 0 0 0.75rem;
        }
        @media (max-width: 575.98px) {
            .exec-apply-choice-grid { grid-template-columns: 1fr; }
        }
        .exec-apply-choice.nav-link {
            border: 1px solid #dee2e6 !important;
            border-radius: 8px !important;
            background: #fff !important;
            color: #212529 !important;
            text-align: left !important;
            padding: 0.55rem 0.55rem 0.55rem 0.5rem !important;
            margin: 0 !important;
            display: flex !important;
            flex-direction: row;
            align-items: flex-start;
            gap: 0.45rem;
            transition: border-color .15s, box-shadow .15s, background .15s;
            min-height: 0;
        }
        .exec-apply-choice.nav-link:hover {
            border-color: #adb5bd !important;
            box-shadow: 0 2px 8px rgba(0, 0, 0, .06);
        }
        .exec-apply-choice.nav-link.active {
            border-color: #212529 !important;
            background: #f8f9fa !important;
            box-shadow: none;
        }
        .exec-apply-choice__radio {
            width: 18px; height: 18px; border-radius: 50%;
            border: 2px solid #adb5bd; flex-shrink: 0; margin-top: 2px;
            background: #fff;
            position: relative;
        }
        .exec-apply-choice.nav-link.active .exec-apply-choice__radio {
            border-color: #212529;
            background: #212529;
            box-shadow: inset 0 0 0 3px #fff;
        }
        .exec-apply-choice__icon {
            width: 30px; height: 30px; border-radius: 6px;
            background: #f8f9fa; color: #212529;
            display: flex; align-items: center; justify-content: center;
            font-size: 0.8rem; flex-shrink: 0;
            border: 1px solid #dee2e6;
        }
        .exec-apply-choice.nav-link.active .exec-apply-choice__icon {
            background: #212529; color: #fff; border-color: #212529;
        }
        .exec-apply-choice__title { font-weight: 700; font-size: 0.8125rem; line-height: 1.25; display: block; color: #212529; }
        .exec-apply-choice__desc { font-size: 0.7rem; color: #6c757d; line-height: 1.35; margin-top: 0.15rem; display: block; font-weight: 500; }
        .exec-apply-panel {
            border-radius: 8px; border: 1px solid #dee2e6; background: #fff; overflow: hidden;
            box-shadow: 0 1px 2px rgba(0, 0, 0, .04);
        }
        .exec-apply-panel__head {
            padding: 0.45rem 0.75rem; font-size: 0.75rem; font-weight: 700; color: #495057;
            background: #f8f9fa; border-bottom: 1px solid #dee2e6;
        }
        .exec-apply-panel__body { padding: 0.65rem 0.75rem 0.75rem; font-size: 0.875rem; }
        .exec-apply-input { border-radius: 6px !important; border-color: #ced4da !important; }
        .exec-apply-input:focus { border-color: #212529 !important; box-shadow: 0 0 0 0.2rem rgba(33, 37, 41, .15) !important; }
        #applyPaneCustom .exec-apply-pct-stack {
            display: flex;
            flex-direction: column;
            gap: 0.85rem;
        }
        @media (min-width: 576px) {
            #applyPaneCustom .exec-apply-pct-stack {
                flex-direction: row;
                gap: 1rem;
            }
            #applyPaneCustom .exec-apply-pct-field { flex: 1; min-width: 0; }
        }
        #applyPaneCustom .exec-apply-pct-field .form-label {
            font-size: 0.75rem;
            font-weight: 700;
            color: #495057;
            margin-bottom: 0.25rem;
        }
        #applyPaneCustom .exec-apply-pct-field .input-group {
            border-radius: 6px;
            overflow: hidden;
            border: 1px solid #ced4da;
            background: #f8f9fa;
            box-shadow: inset 0 1px 2px rgba(0, 0, 0, 0.03);
        }
        #applyPaneCustom .exec-apply-pct-field .form-control {
            border: 0 !important;
            background: transparent !important;
            font-size: 0.9375rem;
            font-weight: 600;
            color: #212529;
            padding: 0.4rem 0.55rem;
            text-align: right;
        }
        #applyPaneCustom .exec-apply-pct-field .form-control:focus {
            box-shadow: none !important;
            outline: 0;
        }
        #applyPaneCustom .exec-apply-pct-field .input-group:focus-within {
            border-color: #212529;
            box-shadow: 0 0 0 2px rgba(33, 37, 41, 0.15);
            background: #fff;
        }
        #applyPaneCustom .exec-apply-pct-field .input-group-text {
            border: 0 !important;
            background: #e9ecef !important;
            color: #212529 !important;
            font-weight: 700;
            font-size: 0.8125rem;
            padding: 0.4rem 0.6rem;
        }
        #applyDiscountModal .small,
        #applyDiscountModal small {
            font-size: 0.75rem !important;
        }
        .exec-apply-remarks {
            border-radius: 8px; border: 1px dashed #adb5bd; background: #f8f9fa; padding: 0.65rem 0.75rem;
            font-size: 0.875rem;
        }
        .exec-apply-remarks .form-label { margin-bottom: 0.3rem; color: #495057; font-size: 0.8125rem; }
    </style>

    <div class="container-fluid px-3 py-2">
        <div class="exec-wrap">
            <div class="exec-header">
                <h1 class="exec-title">Executive Discount Configuration</h1>
                <p class="exec-note mb-0">Manage discount policies, then apply them to executive customers or set custom percentages.</p>
            </div>
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <div class="exec-wrap">
                <div class="exec-header">
                    <div class="row g-2 align-items-end">
                        <div class="col-md-5 col-lg-4">
                            <asp:Label ID="lblExecBranch" runat="server" CssClass="form-label fw-semibold" Text="Branch" AssociatedControlID="ddlExecBranch" />
                            <asp:DropDownList ID="ddlExecBranch" runat="server" CssClass="form-select" Enabled="false"
                                OnSelectedIndexChanged="ddlExecBranch_SelectedIndexChanged" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="exec-feedback exec-wrap">
                <asp:Panel ID="pnlPageError" runat="server" Visible="false" CssClass="alert alert-danger border-0 shadow-sm" role="alert">
                    <asp:Literal ID="litPageError" runat="server" />
                </asp:Panel>
                <asp:Panel ID="pnlPageSuccess" runat="server" Visible="false" CssClass="alert alert-success border-0 shadow-sm" role="alert">
                    <asp:Literal ID="litPageSuccess" runat="server" />
                </asp:Panel>
                <asp:Panel ID="pnlBranchScope" runat="server" Visible="false" CssClass="alert alert-warning border-0 shadow-sm mb-0" role="status">
                    <strong class="d-block">Branch selection required</strong>
                    <asp:Literal ID="litBranchScope" runat="server" />
                </asp:Panel>
                <asp:Panel ID="pnlBranchOk" runat="server" Visible="false" CssClass="alert alert-secondary border-0 shadow-sm mb-0 py-2" role="status">
                    <asp:Literal ID="litBranchOk" runat="server" />
                </asp:Panel>
            </div>

            <div class="exec-wrap">
                <ul class="nav exec-tabs" role="tablist">
                    <li class="nav-item">
                        <button class="nav-link active" id="tabPolicyNav" data-bs-toggle="tab" data-bs-target="#tabPolicy" type="button" role="tab">Discount Policy</button>
                    </li>
                    <li class="nav-item">
                        <button class="nav-link" id="tabApplyNav" data-bs-toggle="tab" data-bs-target="#tabApply" type="button" role="tab">Discount Apply to Executive Customer</button>
                    </li>
                </ul>

                <div class="tab-content">
                    <div class="tab-pane fade show active" id="tabPolicy" role="tabpanel">
                        <div class="exec-card">
                            <div class="exec-card-header">Create / update discount policy</div>
                            <div class="exec-card-body">
                                <asp:HiddenField ID="hdnEditingPolicyId" runat="server" Value="0" />
                                <div class="row g-3">
                                    <div class="col-md-5">
                                        <asp:Label ID="lblPolName" runat="server" AssociatedControlID="txtPolName" Text="Policy name" CssClass="form-label fw-semibold" />
                                        <asp:TextBox ID="txtPolName" runat="server" CssClass="form-control" MaxLength="100" />
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblPolMonthly" runat="server" AssociatedControlID="txtPolMonthly" Text="Monthly %" CssClass="form-label fw-semibold" />
                                        <asp:TextBox ID="txtPolMonthly" runat="server" CssClass="form-control" placeholder="0-100" />
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblPolRegular" runat="server" AssociatedControlID="txtPolRegular" Text="Regular %" CssClass="form-label fw-semibold" />
                                        <asp:TextBox ID="txtPolRegular" runat="server" CssClass="form-control" placeholder="0-100" />
                                    </div>
                                    <div class="col-md-12 d-flex flex-wrap gap-2 align-items-end">
                                        <asp:Button ID="btnSavePolicy" runat="server" Text="Save" CssClass="btn btn-dark" OnClick="btnSavePolicy_Click"
                                            OnClientClick="return executiveValidatePolicySave();" />
                                        <asp:Button ID="btnNewPolicy" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnNewPolicy_Click" />
                                    </div>
                                </div>
                                <p class="exec-note mt-2 mb-0">Policies listed below are active. Delete removes a policy from use (existing history is kept). Monthly % and Regular % cannot both be 0.</p>
                            </div>
                        </div>
                        <div class="exec-card">
                            <div class="exec-card-header">Active policies</div>
                            <div class="exec-card-body exec-grid">
                                <asp:GridView ID="grdPolicies" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                                    DataKeyNames="DiscountGroupId" OnRowCommand="grdPolicies_RowCommand" EmptyDataText="No active policies yet.">
                                    <Columns>
                                        <asp:BoundField DataField="GroupName" HeaderText="Policy name" />
                                        <asp:TemplateField HeaderText="Monthly %">
                                            <ItemTemplate><span class="badge bg-dark"><%# Eval("MonthlyDiscountPercent") %>%</span></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Regular %">
                                            <ItemTemplate><span class="badge bg-secondary"><%# Eval("RegularDiscountPercent") %>%</span></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:Button ID="btnPolEdit" runat="server" Text="Edit" CssClass="btn btn-sm btn-outline-dark me-1"
                                                    CommandName="EditPolicy" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" />
                                                <asp:Button ID="btnPolDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-outline-danger"
                                                    CommandName="DeletePolicy" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false"
                                                    OnClientClick="return confirm('Deactivate this discount policy?');" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div class="tab-pane fade" id="tabApply" role="tabpanel">
                        <div class="exec-card">
                            <div class="exec-card-header">Executive customers</div>
                            <div class="exec-card-body">
                                <div class="row g-2 align-items-end mb-3">
                                    <div class="col-md-6 col-lg-5">
                                        <asp:Label ID="lblCustSearch" runat="server" AssociatedControlID="txtCustSearch" Text="Search" CssClass="form-label fw-semibold small text-muted" />
                                        <asp:TextBox ID="txtCustSearch" runat="server" CssClass="form-control" placeholder="Name or mobile" />
                                    </div>
                                    <div class="col-auto">
                                        <asp:Button ID="btnCustSearch" runat="server" Text="Search" CssClass="btn btn-outline-dark"
                                            OnClick="btnCustSearch_Click" CausesValidation="false" />
                                    </div>
                                </div>

                                <div class="exec-apply-toolbar">
                                    <asp:Button ID="btnApplyAllCustomers" runat="server" Text="Apply to All Executive Customers" CssClass="btn btn-dark"
                                        OnClick="btnApplyAllCustomers_Click" CausesValidation="false"
                                        OnClientClick="return executiveConfirmApplyAll();" />
                                    <asp:Button ID="btnApplySelectedCustomers" runat="server" Text="Apply to Selected Executive Customers" CssClass="btn btn-outline-dark d-none"
                                        OnClick="btnApplySelectedCustomers_Click" CausesValidation="false"
                                        OnClientClick="return executiveConfirmApplySelected();" />
                                </div>

                                <div class="exec-grid">
                                    <asp:GridView ID="grdCustomers" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                                        OnRowCommand="grdCustomers_RowCommand" OnRowDataBound="grdCustomers_RowDataBound" EmptyDataText="No executive customers found">
                                        <Columns>
                                            <asp:TemplateField HeaderText="">
                                                <HeaderTemplate>
                                                    <input type="checkbox" title="Select all on this page" onclick="executiveToggleApplyGridCheckboxes(this);" />
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkCustSelect" runat="server" CssClass="exec-cust-chk" />
                                                </ItemTemplate>
                                                <ItemStyle Width="40px" HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Customer">
                                                <ItemTemplate>
                                                    <strong><asp:Label ID="lblGridCustomerName" runat="server" Text='<%# Eval("Customer_Name") %>' /></strong>
                                                    <div class="text-muted small">Code: <%# Eval("Customer_Code") %></div>
                                                    <asp:HiddenField ID="hdnCustId" runat="server" Value='<%# Eval("Customer_Id") %>' />
                                                    <asp:HiddenField ID="hdnDiscountSource" runat="server" Value='<%# Eval("DiscountSource") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="QR Code">
                                                <ItemTemplate><code><%# MaskExecutiveQrCode(Eval("CurrentQrCode")) %></code></ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Discount Source">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSource" runat="server"
                                                        CssClass='<%# Eval("DiscountSource").ToString() == "Individual" ? "badge bg-secondary" : (Eval("DiscountSource").ToString() == "Group" ? "badge bg-dark" : "badge bg-light text-dark border") %>'
                                                        Text='<%# Eval("DiscountSource").ToString() == "NotConfigured" ? "Not Configured" : (Eval("DiscountSource").ToString() == "Group" ? "Policy" : Eval("DiscountSource").ToString()) %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Monthly %">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMonthlyDisplay" runat="server"
                                                        CssClass='<%# Eval("MonthlyDiscountPercent") == DBNull.Value ? "text-muted" : "" %>'
                                                        Text='<%# Eval("MonthlyDiscountPercent") == DBNull.Value ? "-" : Eval("MonthlyDiscountPercent") + "%" %>' />
                                                    <asp:HiddenField ID="hdnGridCustomerMonthly" runat="server" Value='<%# Eval("IndividualMonthlyPercent") %>' />
                                                    <asp:HiddenField ID="hdnGridDiscountGroupId" runat="server" Value='<%# Eval("DiscountGroupId") %>' />
                                                    <asp:HiddenField ID="hdnGridGroupName" runat="server" />
                                                    <asp:HiddenField ID="hdnGridGroupMonthly" runat="server" />
                                                    <asp:HiddenField ID="hdnGridGroupRegular" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Regular %">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRegularDisplay" runat="server"
                                                        CssClass='<%# Eval("RegularDiscountPercent") == DBNull.Value ? "text-muted" : "" %>'
                                                        Text='<%# Eval("RegularDiscountPercent") == DBNull.Value ? "-" : Eval("RegularDiscountPercent") + "%" %>' />
                                                    <asp:HiddenField ID="hdnGridCustomerRegular" runat="server" Value='<%# Eval("IndividualRegularPercent") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Actions">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnEditDiscount" runat="server" Text="Edit" CommandName="EditDiscount"
                                                        CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-sm btn-outline-dark" CausesValidation="false" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <%-- Remembers which main tab was active so postback can restore (Bootstrap tabs reset on reload). Values: policy | apply --%>
                <asp:HiddenField ID="hdnActiveMainTab" runat="server" Value="policy" />
                <%-- Apply modal: discount type tab - policy | custom (replaces former radio choice) --%>
                <asp:HiddenField ID="hdnApplyDiscountMode" runat="server" Value="policy" />
                <asp:HiddenField ID="hdnApplyMode" runat="server" />
                <asp:HiddenField ID="hdnApplyCustomerId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnSelectedCustomerIdsCsv" runat="server" />
            </div>

            <div class="modal fade" id="applyDiscountModal" tabindex="-1" aria-labelledby="applyDiscountModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered modal-lg">
                    <div class="modal-content exec-apply-modal shadow">
                        <div class="modal-header exec-apply-modal__header align-items-center">
                            <div class="d-flex align-items-center gap-3 flex-grow-1 min-w-0 pe-2">
                                <div class="exec-apply-modal__icon-wrap" aria-hidden="true"><i class="fas fa-percent"></i></div>
                                <div class="flex-grow-1 min-w-0">
                                    <p class="exec-apply-modal__eyebrow mb-0">Executive discount</p>
                                    <h2 class="modal-title exec-apply-modal__title mt-1 text-dark" id="applyDiscountModalLabel">
                                        <asp:Literal ID="litApplyModalTitle" runat="server" Text="Apply discount" />
                                    </h2>
                                </div>
                            </div>
                            <button type="button" class="btn-close flex-shrink-0" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body exec-apply-modal__body border-0">
                            <div class="exec-apply-target-card" role="status">
                                <div class="exec-apply-target-card__accent" aria-hidden="true"></div>
                                <div class="exec-apply-target-card__inner">
                                    <div class="exec-apply-target-card__icon" aria-hidden="true"><i class="fas fa-bullseye"></i></div>
                                    <div class="min-w-0 flex-grow-1">
                                        <div class="exec-apply-target-card__label">Applies to</div>
                                        <div class="exec-apply-target-card__value"><asp:Literal ID="litApplyModalContext" runat="server" /></div>
                                    </div>
                                </div>
                            </div>

                            <asp:Label ID="lblApplyModalError" runat="server" CssClass="alert alert-danger border-0 shadow-sm py-2 px-2 mb-2 w-100 d-block small" Visible="false" role="alert" />

                            <div class="exec-apply-step-heading">
                                <span class="exec-apply-step-badge" aria-hidden="true">1</span>
                                <div>
                                    <span class="exec-apply-step-title">Choose how discounts are applied</span>
                                    <span class="exec-apply-step-hint">Pick one option. You can switch before saving - only the selected option is used.</span>
                                </div>
                            </div>

                            <ul class="nav exec-apply-choice-grid" id="applyDiscountTypeTablist" role="tablist">
                                <li class="nav-item w-100" role="presentation">
                                    <button class="nav-link exec-apply-choice active w-100" id="applyTabPolicyBtn" data-bs-toggle="tab" data-bs-target="#applyPanePolicy" type="button" role="tab" aria-controls="applyPanePolicy" aria-selected="true">
                                        <span class="exec-apply-choice__radio" aria-hidden="true"></span>
                                        <span class="exec-apply-choice__icon" aria-hidden="true"><i class="fas fa-layer-group"></i></span>
                                        <span class="flex-grow-1 min-w-0">
                                            <span class="exec-apply-choice__title">Use a saved policy</span>
                                            <span class="exec-apply-choice__desc">Uses monthly &amp; regular % from an active policy - best for standard rules.</span>
                                        </span>
                                    </button>
                                </li>
                                <li class="nav-item w-100" role="presentation">
                                    <button class="nav-link exec-apply-choice w-100" id="applyTabCustomBtn" data-bs-toggle="tab" data-bs-target="#applyPaneCustom" type="button" role="tab" aria-controls="applyPaneCustom" aria-selected="false">
                                        <span class="exec-apply-choice__radio" aria-hidden="true"></span>
                                        <span class="exec-apply-choice__icon" aria-hidden="true"><i class="fas fa-sliders-h"></i></span>
                                        <span class="flex-grow-1 min-w-0">
                                            <span class="exec-apply-choice__title">Custom percentages</span>
                                            <span class="exec-apply-choice__desc">Set one-off monthly &amp; regular % for this action (override at customer level).</span>
                                        </span>
                                    </button>
                                </li>
                            </ul>

                            <div class="exec-apply-step-heading mt-2">
                                <span class="exec-apply-step-badge" aria-hidden="true">2</span>
                                <div>
                                    <span class="exec-apply-step-title">Configure values</span>
                                    <span class="exec-apply-step-hint">Fields below follow the option you chose in step 1.</span>
                                </div>
                            </div>

                            <div class="tab-content" id="applyDiscountTypeTabContent">
                                <div class="tab-pane fade show active" id="applyPanePolicy" role="tabpanel" aria-labelledby="applyTabPolicyBtn" tabindex="0">
                                    <div class="exec-apply-panel">
                                        <div class="exec-apply-panel__head"><i class="fas fa-list-ul me-2 text-secondary"></i>Policy</div>
                                        <div class="exec-apply-panel__body">
                                            <asp:Label ID="lblDdlPolicy" runat="server" AssociatedControlID="ddlApplyPolicy" Text="Select an active policy" CssClass="form-label small fw-semibold text-secondary mb-1" />
                                            <asp:DropDownList ID="ddlApplyPolicy" runat="server" CssClass="form-select form-select-sm exec-apply-input" />
                                            <p class="small text-muted mb-0 mt-2">Policies are created on the <strong>Discount Policy</strong> tab.</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade" id="applyPaneCustom" role="tabpanel" aria-labelledby="applyTabCustomBtn" tabindex="0">
                                    <div class="exec-apply-panel">
                                        <div class="exec-apply-panel__head"><i class="fas fa-calculator me-2 text-secondary"></i>Percentages</div>
                                        <div class="exec-apply-panel__body">
                                            <div class="exec-apply-pct-stack">
                                                <div class="exec-apply-pct-field">
                                                    <asp:Label ID="lblApplyMonthly" runat="server" AssociatedControlID="txtApplyMonthly" Text="Monthly %" CssClass="form-label d-block" />
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtApplyMonthly" runat="server" CssClass="form-control" placeholder="0-100" inputmode="decimal" />
                                                        <span class="input-group-text">%</span>
                                                    </div>
                                                </div>
                                                <div class="exec-apply-pct-field">
                                                    <asp:Label ID="lblApplyRegular" runat="server" AssociatedControlID="txtApplyRegular" Text="Regular %" CssClass="form-label d-block" />
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtApplyRegular" runat="server" CssClass="form-control" placeholder="0-100" inputmode="decimal" />
                                                        <span class="input-group-text">%</span>
                                                    </div>
                                                </div>
                                            </div>
                                            <p class="small text-muted mb-0 mt-3">Use values from <strong>0</strong> to <strong>100</strong>. Both fields are required; at least one must be greater than <strong>0</strong> (both cannot be 0).</p>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <asp:Panel ID="pnlApplyRemarks" runat="server" Visible="false" CssClass="exec-apply-remarks mt-3">
                                <asp:Label ID="lblApplyRemarks" runat="server" AssociatedControlID="txtApplyRemarks" Text="Note for this bulk change (optional)" CssClass="form-label fw-semibold" />
                                <asp:TextBox ID="txtApplyRemarks" runat="server" CssClass="form-control exec-apply-input" TextMode="MultiLine" Rows="2" MaxLength="200"
                                    placeholder="Optional - visible in history / audit when applicable" />
                            </asp:Panel>
                        </div>
                        <div class="modal-footer exec-apply-modal__footer">
                            <button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Cancel</button>
                            <asp:Button ID="btnModalApplySave" runat="server" Text="Apply discount" CssClass="btn btn-dark btn-sm fw-semibold" OnClick="btnModalApplySave_Click" CausesValidation="false"
                                OnClientClick="return executiveValidateApplyCustom();" />
                        </div>
                    </div>
                </div>
            </div>

            <script type="text/javascript">
                function executiveToggleApplyGridCheckboxes(headerCk) {
                    var grid = document.getElementById('<%= grdCustomers.ClientID %>');
                    if (!grid) return;
                    var inputs = grid.getElementsByTagName('input');
                    for (var i = 0; i < inputs.length; i++) {
                        if (inputs[i].type === 'checkbox' && inputs[i].id && inputs[i].id.indexOf('chkCustSelect') >= 0)
                            inputs[i].checked = headerCk.checked;
                    }
                    executiveRefreshSelectedApplyButton();
                }
                function executiveCountApplyGridChecked() {
                    var grid = document.getElementById('<%= grdCustomers.ClientID %>');
                    if (!grid) return 0;
                    var n = 0;
                    var inputs = grid.getElementsByTagName('input');
                    for (var i = 0; i < inputs.length; i++) {
                        if (inputs[i].type === 'checkbox' && inputs[i].id && inputs[i].id.indexOf('chkCustSelect') >= 0 && inputs[i].checked)
                            n++;
                    }
                    return n;
                }
                function executiveRefreshSelectedApplyButton() {
                    var btn = document.getElementById('<%= btnApplySelectedCustomers.ClientID %>');
                    if (!btn) return;
                    if (executiveCountApplyGridChecked() > 0) {
                        btn.classList.remove('d-none');
                        btn.disabled = false;
                    } else {
                        btn.classList.add('d-none');
                        btn.disabled = true;
                    }
                }
                function executiveApplySyncFieldsForMode(usePolicy) {
                    var ddl = document.getElementById('<%= ddlApplyPolicy.ClientID %>');
                    var tm = document.getElementById('<%= txtApplyMonthly.ClientID %>');
                    var tr = document.getElementById('<%= txtApplyRegular.ClientID %>');
                    if (ddl) {
                        ddl.disabled = !usePolicy;
                        if (!usePolicy && ddl.options && ddl.options.length) ddl.selectedIndex = 0;
                    }
                    if (tm) {
                        tm.readOnly = usePolicy;
                        tm.classList.toggle('bg-light', !!usePolicy);
                        if (usePolicy) tm.value = '';
                    }
                    if (tr) {
                        tr.readOnly = usePolicy;
                        tr.classList.toggle('bg-light', !!usePolicy);
                        if (usePolicy) tr.value = '';
                    }
                }
                function executiveApplyDiscountTabFromHidden() {
                    var hMode = document.getElementById('<%= hdnApplyDiscountMode.ClientID %>');
                    var mode = (hMode && hMode.value) ? hMode.value.toLowerCase() : 'policy';
                    var btn = (mode === 'custom') ? document.getElementById('applyTabCustomBtn') : document.getElementById('applyTabPolicyBtn');
                    if (btn && window.bootstrap) {
                        try { new bootstrap.Tab(btn).show(); } catch (ex) { }
                    }
                    executiveApplySyncFieldsForMode(mode === 'policy');
                    if (hMode) hMode.value = mode === 'custom' ? 'custom' : 'policy';
                }
                function executiveApplyDiscountTabInit() {
                    var hMode = document.getElementById('<%= hdnApplyDiscountMode.ClientID %>');
                    var tabPol = document.getElementById('applyTabPolicyBtn');
                    var tabCust = document.getElementById('applyTabCustomBtn');
                    if (tabPol) {
                        tabPol.addEventListener('shown.bs.tab', function () {
                            if (hMode) hMode.value = 'policy';
                            executiveApplySyncFieldsForMode(true);
                        });
                    }
                    if (tabCust) {
                        tabCust.addEventListener('shown.bs.tab', function () {
                            if (hMode) hMode.value = 'custom';
                            executiveApplySyncFieldsForMode(false);
                        });
                    }
                }
                function executiveValidatePolicySave() {
                    var tm = document.getElementById('<%= txtPolMonthly.ClientID %>');
                    var tr = document.getElementById('<%= txtPolRegular.ClientID %>');
                    if (!tm || !tr) return true;
                    function parsePct(v) {
                        var s = (v || '').replace(/^\s+|\s+$/g, '').replace(',', '.');
                        if (s === '') return NaN;
                        return parseFloat(s);
                    }
                    var m = parsePct(tm.value);
                    var r = parsePct(tr.value);
                    if (isNaN(m) || isNaN(r)) return true;
                    if (m === 0 && r === 0) {
                        alert('Monthly % and Regular % cannot both be 0. Enter at least one value greater than 0.');
                        return false;
                    }
                    return true;
                }
                function executiveValidateApplyCustom() {
                    var hMode = document.getElementById('<%= hdnApplyDiscountMode.ClientID %>');
                    if (!hMode || (hMode.value || '').toLowerCase() !== 'custom') return true;
                    var tm = document.getElementById('<%= txtApplyMonthly.ClientID %>');
                    var tr = document.getElementById('<%= txtApplyRegular.ClientID %>');
                    if (!tm || !tr) return true;
                    function parsePct(v) {
                        var s = (v || '').replace(/^\s+|\s+$/g, '').replace(',', '.');
                        if (s === '') return NaN;
                        return parseFloat(s);
                    }
                    var m = parsePct(tm.value);
                    var r = parsePct(tr.value);
                    if (isNaN(m) || isNaN(r)) return true;
                    if (m === 0 && r === 0) {
                        alert('For a custom discount, Monthly % and Regular % cannot both be 0. Enter at least one value greater than 0.');
                        return false;
                    }
                    return true;
                }
                function executiveConfirmApplyAll() {
                    return confirm('Apply this discount to all executive customers in this branch?');
                }
                function executiveConfirmApplySelected() {
                    var n = executiveCountApplyGridChecked();
                    if (n === 0) {
                        alert('Please select at least one customer using the checkboxes.');
                        return false;
                    }
                    return confirm('Apply this discount to ' + n + ' selected executive customer(s)?');
                }
                (function () {
                    function wireChk() {
                        var grid = document.getElementById('<%= grdCustomers.ClientID %>');
                        if (!grid) return;
                        var inputs = grid.getElementsByTagName('input');
                        for (var i = 0; i < inputs.length; i++) {
                            if (inputs[i].type === 'checkbox' && inputs[i].id && inputs[i].id.indexOf('chkCustSelect') >= 0) {
                                inputs[i].onchange = executiveRefreshSelectedApplyButton;
                            }
                        }
                        executiveRefreshSelectedApplyButton();
                    }
                    if (window.addEventListener) window.addEventListener('load', wireChk, false);
                    else if (window.attachEvent) window.attachEvent('onload', wireChk);
                })();
                if (window.addEventListener) window.addEventListener('load', executiveApplyDiscountTabInit, false);
                else if (window.attachEvent) window.attachEvent('onload', executiveApplyDiscountTabInit);
                (function syncMainTabHidden() {
                    var h = document.getElementById('<%= hdnActiveMainTab.ClientID %>');
                    var p = document.getElementById('tabPolicyNav');
                    var a = document.getElementById('tabApplyNav');
                    if (!h) return;
                    if (p) p.addEventListener('click', function () { h.value = 'policy'; });
                    if (a) a.addEventListener('click', function () { h.value = 'apply'; });
                })();
            </script>
        </form>
    </div>
</asp:Content>
