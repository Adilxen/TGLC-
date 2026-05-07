<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CallMasterSetup.aspx.cs" Inherits="Salon_Portal.CallMasterSetup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .setup-tabs {
            border-bottom: 1px solid #d9dee3;
            margin-bottom: 1rem;
        }
        .setup-tabs .nav-link {
            color: #6c757d;
            font-weight: 600;
            border: 0;
            border-bottom: 3px solid transparent;
            border-radius: 0;
        }
        .setup-tabs .nav-link.active {
            color: #212529;
            border-bottom-color: #212529;
            background-color: transparent;
        }
    </style>
    <script type="text/javascript">
        function allowOnlyDigits(evt) {
            var key = evt.which || evt.keyCode;
            if (key === 8 || key === 9 || key === 46 || key === 37 || key === 39) return true;
            return key >= 48 && key <= 57;
        }

        function sanitizeMasterNumber(input) {
            input.value = input.value.replace(/\D/g, '').slice(0, 10);
        }

        function switchSetupTab(tabPaneId) {
            var hidden = document.getElementById('<%= hfActiveTab.ClientID %>');
            if (hidden) {
                hidden.value = tabPaneId;
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            var hidden = document.getElementById('<%= hfActiveTab.ClientID %>');
            if (!hidden || !hidden.value) return;

            var tabButton = document.querySelector('[data-bs-target="#' + hidden.value + '"]');
            if (!tabButton || typeof bootstrap === 'undefined' || !bootstrap.Tab) return;

            bootstrap.Tab.getOrCreateInstance(tabButton).show();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Call Master Setup</h1>
            <hr />
        </div>
        <form runat="server">
            <asp:Label ID="lblMessage" runat="server" Font-Bold="true" />
            <asp:HiddenField ID="hfActiveTab" runat="server" Value="master-tab-pane" />

            <ul class="nav setup-tabs" id="callMasterSetupTabs" role="tablist">
                <li class="nav-item" role="presentation">
                    <button class="nav-link active" id="master-tab" type="button" role="tab"
                        data-bs-toggle="tab" data-bs-target="#master-tab-pane"
                        aria-controls="master-tab-pane" aria-selected="true"
                        onclick="switchSetupTab('master-tab-pane')">Master Number Registration</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="extension-tab" type="button" role="tab"
                        data-bs-toggle="tab" data-bs-target="#extension-tab-pane"
                        aria-controls="extension-tab-pane" aria-selected="false"
                        onclick="switchSetupTab('extension-tab-pane')">Extension Mapping</button>
                </li>
                <li class="nav-item" role="presentation">
                    <button class="nav-link" id="stakeholder-tab" type="button" role="tab"
                        data-bs-toggle="tab" data-bs-target="#stakeholder-tab-pane"
                        aria-controls="stakeholder-tab-pane" aria-selected="false"
                        onclick="switchSetupTab('stakeholder-tab-pane')">WhatsApp Delivery</button>
                </li>
            </ul>

            <div class="tab-content" id="callMasterSetupTabContent">
                <div class="tab-pane fade show active" id="master-tab-pane" role="tabpanel" aria-labelledby="master-tab">

            <div class="card mt-3">
                <div class="card-header">Master Number Registration</div>
                <div class="card-body">
                    <asp:HiddenField ID="hfMasterId" runat="server" Value="0" />
                    <div class="row">
                        <div class="col-md-5">
                            <asp:Label ID="Label1" runat="server" Text="Master Number" />
                            <div class="input-group">
                                <span class="input-group-text">+92</span>
                                <asp:TextBox ID="txtMasterNumber" runat="server" CssClass="form-control" MaxLength="10"
                                    placeholder="3202078195" onkeypress="return allowOnlyDigits(event);"
                                    oninput="sanitizeMasterNumber(this);" />
                            </div>
                            <asp:RequiredFieldValidator ID="rfvMasterNumber" runat="server"
                                ControlToValidate="txtMasterNumber" Display="Dynamic"
                                ErrorMessage="Master number is required." CssClass="text-danger"
                                ValidationGroup="MasterNumberGroup" />
                            <asp:RegularExpressionValidator ID="revMasterNumber" runat="server"
                                ControlToValidate="txtMasterNumber" Display="Dynamic"
                                ValidationExpression="^\d{10}$"
                                ErrorMessage="Enter exactly 10 digits after +92." CssClass="text-danger"
                                ValidationGroup="MasterNumberGroup" />
                        </div>
                        <div class="col-md-7 d-flex align-items-end">
                            <asp:Button ID="btnSaveMaster" runat="server" Text="Save" CssClass="btn btn-dark me-2"
                                ValidationGroup="MasterNumberGroup" OnClick="btnSaveMaster_Click" />
                            <asp:Button ID="btnClearMaster" runat="server" Text="Clear" CssClass="btn btn-secondary"
                                CausesValidation="false" OnClick="btnClearMaster_Click" />
                        </div>
                    </div>
                    <div class="gridview-scroll mt-3">
                        <asp:GridView ID="grdMasterNumbers" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                            DataKeyNames="Id" OnRowCommand="grdMasterNumbers_RowCommand" OnRowDataBound="grdMasterNumbers_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="MasterNumber" HeaderText="Master Number" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditMaster" runat="server" CommandName="EditMaster"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-dark me-1">Edit</asp:LinkButton>
                                        <asp:LinkButton ID="lnkDeleteMaster" runat="server" CommandName="DeleteMaster"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger"
                                            OnClientClick="return confirm('Are you sure you want to delete this master number?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

                </div>
                <div class="tab-pane fade" id="extension-tab-pane" role="tabpanel" aria-labelledby="extension-tab">

            <div class="card mt-3">
                <div class="card-header">Extension Mapping</div>
                <div class="card-body">
                    <asp:HiddenField ID="hfExtensionId" runat="server" Value="0" />
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Label ID="Label3" runat="server" Text="Extension No" />
                            <div class="input-group">
                                <span class="input-group-text">+92</span>
                                <asp:TextBox ID="txtExtensionNo" runat="server" CssClass="form-control" MaxLength="10"
                                    placeholder="3202078195" onkeypress="return allowOnlyDigits(event);"
                                    oninput="sanitizeMasterNumber(this);" />
                            </div>
                            <asp:RequiredFieldValidator ID="rfvExtensionNo" runat="server"
                                ControlToValidate="txtExtensionNo" Display="Dynamic"
                                ErrorMessage="Extension number is required." CssClass="text-danger"
                                ValidationGroup="ExtensionGroup" />
                            <asp:RegularExpressionValidator ID="revExtensionNo" runat="server"
                                ControlToValidate="txtExtensionNo" Display="Dynamic"
                                ValidationExpression="^\d{10}$"
                                ErrorMessage="Enter exactly 10 digits after +92." CssClass="text-danger"
                                ValidationGroup="ExtensionGroup" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label4" runat="server" Text="Responsible Person" />
                            <asp:DropDownList ID="ddlResponsiblePerson" runat="server" CssClass="form-control" />
                            <asp:CompareValidator ID="cvResponsiblePerson" runat="server"
                                ControlToValidate="ddlResponsiblePerson" Operator="NotEqual"
                                ValueToCompare="0" Display="Dynamic"
                                ErrorMessage="Please select a responsible person." CssClass="text-danger"
                                ValidationGroup="ExtensionGroup" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label5" runat="server" Text="Master Number" />
                            <asp:DropDownList ID="ddlMasterNumbers" runat="server" CssClass="form-control" />
                            <asp:CompareValidator ID="cvMasterNumber" runat="server"
                                ControlToValidate="ddlMasterNumbers" Operator="NotEqual"
                                ValueToCompare="0" Display="Dynamic"
                                ErrorMessage="Please select a master number." CssClass="text-danger"
                                ValidationGroup="ExtensionGroup" />
                        </div>
                        <div class="col-md-3 d-flex align-items-end">
                            <asp:Button ID="btnSaveExtension" runat="server" Text="Save" CssClass="btn btn-dark me-2"
                                ValidationGroup="ExtensionGroup" OnClick="btnSaveExtension_Click" />
                            <asp:Button ID="btnClearExtension" runat="server" Text="Clear" CssClass="btn btn-secondary"
                                CausesValidation="false" OnClick="btnClearExtension_Click" />
                        </div>
                    </div>
                    <div class="gridview-scroll mt-3">
                        <asp:GridView ID="grdExtensions" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                            DataKeyNames="Id" OnRowCommand="grdExtensions_RowCommand" OnRowDataBound="grdExtensions_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="ExtensionNo" HeaderText="Extension" />
                                <asp:BoundField DataField="PersonName" HeaderText="Person" />
                                <asp:BoundField DataField="MasterNumber" HeaderText="Master Number" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditExtension" runat="server" CommandName="EditExtension"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-dark me-1">Edit</asp:LinkButton>
                                        <asp:LinkButton ID="lnkDeleteExtension" runat="server" CommandName="DeleteExtension"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger"
                                            OnClientClick="return confirm('Are you sure you want to delete this extension mapping?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

                </div>
                <div class="tab-pane fade" id="stakeholder-tab-pane" role="tabpanel" aria-labelledby="stakeholder-tab">

            <div class="card mt-3 mb-3">
                <div class="card-header">3. WhatsApp Delivery</div>
                <div class="card-body">
                    <asp:HiddenField ID="hfStakeholderId" runat="server" Value="0" />
                    <div class="row">
                        <div class="col-md-4">
                            <asp:Label ID="Label7" runat="server" Text="Person Name" />
                            <asp:TextBox ID="txtStakeholderName" runat="server" CssClass="form-control" MaxLength="100" />
                            <asp:RequiredFieldValidator ID="rfvStakeholderName" runat="server"
                                ControlToValidate="txtStakeholderName" Display="Dynamic"
                                ErrorMessage="Person name is required." CssClass="text-danger"
                                ValidationGroup="StakeholderGroup" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="Label8" runat="server" Text="Phone Number" />
                            <div class="input-group">
                                <span class="input-group-text">+92</span>
                                <asp:TextBox ID="txtStakeholderPhone" runat="server" CssClass="form-control" MaxLength="10"
                                    placeholder="3202078195" onkeypress="return allowOnlyDigits(event);"
                                    oninput="sanitizeMasterNumber(this);" />
                            </div>
                            <asp:RequiredFieldValidator ID="rfvStakeholderPhone" runat="server"
                                ControlToValidate="txtStakeholderPhone" Display="Dynamic"
                                ErrorMessage="Phone number is required." CssClass="text-danger"
                                ValidationGroup="StakeholderGroup" />
                            <asp:RegularExpressionValidator ID="revStakeholderPhone" runat="server"
                                ControlToValidate="txtStakeholderPhone" Display="Dynamic"
                                ValidationExpression="^\d{10}$"
                                ErrorMessage="Enter exactly 10 digits after +92." CssClass="text-danger"
                                ValidationGroup="StakeholderGroup" />
                        </div>
                        <div class="col-md-5 d-flex align-items-end">
                            <asp:Button ID="btnSaveStakeholder" runat="server" Text="Save" CssClass="btn btn-dark me-2"
                                ValidationGroup="StakeholderGroup" OnClick="btnSaveStakeholder_Click" />
                            <asp:Button ID="btnClearStakeholder" runat="server" Text="Clear" CssClass="btn btn-secondary"
                                CausesValidation="false" OnClick="btnClearStakeholder_Click" />
                        </div>
                    </div>
                    <div class="gridview-scroll mt-3">
                        <asp:GridView ID="grdStakeholders" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                            DataKeyNames="Id" OnRowCommand="grdStakeholders_RowCommand" OnRowDataBound="grdStakeholders_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="PersonName" HeaderText="Person Name" />
                                <asp:BoundField DataField="PhoneNumber" HeaderText="Phone Number" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEditStakeholder" runat="server" CommandName="EditStakeholder"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-dark me-1">Edit</asp:LinkButton>
                                        <asp:LinkButton ID="lnkDeleteStakeholder" runat="server" CommandName="DeleteStakeholder"
                                            CommandArgument='<%# Eval("Id") %>' CssClass="btn btn-sm btn-danger"
                                            OnClientClick="return confirm('Are you sure you want to delete this WhatsApp delivery recipient?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
                </div>
            </div>
        </form>
    </div>
</asp:Content>
