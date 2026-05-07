<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddJournalVoucherForm.aspx.cs" Inherits="Salon_Portal.AddJournalVoucherForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlDebitAcc.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
    </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $("#<%= ddlCreditAcc.ClientID %>").select2({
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
    <script>
        <%--This Script is Approved for Price MASKED EDITOR--%>
         function validatePrice(event) {
             var priceTextBox = document.getElementById('<%= txtJVAmount.ClientID %>');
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

                 // Restrict entering more than 7 digits before the dot
                 if (currentValue.indexOf('.') === -1 && currentValue.length >= 7 && keyCode !== 8 && keyCode !== 46) {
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
    <%--<script>
        var object = {status:false , ele:null}
        function validateForm(btn) {
            // Get the values of the input fields and dropdowns
            var debitAccValue = document.getElementById('<%= ddlDebitAcc.ClientID %>').value;
            var creditAccValue = document.getElementById('<%= ddlCreditAcc.ClientID %>').value;
        var amountValue = document.getElementById('<%= txtJVAmount.ClientID %>').value;
            var descriptionValue = document.getElementById('<%= txtDescription.ClientID %>').value;
            var voucherDateValue = document.getElementById('<%= dtVoucherDate.ClientID %>').value;

            // Perform the validation
            if (debitAccValue !== "0" && creditAccValue !== "0" && amountValue !== "" && descriptionValue !== "" && voucherDateValue !== "" && amountValue > 0) {
                if (object.status) {return true }
                {
                    swal({
                        title: "Are you sure",
                        text: "you want to Save?",
                        icon: "warning",
                        buttons: true,
                        dangerMode: true,
                    })
                        .then((willDelete) => {
                            if (willDelete) {
                                console.log(willDelete, "if user clicked yes;")
                                object.status = true
                                btn.click();
                                
                            } else {
                                console.log(willDelete, "if user clicked NO;")
                                
                            }
                        });
                    return false;
                }
            }
            else {
                return true;
            }
        }
    </script>--%>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
      

    <form runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1"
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
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
        <div class="container-fluid px-4">
            <div class="sticky-heading">
                <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Journal Voucher"></asp:Label></h1>
                <hr />
            </div>
            <div class="form-group">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblJVCode" runat="server" Text="Voucher No" CssClass="form-label" />
                        <asp:TextBox ID="txtJVCode" runat="server" PlaceHolder="Voucher No"
                            CssClass="form-control" Width="140" class="form-control"
                            onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);" MaxLength="7" Enabled="false" />
                        <asp:Label ID="lbl1" runat="server" Text="" Font-Bold="true" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <div align="Right">
                            <asp:Button ID="btnList" runat="server" Text="Back To List"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click"/>
                        </div>
                    </div>
                </div>
            </div>


            <div class="form-group mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblDAM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlDebitAcc" Text="*" />
                        <asp:Label ID="lblDebitAcc" runat="server" Text="Debit Account" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlDebitAcc" runat="server" PlaceHolder="Debit Account"
                            CssClass="form-control" Width="450">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:Label ID="lblDebitAccMessage" runat="server" CssClass="error-message" /></div>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCAM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlCreditAcc" Text="*" />
                        <asp:Label ID="lblCreditAcc" runat="server" Text="Credit Account" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlCreditAcc" runat="server" PlaceHolder="Credit Account"
                            CssClass="form-control" Width="450">
                            <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                        </asp:DropDownList></div>

                        <div><asp:Label ID="lblCreditAccMessage" runat="server" CssClass="error-message" /></div>
                    </div>
                </div>
            </div>

            <div class="form-group mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblJVAM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblJVAmount" runat="server" CssClass="form-label" Text="Amount" />
                        <asp:TextBox ID="txtJVAmount" runat="server" CssClass="form-control" Width="450" PlaceHolder="Amount" MaxLength="10" onkeypress="return validatePrice(event);"/>
                        <asp:Label ID="lblJVAmountMsg" runat="server" CssClass="error-message" Visible="false" />
                    </div> <%--onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));" --%>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblDM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblDescription" runat="server" CssClass="form-label" Text="Description" />
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" Width="450" PlaceHolder="Description" MaxLength="150" />
                        <asp:Label ID="lblDescriptionMsg" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                </div>
            </div>
            <div class="mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSDM" runat="server" CssClass="text-danger" AssociatedControlID="dtVoucherDate" Text="*" />
                        <asp:Label ID="VoucherDate" runat="server" Text="Voucher Date" CssClass="form-label" />
                        <asp:TextBox ID="dtVoucherDate" runat="server" type="Date" PlaceHolder="Voucher Date"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" />
                        <asp:Label ID="lbldtVoucherDateMessage" runat="server" CssClass="error-message"
                            Visible="false" />
                    </div>
                </div>
            </div>
            <div class="mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblbranchm" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <div><asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" AssociatedControlID="ddlbranch" Text="" /></div>
                    </div>
                </div>
            </div>
            <%--<div class="mt-3">
                <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Add" OnClick="btnAdd_Click" />
                <asp:Label ID="lblAddMessage" runat="server" ForeColor="Red" Font-Bold="true" Visible="false" />
            </div>--%>
            <div class="mt-3">
                    <%--<asp:GridView ID="grdJournalVoucher" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDeleting="grdJournalVoucher_RowDeleting">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnDebitAcc" runat="server" Value='<%# Bind("DebitAccount_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnCreditAcc" runat="server" Value='<%# Bind("CreditAccount_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Voucher No" DataField="JV_Code" />
                            <asp:TemplateField HeaderText="Debit Account">
                            <ItemTemplate>
                                <asp:Label ID="lblDebitAccName" runat="server" Text='<%# Eval("DebitAccountName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField HeaderText="Credit Account">
                            <ItemTemplate>
                                <asp:Label ID="lblCreditAccName" runat="server" Text='<%# Eval("CreditAccountName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:BoundField HeaderText="Amount" DataField="Amount" />
                            <asp:BoundField HeaderText="Description" DataField="Description" />
                            <asp:BoundField HeaderText="Voucher Date" DataField="VoucherDate" DataFormatString="{0:d}"/>
                            <asp:CommandField ButtonType="Button" ShowDeleteButton="true" ShowHeader="true" HeaderText="Action" />
                        </Columns>
                    </asp:GridView>--%>
            <div class="mt-4">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black"   OnClick="btnSave_Click"/><%--OnClientClick="return validateForm(this);"--%>
                
                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click"/>
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />
                <asp:Label ID="lblAddMessage" runat="server" ForeColor="Red" Font-Bold="true" Visible="false" />
                <%-- the LblAddMessage line is added here later after Sir Yasir Feedback on Add grid functionality this message shows error if user tries to select same account on both Dropdown --%>
            </div>

        </div>

        </div>
                         </ContentTemplate>
                </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlDebitAcc.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlCreditAcc.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlbranch.ClientID %>").select2({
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
