<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="AddIssuanceForm.aspx.cs" Inherits="Salon_Portal.AddIssuanceForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlIssuedBy.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlIssuedTo.ClientID %>").select2({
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
        function RestrictToInteger(event) {
            var key = event.keyCode || event.which;

            // Allow: backspace, delete, tab, escape, enter, and digits
            if (key == 8 || key == 9 || key == 13 || key == 27 || key == 46 || (key >= 48 && key <= 57)) {
                return true;
            }

            // Disallow everything else
            return false;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Issuance"></asp:Label></h1>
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
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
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
                                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                                        <asp:ListItem Text="Barcode" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Manual" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <%--<div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblIssCod" runat="server" Text="Issuance Code" CssClass="form-label" />
                        <asp:TextBox ID="txtIssueCode" runat="server" PlaceHolder="Issuance Code"
                            CssClass="form-control" Width="140" class="form-control" MaxLength="12" Enabled="false" />
                    </div>--%>
                            <div class="col-sm-6 col-md-6" id="divManualLookup" runat="server">
                                <asp:Label ID="Label2" runat="server" Text="Search Product" CssClass="form-label" />
                                <div class="input-group" style="width: 491px">

                                    <%-- Trying Modal for Lookup Start --%>
                                    <!-- Button trigger modal -->
                                    <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                                        Product Lookup &nbsp
                            <i class="fas fa-search"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6" id="divBarcode" runat="server" visible="false">
                                <asp:Label ID="lblbarcode" runat="server" CssClass="form-label" Text="Barcode" />
                                <asp:TextBox ID="txtbarcode" runat="server" CssClass="form-control" Width="450"
                                    AutoPostBack="true" OnTextChanged="txtbarcode_TextChanged" />
                                <asp:Label ID="lblbrerror" runat="server" CssClass="error-message" Visible="false" />
                            </div>

                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblBrMan" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                        CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" Text="" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblProCM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblProCod" runat="server" CssClass="form-label" Text="Product Code" />
                                <asp:TextBox ID="txtProdCode" runat="server" CssClass="form-control" Width="450" />
                                <asp:Label ID="lblProCodMessage" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblProductM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblProductName" runat="server" CssClass="form-label" Text="Product Name" />
                                <asp:DropDownList ID="ddlProductName" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged" />
                                <asp:Label ID="lblProductNameMessage" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBrand" runat="server" Text="Brand" CssClass="form-label" />
                                <asp:TextBox ID="txtBrandName" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblBrandErr" runat="server" CssClass="error-message" Text="" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblCategory" runat="server" Text="Category" CssClass="form-label" />
                                <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblCategoryErr" runat="server" CssClass="error-message" Text="" />
                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblASm" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblAvailStock" runat="server" CssClass="form-label" Text="Available Stock" />
                                <asp:TextBox ID="txtAvailableStock" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblAvailStockMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRQ" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblQty" runat="server" CssClass="form-label" Text="Issue Qty" />
                                <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" Width="450" onkeydown="return RestrictToInteger(event)"
                                    AutoPostBack="true" MaxLength="3" />
                                <asp:Label ID="lblQtyMessage" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblissBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblIssueBy" runat="server" Text="Issued By" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlIssuedBy" runat="server" PlaceHolder="Issued By"
                                        CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblIssuedByMsg" runat="server" CssClass="error-message" Text="" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblissTM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblIssueTo" runat="server" Text="Issued To" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlIssuedTo" runat="server" PlaceHolder="Issued To"
                                        CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblIssuedToMsg" runat="server" CssClass="error-message" Text="" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <%--<div class="col-sm-6 col-md-6" runat="server">
                        <asp:Label ID="lblBrMan" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                        <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                            CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" >
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" Text="" />
                    </div>--%>
                        </div>
                    </div>

                    <div class="mt-2">
                        <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Add" OnClick="btnAdd_Click" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" Text="" />
                    </div>
                    <div runat="server" id="divgrdProd" visible="false">
                        <div class="gridview-scroll mt-2">
                            <asp:GridView ID="grdIssue" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                CssClass="table table-striped" OnRowDeleting="grdIssue_RowDeleting">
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
                                    <%--<asp:BoundField HeaderText="Remaining Stock" DataField="Remaining_Stock" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" />--%>
                                    <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                                CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Product?');">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="mt-2">
                            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                Text="Save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                Text="Clear" OnClick="btnClear_Click1" />
                            <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- Modal -->
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Products</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Product Code" Value="1" />
                                            <asp:ListItem Text="Product Name" Value="2" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" OnClick="btnSearch_Click" UseSubmitBehavior="false" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdProduct" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Product_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("Product_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("Product_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Brand Name" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBrandName" runat="server" Text='<%# Eval("Brand_Name") %>' Visible="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Category Name" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCategoryName" runat="server" Text='<%# Eval("Category_Name") %>'
                                                                Visible="false" />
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
                                        <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- Trying Modal for Lookup End --%>
        </form>
    </div>
     <script type="text/javascript">
         // Define the function to initialize Select2
         function initializeSelect2() {
             $("#<%= ddlIssuedBy.ClientID %>").select2({
                 placeholder: "Please Select",
                 allowClear: true
             });
             $("#<%= ddlIssuedTo.ClientID %>").select2({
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
