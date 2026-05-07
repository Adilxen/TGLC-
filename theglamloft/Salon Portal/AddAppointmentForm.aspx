<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddAppointmentForm.aspx.cs" Inherits="Salon_Portal.AddAppointmentForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlService.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddldeal.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script>
        //This Script is Approved for Price MASKED EDITOR
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtAdvAmount.ClientID %>');
            var keyCode = event.which ? event.which : event.keyCode;
            var cursorPosition = priceTextBox.selectionStart;
            var currentValue = priceTextBox.value;

            // Allow only numeric digits, backspace, and period
            if ((keyCode >= 48 && keyCode <= 57) || keyCode === 8 || keyCode === 46) {
                // Check if the period (dot) has already been entered
                if (currentValue.indexOf('.') !== -1 && keyCode === 46) {
                    event.preventDefault();
                    return false;
                }

                // Restrict entering more than 6 digits before the dot
                if (currentValue.indexOf('.') === -1 && currentValue.length >= 6 && keyCode !== 8 && keyCode !== 46) {
                    event.preventDefault();
                    return false;
                }

                // Allow only 2 digits after the period
                if (currentValue.indexOf('.') !== -1) {
                    var parts = currentValue.split('.');
                    if (cursorPosition > currentValue.indexOf('.') && parts[1].length >= 2 && keyCode !== 8 && keyCode !== 46) {
                        event.preventDefault();
                        return false;
                    }
                }
            } else {
                event.preventDefault();
                return false;
            }

            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Appointment"></asp:Label></h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server"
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
            <%-- Trying Modal for Lookup Start --%>
            <!-- Button trigger modal -->
            <!-- Modal -->
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Customers</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Customer Code" Value="1" />
                                            <asp:ListItem Text="Customer Name" Value="2" />
                                            <asp:ListItem Text="Customer Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" OnClick="btnSearch_Click" UseSubmitBehavior="false" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found" CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdCustomer" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Customer_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnCustomerId" runat="server" Value='<%# Eval("Customer_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustCode" runat="server" Text='<%# Eval("Customer_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustName" runat="server" Text='<%# Eval("Customer_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustPhoneNo" runat="server" Text='<%# Eval("Mobile_No") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                    <div class="modal-footer">
                                        <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

            </div>
            <%-- Trying Modal for Lookup End --%>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div align="Right">
                                <asp:Button ID="btnList" runat="server" Text="Back To List"
                                    CssClass="btn btn-primary float-end" BackColor="Black" OnClick="btnList_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <br />
                                <div class="input-group" style="width: 491px">
                                    <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdrop" runat="server" id="btnLookup">
                                        Select Customer &nbsp
                            <i class="fas fa-search"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                        CssClass="form-control" Width="450" class="form-control">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <div class="d-flex align-items-center">
                                    <div class="form-check me-4">
                                        <asp:RadioButton ID="rbser" runat="server" GroupName="selection" Text="" Value="Services" AutoPostBack="true"  OnCheckedChanged="rbser_CheckedChanged" Checked="true" />
                                        <label class="form-check-label" for="rbser">
                                            Services
                                        </label>
                                    </div>
                                    <div class="form-check me-4">
                                        <asp:RadioButton ID="rddea" runat="server" GroupName="selection" Text="" Value="Deals" AutoPostBack="true" OnCheckedChanged="rddea_CheckedChanged" />
                                        <label class="form-check-label" for="rddea">
                                            Deals
                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="mb-3 form-group mt-3">
                        <div class="row">

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRC" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblCustomerPhone" runat="server" CssClass="form-label" Text="Phone No" />
                                <asp:TextBox ID="txtPhone" runat="server" Width="450" CssClass="form-control" MaxLength="13" OnTextChanged="txtPhone_TextChanged" AutoPostBack="true" />
                                <asp:Label ID="lblPhoneMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCustomerM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblCustomerName" runat="server" CssClass="form-label" Text="Customer Name" />
                                <asp:TextBox ID="txtCustomerName" runat="server" Width="450" CssClass="form-control" />
                                <asp:Label ID="lblCustomerNameMsg" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblServices" runat="server" CssClass="form-label" Text="Services" />
                                <div>
                                    <asp:DropDownList ID="ddlService" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlService_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lblServiceMsg" runat="server" CssClass="error-message" />
                                </div>
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lbldm" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lbldeal" runat="server" CssClass="form-label" Text="Deals" />
                                <div>
                                    <asp:DropDownList ID="ddldeal" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" Enabled="false" OnSelectedIndexChanged="ddldeal_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lbldealmsg" runat="server" CssClass="error-message" />
                                </div>

                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblADM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="AppointmentDate" runat="server" Text="Date" CssClass="form-label" />
                                <asp:TextBox ID="dtAppointmentDate" runat="server" type="Date" PlaceHolder="Appointment Date"
                                    CssClass="form-control" Width="450" class="form-control" MaxLength="13" AutoPostBack="true" OnTextChanged="dtAppointmentDate_TextChanged" />
                                <asp:Label ID="lbldtAppointDateMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblTM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblTime" runat="server" CssClass="form-label" Text="Time" />
                                <div>
                                    <asp:DropDownList ID="ddlTime" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                                </div>
                                <div>
                                    <asp:Label ID="lblTimeMsg" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSAM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblServAmount" runat="server" CssClass="form-label" Text="Service Amount" />
                                <asp:TextBox ID="txtServAmount" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                                <asp:Label ID="lblServAmountMsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblsp" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblserviceprovider" runat="server" CssClass="form-label" Text="Service Person" />
                                <div>
                                    <asp:DropDownList ID="ddlserviceperson" runat="server" CssClass="form-control" Width="450" />
                                </div>
                                <div>
                                    <asp:Label ID="Label3" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblTSM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblTotal" runat="server" CssClass="form-label" Text="Total Amount" />
                                <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                                <asp:Label ID="lblTotalAmtMsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRecc" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblReccuring" runat="server" CssClass="form-label" Text="Recurring Days" />
                                <asp:TextBox ID="txtrecc" runat="server" CssClass="form-control" Width="450" MaxLength="3" onkeypress="return validatePrice(event);" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                                                        <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblAM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblAdvAmt" runat="server" CssClass="form-label" Text="Advance Amount" />
                                <asp:TextBox ID="txtAdvAmount" runat="server" CssClass="form-control" Width="450" onkeypress="return validatePrice(event);" MaxLength="9" />
                                <asp:Label ID="lblAdvAmountMsg" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>

                    <div class="mt-2">
                        <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Add" OnClick="btnAdd_Click" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" />
                    </div>
                    <div runat="server" id="divgrdAppoint" visible="false">
                        <div class="gridview-scroll mt-2">
                            <asp:GridView ID="grdAppointment" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                CssClass="table table-striped" OnRowDeleting="grdAppointment_RowDeleting">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnServiceId" runat="server" Value='<%# Eval("Service_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Service Name" DataField="Service_Name" />
                                    <asp:BoundField HeaderText="Service Amount" DataField="Service_Amount" ItemStyle-HorizontalAlign="right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />
                                    <asp:BoundField HeaderText="Date" DataField="Appointment_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
                                    <asp:BoundField HeaderText="TimeSlot" DataField="TimeSlot_Id" Visible="false" />
                                    <%--iska visible false krna hy--%>
                                    <asp:BoundField HeaderText="Time" DataField="Time" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
                                    <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Service?');">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div runat="server" id="divfollowup" visible="false">
                            <h2>Client Follow up</h2>
                            <asp:Label ID="lblFollowup" runat="server" CssClass="form-label" Text="Follow Up Via" />
                            <div>
                                <asp:RadioButton ID="rbCall" runat="server" GroupName="FollowUp" Text="Call" AutoPostBack="true" OnCheckedChanged="rbCall_CheckedChanged" />
                                <asp:RadioButton ID="rbMessage" runat="server" GroupName="FollowUp" Text="Message" OnCheckedChanged="rbMessage_CheckedChanged" AutoPostBack="true" />
                            </div>

                            <div runat="server" id="divcomment" visible="false">
                                <asp:Label ID="lblComments" runat="server" CssClass="form-label" Text="Additional Comments:"></asp:Label>
                                <asp:TextBox ID="txtComments" runat="server" TextMode="MultiLine" Rows="5" Columns="40" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div runat="server" id="divcommentopt" visible="false">
                                <asp:RadioButton ID="rbconfirm" runat="server" GroupName="FollowUpStatus" Text="Confirm" />
                                <asp:RadioButton ID="rbreject" runat="server" GroupName="FollowUpStatus" Text="Reject" />
                                <asp:RadioButton ID="rbreschedule" runat="server" GroupName="FollowUpStatus" Text="Reschedule" />
                                <div>
                                    <asp:Button ID="btnResponse" runat="server" CssClass="btn btn-primary" BackColor="Black" Text="Save Follow Up" OnClick="btnResponse_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mt-2">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Clear" OnClick="btnClear_Click" />
                        <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlService.ClientID %>").select2({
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
