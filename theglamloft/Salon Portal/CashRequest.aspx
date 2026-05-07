<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CashRequest.aspx.cs" Inherits="Salon_Portal.CashRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server" />
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">

    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Agents Cash Requests</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <!-- Search Filters -->
                    <div class="row mb-3">
                        <div class="col-md-3">
                            <asp:Label ID="lblSearch" runat="server" Text="Search By:" CssClass="form-label" />
                            <asp:DropDownList ID="drpSearchby" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged" CssClass="form-select">
                                <asp:ListItem Text="Name" Value="1" />
                                <asp:ListItem Text="Phone" Value="2" />
                                <asp:ListItem Text="Status" Value="3" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-3 mt-4">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Enter search term" />
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" Visible="false">
                                <asp:ListItem Text="All" Value="0" />
                                <asp:ListItem Text="Pending" Value="1" />
                                <asp:ListItem Text="Paid" Value="2" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-3 align-self-end">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" Style="background-color: black;" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary ms-2" OnClick="btnReset_Click" />
                        </div>
                    </div>

                    <!-- No Records Label -->
                    <div style="text-align: center">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="Sorry! No Records Found" CssClass="error-message" />
                    </div>

                    <!-- GridView -->
                    <div class="gridview-scroll mt-3">
                        <asp:GridView ID="grdCashRequest" runat="server" AutoGenerateColumns="false"
                            CssClass="table table-striped text-center"
                            HeaderStyle-CssClass="bg-light sticky-top"
                            DataKeyNames="MarketingDB_Id"
                            OnRowCommand="grdCashRequest_RowCommand"
                            OnRowDataBound="grdCashRequest_RowDataBound">
                            <Columns>
                                <asp:BoundField HeaderText="Agent Name" DataField="Name" />
                                <asp:BoundField HeaderText="Phone No" DataField="Phone_no" />
                                <asp:BoundField HeaderText="Points" DataField="Points" ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField HeaderText="Cash (PKR)" DataField="Cash" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Right" />

                                <asp:BoundField HeaderText="Status" DataField="Status" />

                                <asp:BoundField HeaderText="Insert Date" DataField="Insert_Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Button ID="btnPayNow"
                                            runat="server"
                                            Text="Pay Now"
                                            CssClass="btn btn-success btn-sm"
                                            CommandName="PayNow"
                                            CommandArgument='<%# Eval("MarketingDB_Id") %>' />

                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>




                    <!-- Pagination -->
                    <div class="mt-3">
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No:" />
                        <asp:DropDownList ID="ddlPageNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" />

                        <asp:Label ID="lblNoofRecord" runat="server" Text="Records per page:" CssClass="ms-2" />
                        <asp:DropDownList ID="drpNoofRecord" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                        </asp:DropDownList>

                        <asp:Label ID="lblRecordCount" runat="server" Text="Total Records: 0" CssClass="float-end" />
                    </div>


                    <!-- OTP Send Modal -->
                    <div class="modal fade" id="otpSendModal" tabindex="-1" aria-labelledby="otpSendLabel" aria-hidden="true">
                        <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
                                <div class="modal-header bg-dark text-white">
                                    <h5 class="modal-title" id="otpSendLabel">Send OTP Verification</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <asp:HiddenField ID="hdnMarketingDbId" runat="server" />

                                    <p class="fw-semibold mb-2">Select where to send OTP:</p>

                                    <div class="mb-3">
                                        <div class="form-check">
                                            <input type="radio" id="rdoSendApp" name="otpMethod" value="App" class="form-check-input" checked />
                                            <label class="form-check-label" for="rdoSendApp">Send to Agent App</label>
                                        </div>
                                        <div class="form-check">
                                            <input type="radio" id="rdoSendWhatsApp" name="otpMethod" value="WhatsApp" class="form-check-input" />
                                            <label class="form-check-label" for="rdoSendWhatsApp">Send to WhatsApp</label>
                                        </div>
                                    </div>

                                    <hr />
                                    <asp:Label ID="lblOtpErrorSend" runat="server" CssClass="text-danger d-block mb-2" Visible="false"></asp:Label>
                                    <asp:Button ID="btnSendOtp" runat="server" Text="Send OTP" CssClass="btn btn-secondary w-100" OnClick="btnSendOtp_Click" v />
                                </div>
                            </div>
                        </div>
                    </div>


                    <!-- OTP Verify Modal -->
                    <div class="modal fade" id="otpVerifyModal" tabindex="-1" aria-labelledby="otpVerifyLabel" aria-hidden="true">
                        <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
                                <div class="modal-header bg-dark text-white">
                                    <h5 class="modal-title" id="otpVerifyLabel">Enter OTP to Verify</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <label>Enter OTP:</label>
                                    <asp:TextBox ID="txtOtp" runat="server" CssClass="form-control mb-2" MaxLength="6"></asp:TextBox>
                                    <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
                                    <asp:Button ID="btnVerifyOtp" runat="server" Text="Verify & Pay" CssClass="btn btn-success" OnClick="btnVerifyOtp_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <script>
                        // ===============================
                        //  OTP Modal Control Functions
                        // ===============================

                        // 🔹 Show "Send OTP" modal and store MarketingDbId
                        function showSendOtpModal(marketingDbId) {
                            // Set hidden field with selected agent/request ID
                            document.getElementById('<%= hdnMarketingDbId.ClientID %>').value = marketingDbId;

                            // Show the "Send OTP" modal
                            var sendModal = new bootstrap.Modal(document.getElementById('otpSendModal'));
                            sendModal.show();
                        }

                        // 🔹 Show "Verify OTP" modal (called after successful send)
                        function showVerifyOtpModal() {
                            var verifyModal = new bootstrap.Modal(document.getElementById('otpVerifyModal'));
                            verifyModal.show();
                        }

                        // 🔹 Close "Verify OTP" modal (used after successful verification)
                        function closeVerifyOtpModal() {
                            var verifyModalEl = document.getElementById('otpVerifyModal');
                            var modal = bootstrap.Modal.getInstance(verifyModalEl);
                            if (modal) {
                                modal.hide();
                            } else {
                                // fallback if not initialized
                                $('#otpVerifyModal').modal('hide');
                            }
                        }

                        // Optional: Close Send OTP Modal (if needed manually)
                        function closeSendOtpModal() {
                            var sendModalEl = document.getElementById('otpSendModal');
                            var modal = bootstrap.Modal.getInstance(sendModalEl);
                            if (modal) {
                                modal.hide();
                            } else {
                                $('#otpSendModal').modal('hide');
                            }
                        }
                        // 🔹 Fix stuck backdrop (shadow layer)
                        $(document).off('hidden.bs.modal').on('hidden.bs.modal', '.modal', function () {
                            if ($('.modal.show').length === 0) {
                                $('body').removeClass('modal-open');
                                $('.modal-backdrop').remove();
                            }
                        });

                    </script>


                </ContentTemplate>
            </asp:UpdatePanel>

        </form>
    </div>

    <script src="~/Scripts/jquery.min.js"></script>
    <script src="~/Scripts/bootstrap.bundle.min.js"></script>

</asp:Content>



