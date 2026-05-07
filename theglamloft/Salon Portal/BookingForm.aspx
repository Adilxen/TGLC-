<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="BookingForm.aspx.cs" Inherits="Salon_Portal.BookingForm" MasterPageFile="~/Site1.Master" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>


    <style>
        .error {
            color: red;
            font-size: 14px;
        }

        .success {
            color: green;
            font-weight: bold;
        }

        /* UpdateProgress overlay — must NOT use Bootstrap's .modal class (conflicts with real modals / body scroll lock). */
        .booking-update-progress-overlay {
            position: fixed;
            inset: 0;
            z-index: 200000;
            background: rgba(0, 0, 0, 0.35);
            display: none;
        }

        .booking-update-progress-overlay .booking-up-center {
            position: absolute;
            left: 50%;
            top: 50%;
            transform: translate(-50%, -50%);
            display: none;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Booking Form"></asp:Label></h1>

            <hr />

        </div>
        <form id="bookingForm" runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>


            <asp:UpdateProgress ID="UpdateProgress1" runat="server"
                DisplayAfter="0">
                <ProgressTemplate>
                    <div class="booking-update-progress-overlay" id="bookingUpdateProgressOverlay">
                        <div class="booking-up-center">
                            <img src="Images_Server/Loader.gif" alt="" />
                        </div>
                    </div>
                    <script type="text/javascript">
                        (function () {
                            var root = document.getElementById('bookingUpdateProgressOverlay');
                            if (!root) return;
                            root.style.display = 'block';
                            var c = root.querySelector('.booking-up-center');
                            if (c) c.style.display = 'block';
                        })();
                    </script>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                <ContentTemplate>

                    <div class="col-sm-12 col-md-12">
                        <div align="Right">
                            <asp:Button ID="btnList" runat="server" Text="Go To List"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                        </div>
                    </div>
                    <!-- Executive customer (QR scan) — above phone / name -->
                    <div class="row mb-3">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblExecQr" runat="server" CssClass="form-label" Text="Executive Card QR" />
                            <asp:TextBox ID="txtExecQr" runat="server" CssClass="form-control" Width="450"
                                AutoPostBack="true" OnTextChanged="txtExecQr_TextChanged" />
                            <asp:Label ID="lblExecQrMsg" runat="server" CssClass="error-message" Visible="false" />

                            <asp:HiddenField ID="hdnExecCustomerId" runat="server" />
                            <asp:HiddenField ID="hdnExecQrId" runat="server" />
                            <asp:HiddenField ID="hdnExecMonthlyPercent" runat="server" />
                            <asp:HiddenField ID="hdnExecRegularPercent" runat="server" />
                            <asp:HiddenField ID="hdnExecMonthlyEligible" runat="server" />
                            <asp:HiddenField ID="hdnExecQrPlain" runat="server" />
                            <asp:HiddenField ID="hdnExecDiscountActive" runat="server" />
                        </div>
                        <div class="col-sm-6 col-md-6">
                            <asp:Panel ID="pnlExecutiveSummary" runat="server" Visible="false" CssClass="card p-3 shadow-sm rounded-3">
                                <div class="fw-bold mb-1">Executive customer</div>
                                <div><asp:Label ID="lblExecCustomerValue" runat="server" Text="" /></div>
                                <div class="small text-muted mt-1"><asp:Label ID="lblExecPercentPreview" runat="server" Text="" /></div>
                                <div class="mt-2">
                                    <asp:LinkButton ID="lnkExecOpenHistory" runat="server" CssClass="btn btn-sm btn-dark" Text="Invoice history"
                                        CausesValidation="false" Visible="false" OnClick="lnkExecOpenHistory_Click" />
                                </div>
                            </asp:Panel>
                        </div>
                    </div>

                    <!-- Phone + Customer Name -->
                    <div class="row mb-3">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblStarPhone" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblPhone" runat="server" CssClass="form-label" Text="Phone" />
                            <!-- Phone: starts with +92, max length +92 + 10 digits = 13 -->
                            <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" AutoPostBack="true"
                                Enabled="true" Width="450" Text="+92" MaxLength="13" OnTextChanged="txtphone_TextChanged" />
                            <asp:Label ID="lblphoneError" runat="server" CssClass="error"></asp:Label>

                        </div>
                        <div id="divRegCustomer" class="col-sm-6 col-md-6" runat="server" visible="true">
                            <asp:Label ID="lblRN" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblRegCustomerName" runat="server" CssClass="form-label" Text="Customer Name" />
                            <div class="input-group" style="width: 450px">
                                <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" Width="400"
                                    Enabled="true" />

                                <button type="button" id="btnLookup" runat="server" class="btn btn-primary bg-black"
                                    data-bs-toggle="modal" data-bs-target="#staticBackdrop" onclick="syncLookupSelectionFromFormClient();">
                                    <i class="fas fa-search"></i>
                                </button>
                                <button type="button" id="btnlookup1" runat="server" class="btn btn-primary bg-black"
                                    data-bs-toggle="modal" data-bs-target="#staticBackdrop1" visible="false">
                                    <i class="fas fa-search"></i>
                                </button>
                            </div>
                            <asp:Label ID="lblCustomerNameError" runat="server" CssClass="error-message"
                                Visible="false" />
                        </div>
                    </div>

                    <!-- Customer Source -->
                    <div class="row mb-3">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblCustomerSourceStar" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblCustomerSource" runat="server" CssClass="form-label" Text="Customer Source" />
                            <asp:DropDownList ID="ddlCustomerSource" runat="server" CssClass="form-control" Width="450">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="lblCustomerSourceError" runat="server" CssClass="error-message" Visible="false" />
                        </div>
                    </div>

                    <!-- Date & Time -->
                    <div class="row mb-3">
                        <div class="col-sm-6">
                            <asp:Label ID="Label2" runat="server" CssClass="text-danger" Text="*" />

                            <asp:Label ID="lblDate" runat="server" Text="Date" CssClass="form-label" />
                            <asp:TextBox ID="dtBookingDate" runat="server" TextMode="Date" CssClass="form-control" Width="450" AutoPostBack="true" OnTextChanged="DateOrTime_Changed" />
                            <asp:Label ID="lblDateError" runat="server" CssClass="error"></asp:Label>
                        </div>
                        <div class="col-sm-6">
                            <asp:Label ID="Label1" runat="server" CssClass="text-danger" Text="*" />

                            <asp:Label ID="lblTime" runat="server" Text="Time" CssClass="form-label" />
                            <asp:TextBox ID="txtTime" runat="server" TextMode="Time" CssClass="form-control" Width="450" AutoPostBack="true" OnTextChanged="DateOrTime_Changed" />
                            <asp:Label ID="lblTimeError" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>

                    <!-- Services -->
                    <div class="row mb-3">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblSM" runat="server" CssClass="text-danger" Text="" />
                            <asp:Label ID="lblServices" runat="server" CssClass="form-label" Text="Services" />
                            <div>


                                <asp:DropDownList ID="ddlService" runat="server"
                                    CssClass="form-control searchable-ddl"
                                    Width="450"
                                    AutoPostBack="True"
                                    OnSelectedIndexChanged="ddlService_SelectedIndexChanged">
                                    <asp:ListItem Text="Please Select Service" Value="0" />
                                </asp:DropDownList>



                            </div>
                            <asp:Label ID="lblserviceError" runat="server" CssClass="error"></asp:Label>
                        </div>

                        <div class="col-sm-5">
                            <asp:Label ID="lblServicePrice" runat="server" Text="Service Price" CssClass="form-label" />
                            <asp:TextBox ID="txtServicePrice" runat="server" CssClass="form-control text-end" Width="450" ReadOnly="true" />
                        </div>

                    </div>
                    <div class="row mb-3">
                        <%--<div class="col-sm-6 col-md-6">
                    <asp:Label ID="Label4" runat="server" CssClass="text-danger" Text="*" />
                    <asp:Label ID="lblProvider" runat="server" Text="Provider" CssClass="form-label" />
                    <div>
                        <asp:DropDownList ID="ddlServicePerson" runat="server" CssClass="form-control searchable-ddl" Width="450">
                            <asp:ListItem Text="Select Provider" Value="0"></asp:ListItem>

                        </asp:DropDownList>
                    </div>
                    <asp:Label ID="lblServicePersonError" runat="server" CssClass="error"></asp:Label>
                </div>--%>
                        <div class="col-sm-6 col-md-6">

                            <asp:Label ID="lblDeal" runat="server" Text="Deal" CssClass="form-label" />
                            <div>
                                <asp:DropDownList ID="ddlDeal" runat="server" CssClass="form-control searchable-ddl" Width="450" AutoPostBack="true">
                                    <asp:ListItem Text="Select Deal" Value="0"></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                            <asp:Label ID="lblDealError" runat="server" CssClass="error"></asp:Label>
                        </div>

                        <div class="col-sm-6">
                            <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black" Text="Add" OnClick="btnAdd_Click" />
                        </div>
                    </div>


                    <!-- Grid -->
                    <asp:GridView ID="GridList" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped table-hover" OnRowDeleting="grdList_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="ServiceName" HeaderText="Service" />
                            <%--      <asp:BoundField DataField="ServiceProvider" HeaderText="Provider" />--%>
                            <asp:BoundField DataField="ServicePrice" HeaderText="Service Price" />


                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server"
                                        CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("ServicePrice") %>'
                                        OnClientClick="return confirmDelete(this,'you want to delete this Service?');"> Delete</asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <!-- OLD GridListDeal ko replace karein: -->
                    <asp:GridView ID="GridListDeal" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-bordered table-striped table-hover"
                        OnRowDeleting="grdListDeal_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="DealName" HeaderText="Deal" />
                            <asp:BoundField DataField="Deal_Price" HeaderText="Deal Price" />


                            <asp:TemplateField HeaderText="Services">
                                <ItemTemplate>
                                    <!-- HTML render karne ke liye Literal use kiya (Encode na ho) -->
                                    <asp:Literal ID="litDealServices" runat="server" Text='<%# Eval("DealServicesHtml") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDealDelete" runat="server"
                                        CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Deal_Price") %>'
                                        OnClientClick="return confirmDelete(this,'you want to delete this Deal?');">
                    Delete
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>


                    <asp:Label ID="lblGridError" runat="server" CssClass="error"></asp:Label>

                    <!-- Total -->
                    <div class="row mb-3">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblTotalAmount" runat="server" Text="Total Amount:" CssClass="form-label fw-bold" />
                            <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control  fw-bold" Width="450" ReadOnly="true" />
                        </div>
                    </div>


                    <div id="divPaymentSection" runat="server" visible="true">
                        <!-- Executive discount type (drives Discount field below when executive QR is active) -->
                        <asp:Panel ID="pnlExecutiveDiscountPayment" runat="server" Visible="false" CssClass="mb-3">
                            <div class="card p-3 border-0 shadow-sm rounded-3">
                                <div class="d-flex flex-wrap align-items-center gap-2 mb-1">
                                    <span class="fw-bold">Executive discount</span>
                                    <span class="badge rounded-pill bg-light text-secondary border fw-normal small">Executive program</span>
                                </div>
                                <div class="row g-3 mt-1">
                                    <div class="col-12 col-md-4">
                                        <asp:Label ID="lblExecDiscountType" runat="server" CssClass="form-label fw-semibold mb-1"
                                            Text="Discount type" AssociatedControlID="ddlExecDiscountType" />
                                        <asp:DropDownList ID="ddlExecDiscountType" runat="server" CssClass="form-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlExecDiscountType_SelectedIndexChanged">
                                            <asp:ListItem Text="Please select" Value="" />
                                            <asp:ListItem Text="Monthly" Value="Monthly" />
                                            <asp:ListItem Text="Regular" Value="Regular" />
                                        </asp:DropDownList>
                                        <asp:Label ID="lblExecDiscountMsg" runat="server" CssClass="error-message d-block mt-2 small" Visible="false" />
                                    </div>
                                    <div class="col-12 col-md-8">
                                        <div class="small text-muted mt-4">
                                            Monthly: once per calendar month. Regular: standard executive rate. Totals update when you choose a type.
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- Discount Row -->
                        <div class="row mb-3">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblDiscount" runat="server" Text="Discount (Amount / %)" CssClass="form-label" />
                                <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control"
                                    Width="450"
                                    Placeholder="Enter amount or % (e.g. 100 or 10%)"
                                    AutoPostBack="true" OnTextChanged="txtDiscount_TextChanged" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblAfterDiscount" runat="server" Text="After Discount" CssClass="form-label" />
                                <asp:TextBox ID="txtAfterDiscount" runat="server" CssClass="form-control" Enabled="false" Width="450" />
                            </div>
                        </div>

                        <!-- Payment Method + Received -->
                        <div class="row mb-3">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPaymentMethod" runat="server" Text="Payment Method" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-control searchable-ddl" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentMethod_SelectedIndexChanged" />
                                </div>
                            </div>

                            <!-- Single Payment -->
                            <div class="col-sm-6 col-md-6" id="divSingleReceived" runat="server">
                                <asp:Label ID="lblReceivedAmount" runat="server" Text="Received Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtReceivedAmount" runat="server" CssClass="form-control" Width="450"
                                    AutoPostBack="true" OnTextChanged="txtReceivedAmount_TextChanged"
                                    placeholder="Enter received amount" />
                            </div>
                        </div>

                        <!-- Split Payment (only for PaymentMethod_Id = 3) -->
                        <div class="row mb-3" id="divSplitPayment" runat="server" visible="false">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCashReceivedAmount" runat="server" Text="Cash Received Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtCashReceivedAmount" runat="server" CssClass="form-control" Width="450"
                                    AutoPostBack="true" OnTextChanged="txtReceivedAmount_TextChanged"
                                    placeholder="Enter cash received amount" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBankReceivedAmount" runat="server" Text="Bank Received Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtBankReceivedAmount" runat="server" CssClass="form-control" Width="450"
                                    AutoPostBack="true" OnTextChanged="txtReceivedAmount_TextChanged"
                                    placeholder="Enter bank received amount" />
                            </div>
                        </div>

                        <!-- Remaining Amount -->
                        <div class="row mb-3">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRemainingAmount" runat="server" Text="Remaining Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtRemainingAmount" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                            </div>
                        </div>
                    </div>

                    <div class="mt-2">


                        <!-- Buttons -->
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary me-2" Text="Save" OnClick="btnSave_Click" BackColor="Black" />
                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" Text="Reset" OnClick="btnClear_Click" BackColor="Black" />
                    </div>

                    <div class="mt-2">
                        <asp:Label ID="statusLabel" runat="server"></asp:Label>
                    </div>

                    <!-- Executive invoice history: off-canvas (opened from Executive customer card) -->
                    <div class="offcanvas offcanvas-end" tabindex="-1" id="offcanvasExecHistory" aria-labelledby="offcanvasExecHistoryLabel" style="width: min(100%, 440px);">
                        <div class="offcanvas-header border-bottom">
                            <h5 class="offcanvas-title" id="offcanvasExecHistoryLabel">Executive history (12 months)</h5>
                            <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
                        </div>
                        <div class="offcanvas-body p-0 d-flex flex-column">
                            <asp:Label ID="lblExecHistoryEmpty" runat="server" CssClass="p-3 text-muted small" Visible="false" Text="No invoices in the last 12 months." />
                            <div class="gridview-scroll border-top flex-grow-1" style="max-height: calc(100vh - 120px); overflow: auto;">
                                <asp:GridView ID="grdExecHistory" runat="server"
                                    CssClass="table table-sm table-hover align-middle mb-0"
                                    AutoGenerateColumns="false" DataKeyNames="Service_Id" GridLines="None"
                                    OnRowCommand="grdExecHistory_RowCommand">
                                    <HeaderStyle CssClass="bg-light" />
                                    <Columns>
                                        <asp:BoundField HeaderText="Invoice" DataField="Service_No" />
                                        <asp:BoundField HeaderText="Date" DataField="Sale_Date" DataFormatString="{0:yyyy-MM-dd}" />
                                        <asp:BoundField HeaderText="Total" DataField="Total_Amount" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end fw-semibold" />
                                        <asp:BoundField HeaderText="Received" DataField="Receive_Amount" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" />
                                        <asp:TemplateField HeaderText="" HeaderStyle-Width="70px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkExecInvView" runat="server" Text="View" CssClass="btn btn-sm btn-outline-dark px-2"
                                                    CommandName="ViewInvoice" CommandArgument='<%# Eval("Service_Id") %>' CausesValidation="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <!-- Executive invoice line detail -->
                    <div class="modal fade" id="modalExecInvoiceDetail" tabindex="-1" aria-hidden="true">
                        <div class="modal-dialog modal-lg modal-dialog-scrollable">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title"><asp:Label ID="lblExecInvDetailTitle" runat="server" Text="Invoice detail" /></h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <asp:Label ID="lblExecInvDetailSummary" runat="server" CssClass="small text-muted d-block mb-3" />
                                    <div class="table-responsive border rounded-2">
                                        <asp:GridView ID="grdExecInvoiceDetail" runat="server" CssClass="table table-sm align-middle mb-0"
                                            AutoGenerateColumns="false" GridLines="None">
                                            <HeaderStyle CssClass="bg-light" />
                                            <Columns>
                                                <asp:BoundField HeaderText="Service" DataField="Service_Name" />
                                                <asp:BoundField HeaderText="Price" DataField="Price" DataFormatString="{0:N0}" ItemStyle-CssClass="text-end" />
                                                <asp:BoundField HeaderText="Provider" DataField="Employee_Name" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>

            </asp:UpdatePanel>
            <!-- Modal -->
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Register Customer</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <asp:Panel ID="pnlLookupSearch" runat="server" DefaultButton="btnSearch">
                                    <div>
                                        <asp:TextBox ID="txtSearch" runat="server"
                                             />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;"
                                            UseSubmitBehavior="false"
                                            CausesValidation="false"
                                            OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;"
                                            UseSubmitBehavior="false"
                                            CausesValidation="false"
                                            OnClick="btnReset_Click" />
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdCus" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-HorizontalAlign="left" HeaderStyle-ForeColor="White"
                                                HeaderStyle-BackColor="DarkGray" HeaderStyle-CssClass="bg-light sticky-top">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check"
                                                                onclick="selectCustomerFromLookup(this);" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCusName" runat="server" Text='<%# Eval("Customer_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mobile No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblmobile" runat="server" Text='<%# Eval("Mobile_No") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div style="margin-bottom: 30px;">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                                        </div>
                                    </div>
                                    </asp:Panel>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnReset" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>


        </form>
    </div>

    <script type="text/javascript">                    
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('staticBackdrop'));
            myModal.show();
        }

        function closeModal() {
            var myModalEl = document.getElementById('staticBackdrop');
            var modal = bootstrap.Modal.getInstance(myModalEl);
            if (modal) modal.hide();
            setTimeout(glamloftBookingUnlockScroll, 0);
        }

        /** Fixes stuck page (no scroll) after Bootstrap modal/offcanvas + ASP.NET partial postbacks. */
        function glamloftBookingUnlockScroll() {
            try {
                var anyModalShown = document.querySelector('.modal.show');
                var anyOffShown = document.querySelector('.offcanvas.show');
                if (anyModalShown || anyOffShown)
                    return;

                document.body.classList.remove('modal-open');
                document.body.style.removeProperty('overflow');
                document.body.style.removeProperty('padding-right');
                document.documentElement.style.removeProperty('overflow');

                document.querySelectorAll('.modal-backdrop').forEach(function (el) {
                    el.remove();
                });
                document.querySelectorAll('.offcanvas-backdrop').forEach(function (el) {
                    el.remove();
                });
            } catch (e) { /* ignore */ }
        }

        document.addEventListener('hidden.bs.modal', function () {
            setTimeout(glamloftBookingUnlockScroll, 10);
        });
        document.addEventListener('hidden.bs.offcanvas', function () {
            setTimeout(glamloftBookingUnlockScroll, 10);
        });

        function normalizePhone(value) {
            return (value || '').replace(/\s+/g, '').replace(/[^\d+]/g, '');
        }

        function syncLookupSelectionFromFormClient() {
            const grid = document.getElementById('<%= grdCus.ClientID %>');
            const phoneInput = document.getElementById('<%= txtphone.ClientID %>');
            const nameInput = document.getElementById('<%= txtCustomerName.ClientID %>');
            if (!grid || !phoneInput || !nameInput) return;

            const selectedPhone = normalizePhone(phoneInput.value || '');
            const selectedName = (nameInput.value || '').trim().toLowerCase();
            const hasUsablePhone = selectedPhone && selectedPhone !== '+92';

            const rows = grid.querySelectorAll('tr');
            rows.forEach(row => {
                const checkbox = row.querySelector('input[type="checkbox"]');
                if (!checkbox) return;

                const nameLabel = row.querySelector('[id*="lblCusName"]');
                const phoneLabel = row.querySelector('[id*="lblmobile"]');
                const rowName = (nameLabel ? nameLabel.textContent : '').trim().toLowerCase();
                const rowPhone = normalizePhone(phoneLabel ? phoneLabel.textContent : '');

                let isSelected = false;
                if (hasUsablePhone) {
                    isSelected = rowPhone === selectedPhone;
                }

                if (!isSelected && selectedName) {
                    isSelected = rowName === selectedName;
                }

                checkbox.checked = !!isSelected;
            });
        }

        function selectCustomerFromLookup(checkbox) {
            const row = checkbox.closest('tr');
            if (!row) return;

            const grid = document.getElementById('<%= grdCus.ClientID %>');
            if (!grid) return;

            // Keep single-select behavior in lookup.
            grid.querySelectorAll('input[type="checkbox"]').forEach(cb => {
                if (cb !== checkbox) cb.checked = false;
            });

            const phoneInput = document.getElementById('<%= txtphone.ClientID %>');
            const nameInput = document.getElementById('<%= txtCustomerName.ClientID %>');
            if (!phoneInput || !nameInput) return;

            if (checkbox.checked) {
                const nameLabel = row.querySelector('[id*="lblCusName"]');
                const phoneLabel = row.querySelector('[id*="lblmobile"]');
                const selectedName = nameLabel ? nameLabel.textContent.trim() : '';
                const selectedPhone = phoneLabel ? phoneLabel.textContent.trim() : '';

                nameInput.value = selectedName;
                phoneInput.value = selectedPhone;

                closeModal();
                __doPostBack('<%= txtphone.UniqueID %>', '');
            } else {
                nameInput.value = '';
                phoneInput.value = '+92';
                __doPostBack('<%= txtphone.UniqueID %>', '');
            }
        }

        $(function () {
            function initializeSelect2() {
                $('.searchable-ddl').select2({
                    width: 'resolve',
                    placeholder: "Please Select",
                    allowClear: true
                }).on('select2:open', function () {
                    // Automatically focus the search box when dropdown opens
                    let searchField = document.querySelector('.select2-container--open .select2-search__field');
                    if (searchField) {
                        searchField.focus();
                    }
                });
            }

            // Function to set minimum date to today (block past dates)
            function setMinDate() {
                const dateInput = document.getElementById('<%= dtBookingDate.ClientID %>');
                if (dateInput) {
                    const today = new Date();
                    const todayString = today.toISOString().split('T')[0]; // Format: YYYY-MM-DD
                    dateInput.setAttribute('min', todayString);
                }
            }

            // Run once on page load
            $(document).ready(function () {
                initializeSelect2();
                setMinDate();
            });

            // Run again after every partial postback (UpdatePanel refresh)
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                initializeSelect2();
                setMinDate();
                setTimeout(glamloftBookingUnlockScroll, 0);
            });

            // -------- PHONE VALIDATION & FORMATTING --------
            const phoneInput = document.getElementById('<%= txtphone.ClientID %>');
            const PREFIX = "+92";
            const MAX_DIGITS = 10;

            function sanitizePhone(value) {
                if (!value.startsWith(PREFIX)) value = PREFIX + value;
                const digits = value.slice(PREFIX.length).replace(/\D/g, "").slice(0, MAX_DIGITS);
                return PREFIX + digits;
            }

            function setCaretPosition(pos) {
                requestAnimationFrame(() => {
                    try { phoneInput.setSelectionRange(pos, pos); } catch { }
                });
            }

            function validatePhone() {
                return /^\+92\d{10}$/.test(phoneInput.value);
            }

            // Prevent deleting prefix
            phoneInput.addEventListener('keydown', e => {
                if (phoneInput.selectionStart <= PREFIX.length && (e.key === 'Backspace' || e.key === 'Delete')) {
                    e.preventDefault();
                    setCaretPosition(PREFIX.length);
                }
            });

            // Prevent typing before prefix
            phoneInput.addEventListener('beforeinput', e => {
                if (phoneInput.selectionStart < PREFIX.length) e.preventDefault();
            });

            // Sanitize input on change
            phoneInput.addEventListener('input', () => {
                const caret = Math.max(PREFIX.length, phoneInput.selectionStart || PREFIX.length);
                phoneInput.value = sanitizePhone(phoneInput.value);
                if (caret < PREFIX.length) setCaretPosition(PREFIX.length);
            });

            // Handle paste
            phoneInput.addEventListener('paste', e => {
                e.preventDefault();
                const paste = (e.clipboardData || window.clipboardData).getData('text').replace(/\D/g, "");
                const existing = phoneInput.value.slice(PREFIX.length);
                const caret = Math.max(PREFIX.length, phoneInput.selectionStart || PREFIX.length);
                const left = existing.slice(0, caret - PREFIX.length);
                const right = existing.slice(caret - PREFIX.length);
                const room = MAX_DIGITS - (left.length + right.length);
                const toInsert = paste.slice(0, room);
                phoneInput.value = PREFIX + (left + toInsert + right).slice(0, MAX_DIGITS);
                setCaretPosition(PREFIX.length + left.length + toInsert.length);
            });

            // Initialize phone field
            phoneInput.value = sanitizePhone(phoneInput.value || PREFIX);
            phoneInput.addEventListener('focus', () => {
                if (!phoneInput.value.startsWith(PREFIX)) phoneInput.value = PREFIX;
                if (phoneInput.selectionStart < PREFIX.length) setCaretPosition(phoneInput.value.length);
            });
            document.querySelectorAll('#<%= txtDiscount.ClientID %>, #<%= txtReceivedAmount.ClientID %>, #<%= txtCashReceivedAmount.ClientID %>, #<%= txtBankReceivedAmount.ClientID %>')
                .forEach(el => el.addEventListener('input', function () {
                    __doPostBack(this.name, '');
                }));



        });
    </script>



</asp:Content>
