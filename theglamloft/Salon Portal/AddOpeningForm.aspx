<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddOpeningForm.aspx.cs"
    Inherits="Salon_Portal.AddOpeningForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script>
        function isNumeric(event) {
            // Allow only digits, backspace, and decimal point
            var charCode = (event.which) ? event.which : event.keyCode;
            if (charCode == 46) {
                // Check if decimal point already exists in the textbox
                if (event.target.value.indexOf('.') !== -1) {
                    return false; // Decimal point already entered
                }
            } else if (charCode != 8 && (charCode < 48 || charCode > 57)) {
                return false; // Not a valid digit
            }

            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Product Adjustment"></asp:Label></h1>
            <hr />
        </div>
        <form runat="server">
            <!-- Modal -->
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
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Products</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearchby" runat="server" />
                                        <asp:DropDownList ID="ddlsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Product Code" Value="1" />
                                            <asp:ListItem Text="Product Name" Value="2" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdPro" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-HorizontalAlign="left" HeaderStyle-ForeColor="White"
                                                HeaderStyle-BackColor="DarkGray" HeaderStyle-CssClass="bg-light sticky-top">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnProductID" runat="server" Value='<%# Eval("Product_ID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblProductCode" runat="server" Text='<%# Eval("Product_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Product Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("Product_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div style="margin-bottom: 30px;">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                                        </div>
                                        <%--<div>
                            <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                            <asp:DropDownList ID="ddlPageNo" runat="server" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                            <asp:Label ID="lblNoofRecord" runat="server" Text="No of Record" />
                            <asp:DropDownList ID="drpNoofRecord" runat="server" OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                            </asp:DropDownList>
                            <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="float-end" />
                            </div>--%>
                                    </div>
                                    <div class="modal-footer">
                                        <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                                        <%-- <button type="button" class="btn btn-primary">Save changes</button>--%>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- TryingModal for Lookup End --%>
            
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
            <div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCode" runat="server" Text="Adjustment Code" CssClass="form-label" />
                        <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" Width="200" Enabled="false" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblProductLookup" runat="server" Text="Search Product" CssClass="form-label" />
                        <div style="display: flex; flex-direction: column; align-items: flex-start;">
                            <button type="button" class="btn btn-primary bg-black form-control" data-bs-toggle="modal"
                                data-bs-target="#staticBackdrop" style="width: 200px">
                                Product LookUp<i class="fa-solid fa-magnifying-glass" style="margin-left: 5px; color: #fafafa"></i></button>
                        </div>
                    </div>
                </div>
            </div>

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblstockinout" runat="server" Text="Stock In Or Out" CssClass="form-label" />
                        <asp:DropDownList ID="ddlinout" runat="server" CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlinout_SelectedIndexChanged">
                            <asp:ListItem Text="Please Select" Value="0" />
                            <asp:ListItem Text="Stock In" Value="1" />
                            <asp:ListItem Text="Stock Out" Value="2" />
                        </asp:DropDownList>
                        <asp:Label ID="lblstockinoutMessage" runat="server" CssClass="error-message" Text=""/>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblProductCode" runat="server" Text="Product Code" CssClass="form-label" />
                        <asp:TextBox ID="txtProductCode" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" />
                        <asp:Label ID="lblProductCodeMessage" runat="server" CssClass="error-message"
                            Text="" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblProductName" runat="server" Text="Product Name" CssClass="form-label" />
                        <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" />
                        <asp:Label ID="lblProductNameMessage" runat="server" CssClass="error-message"
                            Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblOpeningQty" runat="server" Text="Adjusted Qty In" CssClass="form-label" />
                        <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" Width="250" onkeypress="return isNumeric(event)"
                            MaxLength="8" Text="0" Enabled="false" />
                        <asp:Label ID="lblQtyMessage" runat="server" CssClass="error-message" Text="" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblOpeningQtyOut" runat="server" Text="Adjusted Qty Out" CssClass="form-label" />
                        <asp:TextBox ID="txtQtyOut" runat="server" CssClass="form-control" Width="250" onkeypress="return isNumeric(event)"
                            MaxLength="8" Text="0" Enabled="false" />
                        <asp:Label ID="lblQtyOutMessage" runat="server" CssClass="error-message"
                            Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblopeningin" runat="server" Text="Adjusted In" CssClass="form-label" />
                        <asp:DropDownList ID="ddlOpeningin" runat="server" CssClass="form-control" Width="450">
                            <asp:ListItem Text="Please Select" Value="0" />
                            <asp:ListItem Text="Master Stock" Value="1" />
                            <asp:ListItem Text="In Use Stock" Value="2" />
                        </asp:DropDownList>
                        <asp:Label ID="lblOpeninginMessage" runat="server" CssClass="error-message"
                            Text="" />
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6" runat="server">
                        <asp:Label ID="lblBM" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                CssClass="form-control" Width="450" class="form-control" >
                                <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div>
                            <asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="mt-2">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="black"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-primary"
                    BackColor="black" OnClick="btnClear_Click" />
                <asp:Label ID="lblMessage" runat="server" Text="" Font-Bold="true" />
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


