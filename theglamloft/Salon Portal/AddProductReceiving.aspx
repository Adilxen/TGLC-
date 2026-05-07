<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddProductReceiving.aspx.cs"
    Inherits="Salon_Portal.AddProductReceiving" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview-scroll {
            height: 280px;
            overflow: auto;
            position: relative;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlVendor.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlProductName.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlType.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>

    <script>

        <%--This Script is Approved for Price MASKED EDITOR--%>
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtPrice.ClientID %>');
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Product Receiving"></asp:Label></h1>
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
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div align="Right">
                        <asp:Button ID="btnList" runat="server" Text="Back To List"
                            CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lbltype" runat="server" CssClass="form-label" Text="Entry Type" />
                                <div>
                                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" Width="450" AutoPostBack="true">
                                        <asp:ListItem Text="Barcode" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Manual" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblbarcode" runat="server" CssClass="form-label" Text="Barcode" />
                                <asp:TextBox ID="txtbarcode" runat="server" CssClass="form-control" Width="450" OnTextChanged="txtbarcode_TextChanged" AutoPostBack="true" />
                                <asp:Label ID="lblbrerror" runat="server" CssClass="error-message"
                                    Visible="false" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="LblVendor" runat="server" CssClass="form-label" Text="Vendor" />
                                <div>
                                    <asp:DropDownList ID="ddlVendor" runat="server" CssClass="form-control" Width="450" />
                                </div>
                                <div>
                                    <asp:Label ID="lblVendorMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRB" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblInvoice" runat="server" CssClass="form-label" Text="Bill No/Invoice No" />
                                <asp:TextBox ID="txtBill" runat="server" CssClass="form-control" Width="450" MaxLength="10" />
                                <asp:Label ID="lblBillNoMessage" runat="server" CssClass="error-message"
                                    Visible="false" />
                                <%--                        <asp:Label ID="lblTotalAmt" runat="server" CssClass="form-label" Text="Total Amount" />
                        <asp:TextBox ID="txtTotalAmt" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" />--%>
                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblProductName" runat="server" CssClass="form-label" Text="Product Name" />
                                <%--<asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" />--%>
                                <div>
                                    <asp:DropDownList ID="ddlProductName" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" />
                                </div>
                                <div>
                                    <asp:Label ID="lblProductNameMessage" runat="server" CssClass="error-message"
                                        Visible="false" />
                                </div>
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRP" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="LblProductCode" runat="server" CssClass="form-label" Text="Product Code" />
                                <asp:TextBox ID="txtProductCode" runat="server" CssClass="form-control" Width="450"
                                    MaxLength="8" AutoPostBack="true" OnTextChanged="txtProductCode_TextChanged" />
                                <asp:Label ID="lblProductMessage" runat="server" CssClass="error-message"
                                    Visible="false" />
                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRQ" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblQty" runat="server" CssClass="form-label" Text="Product Qty" />
                                <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" Width="450" onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);"
                                    AutoPostBack="true" MaxLength="3" />
                                <asp:Label ID="lblQtyMessage" runat="server" CssClass="error-message" Visible="false" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRPr" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblPrice" runat="server" CssClass="form-label" Text="Price" />
                                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" Width="450" MaxLength="10"
                                    onkeypress="return validatePrice(event)" />
                                <%--onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);"--%>
                                <asp:Label ID="lblPriceMessage" runat="server" CssClass="error-message" Visible="false" />
                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblexpdate" runat="server" CssClass="form-label" Text="Expiry Date" />
                                <asp:TextBox ID="txtexpdate" runat="server" type="date" PlaceHolder="Expiry Date"
                                    CssClass="form-control" Width="450" Enabled="true" />
                                <asp:Label ID="lblexpmessage" runat="server" CssClass="error-message" Visible="false" />
                            </div>

                            <div id="divBranch" class="col-sm-6 col-md-6" runat="server" visible="true">
                                <asp:Label ID="lblBrMan" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlbranch"
                                    Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                    CssClass="form-control" Width="450" class="form-control">
                                    <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                </asp:DropDownList>
                                <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" AssociatedControlID="ddlbranch"
                                    Text="" />
                            </div>
                        </div>
                    </div>
                    <div class="mt-2">
                        <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Add" OnClick="btnAdd_Click" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" Text="" />
                    </div>

                    <div class="gridview-scroll mt-2">
                        <asp:GridView ID="grdRec" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" OnRowDeleting="grdRec_RowDeleting">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnProId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Product Code" DataField="Product_Code" />
                                <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                                <asp:BoundField HeaderText="Qty" DataField="Qty" ItemStyle-HorizontalAlign="Right"
                                    HeaderStyle-CssClass="right-header" />
                                <asp:BoundField HeaderText="Price" DataField="Price" ItemStyle-HorizontalAlign="Right"
                                    HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />
                                <asp:BoundField HeaderText="Amount" DataField="Amount" ItemStyle-HorizontalAlign="Right"
                                    HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />
                                <asp:BoundField HeaderText="Expiry Date" DataField="ExpDate" ItemStyle-HorizontalAlign="Right"
                                    HeaderStyle-CssClass="right-header" DataFormatString="{0:yyyy-MM-dd}" NullDisplayText="" HtmlEncode="false" />
<%--                                <asp:TemplateField HeaderText="Expiry Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtExpDate" runat="server" CssClass="form-control"
                                            Text='<%# Eval("ExpDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="calExt" runat="server"
                                            TargetControlID="txtExpDate" Format="yyyy-MM-dd"></ajaxToolkit:CalendarExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                            CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Product?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblTotalAmt" runat="server" CssClass="form-label" Text="Total Amount" />
                                <asp:TextBox ID="txtTotalAmt" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblDiscount" runat="server" CssClass="form-label" Text="Discount (Amount or %)" />
                                <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control" Width="450" 
                                    placeholder="e.g., 5000 or 10%" AutoPostBack="true" 
                                    OnTextChanged="txtDiscount_TextChanged" MaxLength="20" />
                                <asp:Label ID="lblDiscountMessage" runat="server" CssClass="error-message" style="display:none;" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPaidAmount" runat="server" CssClass="form-label" Text="Paid Amount" />
                                <asp:TextBox ID="txtPaidAmount" runat="server" CssClass="form-control" Width="450" 
                                    Enabled="false" />
                            </div>
                        </div>
                    </div>

                    <div class="mt-2">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Save" OnClick="btnSave_Click" OnClientClick="return confirmDelete(this,'Kindly Match Paid Amount With Invoice Amount');" />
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
            $("#<%= ddlVendor.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlProductName.ClientID %>").select2({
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
    <script type="text/javascript">
        // Client-side validation for Discount field to prevent negative values
        (function () {
            function get(id) { return document.getElementById(id); }

            function showDiscountError(msg) {
                var lbl = get('<%= lblDiscountMessage.ClientID %>');
                if (lbl) {
                    lbl.style.display = 'block';
                    lbl.innerText = msg;
                }
            }

            function hideDiscountError() {
                var lbl = get('<%= lblDiscountMessage.ClientID %>');
                if (lbl) {
                    lbl.style.display = 'none';
                    lbl.innerText = '';
                }
            }

            function setSaveEnabled(enabled) {
                var btn = get('<%= btnSave.ClientID %>');
                if (btn) btn.disabled = !enabled;
            }

            function validateDiscountClient() {
                var txt = get('<%= txtDiscount.ClientID %>');
                if (!txt) return true;
                var v = txt.value.trim();
                if (v === '') { hideDiscountError(); setSaveEnabled(true); return true; }

                // handle percentage
                if (v.endsWith('%')) {
                    var num = v.substring(0, v.length - 1).trim();
                    var p = parseFloat(num);
                    if (isNaN(p)) { showDiscountError('Invalid discount percentage.'); setSaveEnabled(false); return false; }
                    if (p < 0 || p > 100) { showDiscountError('Discount percent must be between 0 and 100.'); setSaveEnabled(false); return false; }
                    hideDiscountError(); setSaveEnabled(true); return true;
                }

                // numeric amount
                var amt = parseFloat(v.replace(/,/g, ''));
                if (isNaN(amt)) { showDiscountError('Invalid discount amount.'); setSaveEnabled(false); return false; }
                if (amt < 0) { showDiscountError('Discount cannot be negative.'); setSaveEnabled(false); return false; }

                hideDiscountError(); setSaveEnabled(true); return true;
            }

            // Attach listeners after DOM ready
            Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(function () {
                var txt = get('<%= txtDiscount.ClientID %>');
                if (txt) {
                    txt.addEventListener('input', validateDiscountClient);
                    txt.addEventListener('change', validateDiscountClient);
                }
                // run once on load to set initial state
                validateDiscountClient();
            });
        })();
    </script>
</asp:Content>
