<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddServiceSale.aspx.cs"
    Inherits="Salon_Portal.AddServiceSale" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview-scroll {
            height: 270px;
            overflow: auto;
            position: relative;
        }

        .disabledButton {
            cursor: not-allowed;
            /* Add any additional styling you want to indicate that the button is disabled */
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlCustomer.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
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
            $("#<%= ddlServicePerson.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlProducts.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlPaymentMethod.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>

    <script>
        /*custom SweetAlert Popup added by Shahzeb*/
        var object1 = { status: false, ele: null };
        function confirmDelete1(ev, dynamicText) {

            if (object1.status) {
                return true;
            }

            swal({
                title: "Are you sure",
                text: dynamicText,
                /*icon: "warning",*/
                buttons: true,
                dangerMode: false
            }).then((willDelete) => {
                if (willDelete) {
                    object1.status = true;
                    object1.ele = ev;
                    object1.ele.click();
                }
            });

            return false;
        }
    </script>
    <script>
        /*custom SweetAlert Popup added by Shahzeb*/
        var object2 = { status: false, ele: null };
        function confirmDelete2(ev, dynamicText) {

            if (object2.status) {
                return true;
            }

            swal({
                title: "Are you sure",
                text: dynamicText,
                /*icon: "warning",*/
                buttons: true,
                dangerMode: false
            }).then((willDelete) => {
                if (willDelete) {
                    object2.status = true;
                    object2.ele = ev;
                    object2.ele.click();
                }
            });

            return false;
        }
    </script>
    <script>
        /*custom SweetAlert Popup added by Shahzeb*/
        var object = { status: false, ele: null };
        function confirmAdd(ev, dynamicText) {

            if (object.status) {
                return true;
            }
            swal({
                /*title: "Are you sure",*/
                text: dynamicText,
                icon: "info",
                buttons: {
                    cancel: {
                        text: "Cancel",
                        value: false,
                        visible: true,
                        className: "",
                        closeModal: true,
                    },
                    confirm: {
                        text: "OK",
                        value: true,
                        visible: true,
                        className: "",
                        closeModal: true
                    }
                },
                dangerMode: false
            }).then((value) => {
                handleConfirmation(value, ev);
            });
            return false;
        }
    </script>
    <script>
        function handleConfirmation(confirmationValue, ev) {
            if (confirmationValue === true) {
                document.getElementById('<%= hdnConfirmationValue.ClientID %>').value = confirmationValue;
                object.status = true;
                object.ele = ev;
                object.ele.click();
            } else {
                document.getElementById('<%= hdnConfirmationValue.ClientID %>').value = false;
                object.status = true;
                object.ele = ev;
                object.ele.click();
            }
        }


        function getConfirmation(ev) {
            var mydiv = document.getElementById('<%= masterproductdetail.ClientID %>');
            console.log(mydiv, "This is my div");

            // Check if the server-side div control is hidden
            var isDivHidden = '<%= masterproductdetail.Visible.ToString().ToLower() %>' === 'true';
            console.log(isDivHidden, "This is my isDivHidden");
            if (!isDivHidden) {
                console.log("inside !isDivHidden if")
                var confirmationValue = confirmAdd(ev, 'Do you want to Add Products?');
                console.log(confirmationValue, "confirmationValue");
                //document.getElementById('<%= hdnConfirmationValue.ClientID %>').value = confirmationValue;

                console.log(confirmationValue, "confirmationValue last");
                return confirmationValue;
            }
            return true;
        }
    </script>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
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
            <!-- Modal -->
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Register Customer</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnReset_Click" />
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdCus" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-HorizontalAlign="left" HeaderStyle-ForeColor="White"
                                                HeaderStyle-BackColor="DarkGray" HeaderStyle-CssClass="bg-light sticky-top">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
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
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- TryingModal for Lookup End --%>
            <div class="modal fade" id="staticBackdrop1" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel1">Employees</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="Label1" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="ddlsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Employee Code" Value="1" />
                                            <asp:ListItem Text="Employee Name" Value="2" />
                                            <asp:ListItem Text="Employee Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtsearch1" runat="server" />
                                        <asp:Button ID="btnsearch1" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnsearch1_Click" />
                                        <asp:Button ID="btnreset1" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnreset1_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblerror1msg" runat="server" Visible="false" Text="No Record Found"
                                                CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdEmployee" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Employee_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged1" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnEmployeeId" runat="server" Value='<%# Eval("Employee_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpCode" runat="server" Text='<%# Eval("Employee_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpName" runat="server" Text='<%# Eval("Employee_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpPhoneNo" runat="server" Text='<%# Eval("Phone_No") %>' />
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
            <!-- Modal Appointment-->
            <div class="modal fade" id="staticBackdropAppointment" data-bs-backdrop="static"
                data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabelAppointment" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabelAppointment">Appointments</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Appointment No" Value="1" />
                                            <asp:ListItem Text="Customer Name" Value="2" />
                                            <asp:ListItem Text="Customer Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearchAppoint" runat="server" />
                                        <asp:Button ID="btnSearchAppoint" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnSearchAppoint_Click" />
                                        <asp:Button ID="btnResetAppoint" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnResetAppoint_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblNoRecAppoint" runat="server" Visible="false" Text="No Record Found"
                                                CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdCustomer" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Customer_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelectAppoint" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelectAppoint_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnAppointmentId" runat="server" Value='<%# Eval("Appointment_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnCustomerId" runat="server" Value='<%# Eval("Customer_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Appointment No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAppointmentNo" runat="server" Text='<%# Eval("Appointment_No") %>' />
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
                                                    <asp:TemplateField HeaderText="Advance Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAdvanceAmount" runat="server" Text='<%# Eval("Advance_Amount") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- Trying Modal for Appointment Lookup End --%>
            <!-- Modal Booking-->
            <div class="modal fade" id="staticBackdropBooking" data-bs-backdrop="static"
                data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabelBooking" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanelBooking" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabelBooking">Bookings</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearchBooking" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpSearchByBooking" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Booking No" Value="1" />
                                            <asp:ListItem Text="Customer Name" Value="2" />
                                            <asp:ListItem Text="Customer Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearchBooking" runat="server" />
                                        <asp:Button ID="btnSearchBooking" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnSearchBooking_Click" />
                                        <asp:Button ID="btnResetBooking" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;" OnClick="btnResetBooking_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblNoRecBooking" runat="server" Visible="false" Text="No Record Found"
                                                CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdBooking" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelectBooking" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelectBooking_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnBookingId" runat="server" Value='<%# Eval("BookingId") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnBookingCustomerId" runat="server" Value='<%# Eval("CustomerId") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Booking No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBookingNo" runat="server" Text='<%# Eval("BookingNo") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBookingCustName" runat="server" Text='<%# Eval("CustomerName") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBookingCustPhoneNo" runat="server" Text='<%# Eval("CustomerPhoneNo") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Advance Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBookingAdvanceAmount" runat="server" Text='<%# Eval("AdvanceReceivedAmount") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- Trying Modal for Booking Lookup End --%>
            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                <ContentTemplate>
                    <div class="sticky-heading">
                        <h1 class="mt-1">
                            <asp:Label runat="server" ID="lblheading" Text="Add Service Sale"></asp:Label></h1>
                        <hr />
                        <div class="mb-1 form-group mt-1">
                            <div class="row justify-content-between">
                                <div class="col-6">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black"
                                        OnClick="btnSave_Click" />
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-primary"
                                        BackColor="Black" OnClick="btnClear_Click" />
                                    <%--<asp:Label ID="lblmsg" runat="server" Text="" Font-Bold="true" />--%>
                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblstartTime" runat="server" Enabled="false" Visible="false" />
                                    <asp:Button ID="btnList" runat="server" Text="Back To List"
                                        CssClass="btn btn-primary float-end" BackColor="Black" OnClick="btnList_Click" />
                                </div>
                            </div>

                        </div>
                    </div>
                    <div>
                        <asp:Label ID="lblmsg" runat="server" Text="" Font-Bold="true" />
                    </div>
                    <%-- Code To Merge --%>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <div class="d-flex align-items-center">
                                    <!-- Booking NO Radio Button -->
                                    <div class="form-check me-4">

                                        <asp:RadioButton ID="rbBookingNo" runat="server" GroupName="selection" Text="" Value="BookingNo" AutoPostBack="true" OnCheckedChanged="rbBookingNo_CheckedChanged"
                                            Checked="true" />
                                        <label class="form-check-label" for="rbBookingNo">
                                            Booking No
                                        </label>
                                    </div>
                                    <!-- QR Radio Button -->
                                    <div class="form-check me-4">
                                        <asp:RadioButton ID="rbqr" runat="server" GroupName="selection" Text="" Value="QR" AutoPostBack="true" OnCheckedChanged="rbqr_CheckedChanged" />
                                        <label class="form-check-label" for="rbqr">
                                            QR
                                        </label>
                                    </div>
                                    <!-- Manual Radio Button -->
                                    <div class="form-check">
                                        <asp:RadioButton ID="rbmanual" runat="server" GroupName="selection" Text="" Value="Manual" AutoPostBack="true" OnCheckedChanged="rbmanual_CheckedChanged" />
                                        <label class="form-check-label" for="rbmanual">
                                            Manual
                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBokingNo" runat="server" CssClass="form-label" Text="Booking No" />
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtBookingNo" runat="server" Width="370" CssClass="form-control" Enabled="false" />
                                    <button type="button" id="btnBookingLookup" runat="server" class="btn btn-primary bg-black"
                                        data-bs-toggle="modal" data-bs-target="#staticBackdropBooking">
                                        <i class="fas fa-search"></i>
                                    </button>
                                </div>
                                <asp:Label ID="lblbookingNomsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>
                    </div>


                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblExecQr" runat="server" CssClass="form-label" Text="Executive Card QR" />
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtExecQr" runat="server" Width="370" CssClass="form-control" AutoPostBack="true"
                                        OnTextChanged="txtExecQr_TextChanged" />
                                    <asp:Label ID="lblExecQrMsg" runat="server" CssClass="error-message" Visible="false" />
                                </div>
                                <!-- Executive customer state (separate from main QR flow) -->
                                <asp:HiddenField ID="hdnExecCustomerId" runat="server" />
                                <asp:HiddenField ID="hdnExecQrId" runat="server" />
                                <asp:HiddenField ID="hdnExecMonthlyPercent" runat="server" />
                                <asp:HiddenField ID="hdnExecRegularPercent" runat="server" />
                                <asp:HiddenField ID="hdnExecMonthlyEligible" runat="server" />
                                <asp:HiddenField ID="hdnExecQrPlain" runat="server" />
                                <asp:HiddenField ID="hdnExecDiscountActive" runat="server" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblqr" runat="server" CssClass="form-label" Text="QR Code" />
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtqr" runat="server" Width="370" CssClass="form-control" OnTextChanged="txtqr_TextChanged" AutoPostBack="true" />
                                    <asp:Label ID="lblqrmsg" runat="server" CssClass="error-message" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:Panel ID="pnlExecutiveSummary" runat="server" Visible="false" CssClass="card p-3 mt-2 shadow-sm rounded-3">
                        <h6 class="fw-bold mb-2 text-primary">Executive customer</h6>
                        <div class="row g-3">
                            <div class="col-sm-6 col-md-4">
                                <span class="form-label fw-semibold d-block mb-1">Customer</span>
                                <asp:Label ID="lblExecCustomerValue" runat="server" CssClass="form-control" Text="" />
                            </div>
                            <div class="col-sm-6 col-md-4">
                                <span class="form-label fw-semibold d-block mb-1">Card QR</span>
                                <asp:Label ID="lblExecQrValue" runat="server" CssClass="form-control" Text="" />
                            </div>
                            <div class="col-sm-12 col-md-4">
                                <span class="form-label fw-semibold d-block mb-1">Discount</span>
                                <asp:Label ID="lblExecPercentPreview" runat="server" CssClass="form-control" Text="" />
                            </div>
                        </div>
                        <div class="mt-2">
                            <asp:LinkButton ID="lnkExecOpenHistory" runat="server" CssClass="btn btn-sm btn-dark" Text="Invoice history"
                                CausesValidation="false" Visible="false" OnClick="lnkExecOpenHistory_Click" />
                        </div>
                    </asp:Panel>

                    <!-- Executive history: off-canvas (opened from Executive customer card) -->
                    <div class="offcanvas offcanvas-end" tabindex="-1" id="offcanvasExecHistorySale" aria-labelledby="offcanvasExecHistorySaleLabel" style="width: min(100%, 440px);">
                        <div class="offcanvas-header border-bottom">
                            <h5 class="offcanvas-title" id="offcanvasExecHistorySaleLabel">Executive history (12 months)</h5>
                            <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
                        </div>
                        <div class="offcanvas-body p-0 d-flex flex-column">
                            <asp:Label ID="lblExecHistoryEmpty" runat="server" CssClass="p-3 text-muted small" Visible="false" Text="No invoices in the last 12 months." />
                            <div class="gridview-scroll border-top flex-grow-1" style="max-height: calc(100vh - 120px); overflow: auto;">
                                <asp:GridView ID="grdExecHistory" runat="server"
                                    CssClass="table table-sm table-hover align-middle mb-0"
                                    AutoGenerateColumns="false" DataKeyNames="Service_Id"
                                    OnRowCommand="grdExecHistory_RowCommand" GridLines="None">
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

                    <div class="modal fade" id="modalExecInvoiceDetailSale" tabindex="-1" aria-hidden="true">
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

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblmid" runat="server" CssClass="form-label" Text="Member Id" />
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtmid" runat="server" Width="370" CssClass="form-control"
                                        MaxLength="5" OnTextChanged="txtmid_TextChanged" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <%-- Appointment field hidden - now using Booking lookup instead --%>
                    <div class="mb-3 form-group mt-3" style="display:none;">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblAppoint" runat="server" CssClass="form-label" Text="Appointment" />

                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtAppointment" runat="server" Width="370" CssClass="form-control"
                                        MaxLength="4" Enabled="false" />
                                    <button type="button" id="btnAppointLookup" runat="server" class="btn btn-primary bg-black"
                                        data-bs-toggle="modal" data-bs-target="#staticBackdropAppointment">
                                        <i class="fas fa-search"></i>
                                    </button>
                                </div>

                                <asp:Label ID="lblAppointMsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblAdvAmount" runat="server" CssClass="form-label" Text="Advance Amount" />
                                <asp:TextBox ID="txtAdvAmount" runat="server" CssClass="form-control" Enabled="false"
                                    Width="450" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCustomerType" runat="server" CssClass="form-label" Text="Customer Type" />
                                <div>
                                    <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged" />
                                </div>
                            </div>
                            <div id="divPhone" class="col-sm-6 col-md-6" runat="server" visible="true">
                                <asp:Label ID="lblRC" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblCustomerPhone" runat="server" CssClass="form-label" Text="Customer Phone No" />
                                <%--style="display: flex; align-items: center; width:450px"--%>
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtPhone" runat="server" Width="370" CssClass="form-control" AutoPostBack="true"
                                        OnTextChanged="txtPhone_TextChanged" MaxLength="13" Enabled="false" />
                                    <asp:Button ID="btnDefaultPhone" runat="server" Text="Default" OnClick="btnDefaultPhone_Click"
                                        CssClass="btn btn-primary" BackColor="Black" Enabled="false" />
                                </div>
                                <asp:Label ID="lblPhoneMessage" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                            <%--<div id="divName" class="col-sm-6 col-md-6" runat="server" visible="true">
                        <asp:Label ID="lblRN" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblCustomerName" runat="server" CssClass="form-label" Text="Customer Name" />
                        <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" Width="450"
                            MaxLength="50" />
                        <asp:Label ID="lblCustomerNameMessage" runat="server" Font-Bold="true" ForeColor="Red"
                            Visible="false" />
                    </div>--%>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div id="divRegCustomer" class="col-sm-6 col-md-6" runat="server" visible="true">
                                <asp:Label ID="lblRN" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblRegCustomerName" runat="server" CssClass="form-label" Text="Customer Name" />
                                <div class="input-group" style="width: 450px">
                                    <asp:TextBox ID="txtRegCustomerName" runat="server" CssClass="form-control" Width="400"
                                        Enabled="false" />

                                    <button type="button" id="btnLookup" runat="server" class="btn btn-primary bg-black"
                                        data-bs-toggle="modal" data-bs-target="#staticBackdrop" disabled="disabled">
                                        <i class="fas fa-search"></i>
                                    </button>
                                    <button type="button" id="btnlookup1" runat="server" class="btn btn-primary bg-black"
                                        data-bs-toggle="modal" data-bs-target="#staticBackdrop1" visible="false">
                                        <i class="fas fa-search"></i>
                                    </button>
                                </div>
                                <asp:Label ID="lblCustomerNameMessage" runat="server" CssClass="error-message"
                                    Visible="false" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                                <%--<asp:TextBox ID="txtBranch" runat="server" CssClass="form-control" Width="450" Enabled="false" />--%>
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                        CssClass="form-control" Width="450" class="form-control">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" AssociatedControlID="ddlbranch"
                                        Text="" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRS" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblServices" runat="server" CssClass="form-label" Text="Services" />
                                <div>
                                    <asp:DropDownList ID="ddlService" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlService_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lblServiceMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPrice" runat="server" CssClass="form-label" Text="Price" />
                                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" Enabled="false"
                                    Width="450" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <%--<div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblTotalAmount" runat="server" CssClass="form-label" Text="Total Amount" />
                        <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" />
                    </div>--%>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSPM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblServicePerson" runat="server" CssClass="form-label" Text="Service Person" />
                                <div>
                                    <asp:DropDownList ID="ddlServicePerson" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlServicePerson_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lblPersonMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSDM" runat="server" CssClass="text-danger" AssociatedControlID="dtSaleDate"
                                    Text="*" />
                                <asp:Label ID="SaleDate" runat="server" Text="Sale Date" CssClass="form-label" />
                                <asp:TextBox ID="dtSaleDate" runat="server" type="Date" PlaceHolder="Sale Date"
                                    CssClass="form-control" Width="450" class="form-control" MaxLength="13" OnTextChanged="dtSaleDate_TextChanged"
                                    AutoPostBack="true" />
                                <asp:Label ID="lbldtSaleDateMessage" runat="server" CssClass="error-message"
                                    Visible="false" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblreminingCredit" runat="server" Text="Remaining Credit" CssClass="form-label" />
                                <asp:TextBox ID="txtReminingCredit" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblpoints" runat="server" Text="Customer Points" CssClass="form-label" />
                                <asp:TextBox ID="txtPoints" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                            </div>
                        </div>
                    </div>



                    <div class="mt-2">
                        <asp:Button ID="btnAdd" runat="server" Text="Add Service" CssClass="btn btn-primary"
                            BackColor="Black"
                            OnClick="btnAdd_Click" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                    <div class="gridview-scroll" id="masterdetail" runat="server" visible="False">
                        <asp:GridView ID="grdSale" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" OnRowDeleting="grdSale_RowDeleting" OnRowCommand="grdSale_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnSerId" runat="server" Value='<%# Eval("Service_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Service Name" DataField="Service_Name" />
                                <asp:BoundField HeaderText="Price" DataField="Price" ItemStyle-HorizontalAlign="Right"
                                    HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnEmpId" runat="server" Value='<%# Eval("Service_Person_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Service Person" DataField="Employee_Name" />
                                <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                            CommandName="Delete" OnClientClick="return confirmDelete1(this,'you want to delete this Service?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Add Product" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkSelect" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                            CommandName="Select">Add Product</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div id="masterproductdetail" runat="server" visible="False">
                        <div class="mt-2 mb-3 form-group">
                            <div class="row">
                                <div class="col-md-3 col-sm-3">
                                    <asp:Label ID="lblServiceName" runat="server" CssClass="form-label" Text="Service" />
                                    <asp:TextBox ID="txtServiceName" runat="server" CssClass="form-control" Width="250"
                                        Enabled="false" />
                                    <asp:Label ID="lblServiceNameMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                                <div class="col-md-3 col-sm-3">
                                    <asp:Label ID="lblpm" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblProducts" runat="server" Text="Products" CssClass="form-label" />
                                    <div>
                                        <asp:DropDownList ID="ddlProducts" runat="server" CssClass="form-control" Width="250"
                                            Enabled="false" />
                                    </div>
                                    <div>
                                        <asp:Label ID="lblProductMessage" runat="server" CssClass="error-message"
                                            Visible="false" />
                                    </div>
                                </div>
                                <div class="col-md-3 col-sm-3">
                                    <asp:Label ID="lblnouM" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblNoUse" runat="server" Text="No Of Use" CssClass="form-label" />
                                    <asp:TextBox ID="txtUse" runat="server" CssClass="form-control" Width="250" onkeypress="return event.charCode >= 48 && event.charCode <= 57"
                                        MaxLength="3" />
                                    <asp:Label ID="lblUseMessage" runat="server" CssClass="error-message" Visible="false" />
                                </div>
                            </div>
                        </div>
                        <asp:Button ID="btnadd1" runat="server" Text="Add" CssClass="btn btn-primary" BackColor="Black"
                            OnClick="btnadd1_Click" />
                        <asp:Label ID="lblerror1" runat="server" CssClass="error-message" Visible="false" />
                        <div class="gridview-scroll">
                            <asp:GridView ID="grdPro" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                CssClass="table table-striped" OnRowDeleting="grdPro_RowDeleting" OnRowEditing="grdPro_RowEditing"
                                OnRowUpdating="grdPro_RowUpdating" OnRowCancelingEdit="grdPro_RowCancelingEdit">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnSerId" runat="server" Value='<%# Eval("Service_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Service Name" DataField="Service_Name" ReadOnly="true" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Products" DataField="Product_Name" ReadOnly="true" />
                                    <asp:TemplateField HeaderText="No Of Use" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNoOfUse" runat="server" Text='<%# Bind("No_Of_Use") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtNoOfUse" runat="server" Text='<%# Bind("No_Of_Use") %>' Width="96"
                                                onkeypress="return event.charCode >= 48 && event.charCode <= 57"
                                                MaxLength="3"></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Product Usage Cost" DataField="Product_Usage_Cost" ReadOnly="true"
                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />

                                    <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Delete" OnClientClick="return confirmDelete2(this,'you want to delete this Product?');">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Edit">Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lnkUpdate" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Update">Update</asp:LinkButton>
                                            <asp:LinkButton ID="lnkCancel" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Cancel">Cancel</asp:LinkButton>
                                        </EditItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:CommandField ShowEditButton="true" ShowCancelButton="true" />--%>
                                </Columns>
                            </asp:GridView>
                            <div class="row">
                                <div class="col-md-4 offset-md-4">
                                    <asp:Label runat="server" ID="lblgrdEditmsg" CssClass="error-message" Visible="false" />
                                </div>
                            </div>

                        </div>
                    </div>



                    <div class="mb-3 form-group mt-3" style="width: 100%" id="masteramountsdiv" runat="server"
                        visible="False">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblReferralCode" runat="server" CssClass="form-label" Text="Referral Code" />

                                <asp:TextBox ID="txtReferralCode" runat="server" Width="230px" CssClass="form-control" OnTextChanged="txtReferralCode_TextChanged" AutoPostBack="true" />
                                <asp:Label ID="lblReferralCodemsg" runat="server" CssClass="error-message" Visible="false" />

                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblTotalAmount" runat="server" CssClass="form-label" Text="Total Service Amount" />
                                <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" Width="230px"
                                    Enabled="false" />
                            </div>
                            <%--offset-md-4--%>
                            <div class="col-sm-4 col-md-4 offset-md-4" id="divTotalCost" runat="server" visible="false">
                                <asp:Label ID="lblcost" runat="server" Text="Total Cost" />
                                <asp:TextBox ID="txtcostprod" runat="server" Enabled="false" CssClass="form-control"
                                    Width="230px" />
                            </div>
                        </div>
                        <div class="row" id="DivDiscountedAmount" visible="false" runat="server">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblDiscountedAmount" runat="server" CssClass="form-label" Text="Discounted Amount" />
                                <asp:TextBox ID="txtDiscountedAmount" runat="server" CssClass="form-control" Width="230px"
                                    Enabled="false" />
                            </div>

                        </div>
                        <!-- 🔹 Booking Financial Summary -->
                        <div class="card p-3 mt-3 shadow-sm rounded-3" style="background-color: #fafafa;">
                            <h6 class="fw-bold mb-3 text-primary">Booking  Summary</h6>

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

                            <!-- 🔸 Discount Section -->
                            <div class="row g-3 align-items-end">
                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblDiscount" runat="server" CssClass="form-label fw-semibold" Text="Discount" />
                                    <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control"
                                        OnTextChanged="txtDiscount_TextChanged" AutoPostBack="true" />
                                </div>

                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblAfterDiscount" runat="server" CssClass="form-label fw-semibold" Text="After Discount Amount" />
                                    <asp:TextBox ID="txtAfterDiscount" runat="server" CssClass="form-control" Enabled="false" />
                                </div>
                            </div>

                            <hr class="my-3" />

                            <!-- 🔸 Payment / Advance Section -->
                            <div class="row g-3 align-items-end">
                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblPaymentMethodName" runat="server" CssClass="form-label fw-semibold" Text="Payment Method" Visible="false" />
                                    <asp:TextBox ID="txtPaymentMethodName" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>

                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblAdvanceReceived" runat="server" CssClass="form-label fw-semibold" Text="Advance Received" Visible="false" />
                                    <asp:TextBox ID="txtAdvanceReceived" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>

                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblRemaining" runat="server" CssClass="form-label fw-semibold" Text="Remaining Amount" Visible="false" />
                                    <asp:TextBox ID="txtRemaining" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>
                            </div>

                            <hr class="my-3" />

                            <!-- 🔸 Received / Other Services Section -->
                            <div class="row g-3 align-items-end">
                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblCashReceived" runat="server" CssClass="form-label fw-semibold" Text="Cash Received" Visible="false" />
                                    <asp:TextBox ID="txtCashReceived" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>

                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblBankReceived" runat="server" CssClass="form-label fw-semibold" Text="Bank Received" Visible="false" />
                                    <asp:TextBox ID="txtBankReceived" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>

                                <div class="col-sm-6 col-md-4">
                                    <asp:Label ID="lblOtherServices" runat="server" CssClass="form-label fw-semibold" Text="Other Services" Visible="false" />
                                    <asp:TextBox ID="txtOtherServices" runat="server" CssClass="form-control" Enabled="false" Visible="false" />
                                </div>
                            </div>

                            <!-- 🔹 Hidden technical fields -->
                            <asp:HiddenField ID="hdnBookingPaymentMethodId" runat="server" />
                            <asp:HiddenField ID="hdnAdvanceAdjusted" runat="server" />
                        </div>


                        <%--<div class="mb-3 form-group mt-3">--%>
                        <div class="row">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblPaymentMethod" runat="server" CssClass="form-label" Text="Payment Method" />
                                <div>
                                    <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-control" Width="230"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentMethod_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lblPaymentMethodMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                            </div>
                            <%--<div id="divAccountTitle" class="col-sm-6 col-md-6" runat="server" visible="false">
                        <asp:Label ID="lblAccountTitle" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblAccountTitle" runat="server" CssClass="form-label" Text="Account Title" />
                        <asp:DropDownList ID="ddlAccountTitle" runat="server" CssClass="form-control" Width="450"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlAccountTitle_SelectedIndexChanged" />
                        <asp:Label ID="lblAccountTitleMessage" runat="server" Font-Bold="true" ForeColor="Red" Visible="false" />
                    </div>--%>

                            <div class="col-sm-4 col-md-4 offset-md-4" runat="server" id="divreferenceNobank"
                                visible="false">
                                <asp:Label ID="lblrfm" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblbankRef" runat="server" CssClass="form-label" Text="Reference No" />
                                <asp:TextBox ID="txtbankref" runat="server" CssClass="form-control" Width="230" MaxLength="40" />
                                <asp:Label ID="lblbankrefmsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>
                        <%--</div>--%>
                        <%--<div class="mb-3 form-group mt-3">--%>
<div class="row" runat="server" id="divpaymentboth" visible="false">
    <div class="col-sm-4 col-md-4">
        <asp:Label ID="lblcashbox" runat="server" CssClass="text-danger" Text="*" />
        <asp:Label ID="lblcash" runat="server" CssClass="form-label" Text="Cash" />
        <asp:TextBox ID="txtCash" runat="server" CssClass="form-control" Width="230"
            MaxLength="9"
            onkeyup="updateRecAmount()"
            onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));" />
        <asp:Label ID="lblcashmsg" runat="server" CssClass="error-message" Visible="false" />
    </div>

    <div class="col-sm-4 col-md-4 offset-md-4">
        <asp:Label ID="lblbankbox" runat="server" CssClass="text-danger" Text="*" />
        <asp:Label ID="lblbank" runat="server" CssClass="form-label" Text="Bank" />
        <asp:TextBox ID="txtBank" runat="server" CssClass="form-control" Width="230"
            MaxLength="9"
            onkeyup="updateRecAmount()"
            onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));" />
        <asp:Label ID="lblbankmsg" runat="server" CssClass="error-message" Visible="false" />
    </div>
</div>



                        <div class="row" runat="server" id="divcreditcash" visible="false">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblcrcashbox" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrcash" runat="server" CssClass="form-label" Text="Cash" />
                                <asp:TextBox ID="txtcrcash" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrcashmsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                            <div class="col-sm-4 col-md-4 offset-md-4">
                                <asp:Label ID="lblcrcreditbox" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrcredit" runat="server" CssClass="form-label" Text="Credit" />
                                <asp:TextBox ID="txtcrcredit" runat="server" CssClass="form-control" Width="230"
                                    onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrcreditmsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>

                        <div class="row" runat="server" id="divcreditbank" visible="false">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblcrbankbox" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrbank" runat="server" CssClass="form-label" Text="Bank" />
                                <asp:TextBox ID="txtcrbank" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrbankmsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                            <div class="col-sm-4 col-md-4 offset-md-4">
                                <asp:Label ID="lblcrcreditbox1" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrcredit1" runat="server" CssClass="form-label" Text="Credit" />
                                <asp:TextBox ID="txtcrcredit1" runat="server" CssClass="form-control" Width="230"
                                    onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrcredit1msg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>

                        <div class="row" runat="server" id="divcashbankcredit" visible="false">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblcrcashbox1" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrcash1" runat="server" CssClass="form-label" Text="Cash" />
                                <asp:TextBox ID="txtcrcash1" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrcash1msg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblcrbankbox1" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrbank1" runat="server" CssClass="form-label" Text="Bank" />
                                <asp:TextBox ID="txtcrbank1" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrbank1msg" runat="server" CssClass="error-message" Visible="false" />
                            </div>

                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblcrcreditbox2" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblcrcredit2" runat="server" CssClass="form-label" Text="Credit" />
                                <asp:TextBox ID="txtcrcredit2" runat="server" CssClass="form-control" Width="230"
                                    onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblcrcredit2msg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>


                        <div class="row" runat="server" id="divpoint" visible="false">
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblredpoint" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblredeempoints" runat="server" CssClass="form-label" Text="Redeem Points" />
                                <asp:TextBox ID="txtredeempoint" runat="server" Enabled="false" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                    MaxLength="9" />
                                <asp:Label ID="lblredpointmsg" runat="server" CssClass="error-message" Visible="false" />
                            </div>
                        </div>



                        <%--</div>--%>
                        <row>
                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lblRRA" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblRecAmount" runat="server" CssClass="form-label" Text="Received Amount" />
                                <asp:TextBox ID="txtRecAmount" runat="server" CssClass="form-control"
                                    MaxLength="10" onkeypress="return event.charCode >= 48 && event.charCode <= 57"
                                    Width="230px" />
                                <asp:Label ID="lblRecAmountMessage" runat="server" CssClass="error-message"
                                    Visible="false" />
                            </div>

                            <div class="col-sm-4 col-md-4">
                                <asp:Label ID="lbltipamount" runat="server" CssClass="form-label" Text="Tip in Bank" />
                                <asp:TextBox ID="txttipamount" runat="server" CssClass="form-control"
                                    MaxLength="10" onkeypress="return event.charCode >= 48 && event.charCode <= 57"
                                    Width="230px" Text="0" />
                            </div>
                        </row>
                    </div>

                    <%--<div class="input-group mb-3" style="min-width:200px; width:200px;">
            <span class="input-group-text" id="inputGroup-sizing-default">Cost</span>
                <asp:TextBox ID="txtcostprod" runat="server" Enabled="false" CssClass="form-control" />
            </div>--%>
                    <%--<asp:Label ID="lblcost" runat="server" Text="Cost"/>--%>
                    <%--<asp:TextBox ID="txtcostprod" runat="server" Enabled="false" />--%>
                    <%--<asp:Label ID="lblcostprod" runat="server" Enabled="false"/>--%>


                    <div class="mt-2" id="masterButtonsDiv" runat="server" visible="false">

                        <asp:Button ID="btnClose" runat="server" Text="Amount Received and Close" CssClass="btn btn-primary"
                            BackColor="Black" OnClick="btnClose_Click" OnClientClick="return getConfirmation(this);" />
                        <asp:HiddenField ID="hdnConfirmationValue" runat="server" />
                        <asp:Label ID="lblErrorMsg" runat="server" Text="" CssClass="error-message" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlCustomer.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlService.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlServicePerson.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlProducts.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlPaymentMethod.ClientID %>").select2({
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

        function updateRecAmount() {
            var cash = parseFloat(document.getElementById('<%=txtCash.ClientID%>').value) || 0;
            var bank = parseFloat(document.getElementById('<%=txtBank.ClientID%>').value) || 0;
            document.getElementById('<%=txtRecAmount.ClientID%>').value = (cash + bank).toFixed(2);
        }

    </script>
</asp:Content>
