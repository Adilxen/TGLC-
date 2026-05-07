<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddProductSale.aspx.cs" Inherits="Salon_Portal.AddProductSale" %>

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
                $("#<%= ddlPaymentMethod.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
        </script>
    <script>
        //This Script is Approved for Price MASKED EDITOR
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtRecAmount.ClientID %>');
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
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Product Sale"></asp:Label></h1>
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
                                                        Style="background-color: black" OnClick="btnSearch_Click" />
                                                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                                        Style="background-color: black;" OnClick="btnReset_Click" />
                                                    <div style="margin-top: 30px; text-align: center">
                                                        <asp:Label ID="lblNoRecordsFound" runat="server" Text="No Record Found" CssClass="error-message" Visible="false" />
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
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                        <%-- Trying Modal for Lookup End --%>
            <!-- Modal Product-->
                        <div class="modal fade" id="staticBackdropProduct" data-bs-backdrop="static" data-bs-keyboard="false"
                            tabindex="-1" aria-labelledby="staticBackdropLabelProduct" aria-hidden="true">
                            <div class="modal-dialog modal-lg">
                                <div class="modal-content">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                                        <ContentTemplate>
                                            <div class="modal-header">
                                                <h5 class="modal-title" id="staticBackdropLabelProduct">Products</h5>
                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                                </button>
                                            </div>
                                            <div class="modal-body">
                                                <div>
                                                    <asp:Label ID="Label1" runat="server" Text="Search By" CssClass="form-label" />
                                                    <asp:DropDownList ID="drpSearchByProd" runat="server">
                                                        <asp:ListItem Text="Please Select" Value="0" />
                                                        <asp:ListItem Text="Product Code" Value="1" />
                                                        <asp:ListItem Text="Product Name" Value="2" />
                                                    </asp:DropDownList>
                                                    <asp:TextBox ID="txtSearchProduct" runat="server" />
                                                    <asp:Button ID="btnSearchProduct" Text="Search" runat="server" CssClass="btn btn-primary" Style="background-color: black" OnClick="btnSearchProduct_Click" />
                                                    <asp:Button ID="btnResetProduct" runat="server" Text="Reset" CssClass="btn btn-primary" Style="background-color: black;" OnClick="btnResetProduct_Click" />
                                                    <div style="margin-top: 30px; text-align: center">
                                                        <asp:Label ID="lblNoRecProduct" runat="server" Text="No Record Found" CssClass="error-message" Visible="false" />
                                                    </div>
                                                    <div class="gridview-scroll">
                                                        <asp:GridView runat="server" ID="grdProd" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                            CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                            HeaderStyle-CssClass="sticky-top" DataKeyNames="Product_Id">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                                    <ItemTemplate>
                                                                        <asp:RadioButton ID="chkSelectProduct" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                            OnCheckedChanged="chkSelectProduct_CheckedChanged" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Product Code">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProductNo" runat="server" Text='<%# Eval("Product_Code") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Product Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("Product_Name") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Product Price">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSalePrice" runat="server" Text='<%# Eval("Sale_Price") %>' />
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
                        <%-- Trying Modal for Product Lookup End --%>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>

            <div class="mb-3 form-group mt-3">
                <div class="row justify-content-between">

                    <div class="col-sm-6 col-md-6">
                        <div class="input-group" style="width: 491px">

                            <%-- Trying Modal for Lookup Start --%>
                            <!-- Button trigger modal -->
                            <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdrop" runat="server" id="btnLookup">
                                Select Customer &nbsp
                            <i class="fas fa-search"></i>
                            </button>
                        </div>
                        
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Button ID="btnList" runat="server" Text="Back To List"
                            CssClass="btn btn-primary float-end" BackColor="Black" OnClick="btnList_Click" />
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
                        <asp:TextBox ID="txtCustomerName" runat="server" Width="450" CssClass="form-control" MaxLength="50" />
                        <asp:Label ID="lblCustomerNameMsg" runat="server" CssClass="error-message" />
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <%-- Code To Merge --%>

                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblProduct" runat="server" CssClass="form-label" Text="Product" />

                        <div class="input-group" style="width: 450px">
                            <asp:DropDownList ID="ddlProduct" runat="server" CssClass="form-control" Width="370" Enabled="false" />
                            <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdropProduct" />
                            <i class="fas fa-search"></i>
                        </div>
                        
                        <asp:Label ID="lblProductMsg" runat="server" CssClass="error-message" />
                    </div>

                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSDM" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="SaleDate" runat="server" Text="Date" CssClass="form-label" />
                        <asp:TextBox ID="dtSaleDate" runat="server" type="Date" PlaceHolder="Sale Date" CssClass="form-control" Width="450" class="form-control" MaxLength="13" AutoPostBack="true" />
                        <asp:Label ID="lbldtSaleDateMsg" runat="server" CssClass="error-message" />
                    </div>

                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblQM" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblQTY" runat="server" CssClass="form-label" Text="Qty" />
                        <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" Width="450" onkeypress="return event.charCode >= 48 && event.charCode <= 57" MaxLength="3" />
                        <asp:Label ID="lblQtyMsg" runat="server" CssClass="error-message" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblPAM" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblProdPrice" runat="server" CssClass="form-label" Text="Price" />
                        <asp:TextBox ID="txtProdPrice" runat="server" CssClass="form-control" Width="450" Enabled="false" />
                        <asp:Label ID="lblProdPriceMsg" runat="server" CssClass="error-message" />
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6" runat="server">
                        <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                        <div>
                        <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" /></div>
                    </div>

                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSourceMan" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblCustomerSource" runat="server" Text="Customer Source" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlCustomerSource" runat="server" CssClass="form-control" Width="450">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div>
                            <asp:Label ID="lblCustomerSourceError" runat="server" CssClass="error-message" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="mt-2">
                <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Add" OnClick="btnAdd_Click" />
                <asp:Label ID="lblerror" runat="server" CssClass="error-message" />
            </div>
            <div runat="server" id="divgrdSale" visible="false">
                <%--false krna hy isy  filhal testing k liye true kiya hy--%>
                <div class="gridview-scroll mt-2">
                    <asp:GridView ID="grdSale" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDeleting="grdSale_RowDeleting">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                            <asp:BoundField HeaderText="Qty" DataField="Qty" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" />
                            <asp:BoundField HeaderText="Price" DataField="Price" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                            <asp:BoundField HeaderText="Total Amount" DataField="Total_Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Product?');">Delete</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="mb-3 form-group mt-3" style="width: 100%" id="masteramountsdiv" runat="server"
                    visible="false">
                    <%--false krna hy isy filhal testing k liye true kiya hy--%>

                    <div class="row">
                        <div class="col-sm-4 col-md-4" runat="server">
                            <asp:Label ID="lblTSM" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblTotal" runat="server" CssClass="form-label" Text="Total Amount" />
                            <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" Width="230" Enabled="false" />
                            <asp:Label ID="lblTotalAmtMsg" runat="server" CssClass="error-message" />
                        </div>

                        <div class="col-sm-4 col-md-4 offset-md-4" id="divTotalCost" runat="server" visible="false">
                        <asp:Label ID="lblcost" runat="server" Text="Total Cost" />
                        <asp:TextBox ID="txtcostprod" runat="server" Enabled="false" CssClass="form-control"
                            Width="230px" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-4 col-md-4">
                            <asp:Label ID="lblPaymentMethod" runat="server" CssClass="form-label" Text="Payment Method" />
                            <div><asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-control" Width="230"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentMethod_SelectedIndexChanged" /></div>
                            <div><asp:Label ID="lblPaymentMethodMessage" runat="server" CssClass="error-message" /></div>
                        </div>

                        <div class="col-sm-4 col-md-4 offset-md-4" runat="server" id="divreferenceNobank"
                            visible="false">
                            <asp:Label ID="lblrfm" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblbankRef" runat="server" CssClass="form-label" Text="Reference No" />
                            <asp:TextBox ID="txtbankref" runat="server" CssClass="form-control" Width="230" MaxLength="40" />
                            <asp:Label ID="lblbankrefmsg" runat="server" CssClass="error-message" />
                        </div>
                    </div>

                    <div class="row" runat="server" id="divpaymentboth" visible="false">
                        <div class="col-sm-4 col-md-4">
                            <asp:Label ID="lblcashbox" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblcash" runat="server" CssClass="form-label" Text="Cash" />
                            <asp:TextBox ID="txtCash" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                MaxLength="9" />
                            <asp:Label ID="lblcashmsg" runat="server" CssClass="error-message" />
                        </div>
                        <div class="col-sm-4 col-md-4 offset-md-4">
                            <asp:Label ID="lblbankbox" runat="server" CssClass="text-danger" Text="*" />
                            <asp:Label ID="lblbank" runat="server" CssClass="form-label" Text="Bank" />
                            <asp:TextBox ID="txtBank" runat="server" CssClass="form-control" Width="230" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                                MaxLength="9" />
                            <asp:Label ID="lblbankmsg" runat="server" CssClass="error-message" />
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
                            <asp:Label ID="lblRecAmountMessage" runat="server" CssClass="error-message" />
                        </div>
                    </row>


                </div>
                <div class="mt-2">
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                        Text="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                        Text="Clear" OnClick="btnClear_Click" />
                    <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
                </div>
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
     </script>
</asp:Content>
