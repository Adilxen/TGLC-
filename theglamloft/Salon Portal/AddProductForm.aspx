<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="AddProductForm.aspx.cs" Inherits="Salon_Portal.AddProductForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            console.log('Select2 available:')
            $("#<%= ddlbrand.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlcategory.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlUnit.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script>
        <%--This Script is Approved for Price MASKED EDITOR--%>
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtUPrice.ClientID %>');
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

        function validateComPrice(event) {
            var compriceTextBox = document.getElementById('<%= txtCompanyPrice.ClientID %>');
            var keyCode = event.which ? event.which : event.keyCode;
            var cursorPosition = compriceTextBox.selectionStart;
            var currentValue = compriceTextBox.value;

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

        function validateMinPrice(event) {
            var minpriceTextBox = document.getElementById('<%= txtMinPrice.ClientID %>');
            var keyCode = event.which ? event.which : event.keyCode;
            var cursorPosition = minpriceTextBox.selectionStart;
            var currentValue = minpriceTextBox.value;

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

        function validateMaxPrice(event) {
            var maxpriceTextBox = document.getElementById('<%= txtMaxPrice.ClientID %>');
            var keyCode = event.which ? event.which : event.keyCode;
            var cursorPosition = maxpriceTextBox.selectionStart;
            var currentValue = maxpriceTextBox.value;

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

    <script type="text/javascript">
        function disableEnterKey(event) {
            if (event.keyCode === 13) {
                event.preventDefault();
                return false;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Product"></asp:Label></h1>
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

            <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <div class="form-group mt-4">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblProdCode" runat="server" Text="Product Code" CssClass="form-label" />
                                <asp:TextBox ID="txtPrdCode" runat="server" PlaceHolder="Product Code"
                                    CssClass="form-control" Width="140" class="form-control" Enabled="false"
                                    MaxLength="8" />
                                <asp:Label ID="lbl1" runat="server" Text="" Font-Bold="true" CssClass="error-message" />

                            </div>
                            <div class="col-sm-6 col-md-6">
                                <div align="Right">
                                    <asp:Button ID="btnList" runat="server" Text="Back To List"
                                        CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-4">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPM" runat="server" CssClass="text-danger" AssociatedControlID="txtProdName"
                                    Text="*" Font-Bold="true" />
                                <asp:Label ID="lblProdName" runat="server" Text="Product Name" CssClass="form-label" />
                                <asp:TextBox ID="txtProdName" runat="server" PlaceHolder="Product Name"
                                    CssClass="form-control" Width="450" MaxLength="500" AutoPostBack="true" OnTextChanged="txtProdName_TextChanged" />
                                <asp:Label ID="lblprodnameerr" runat="server" Text="" Font-Bold="true" CssClass="error-message" />

                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtProdDesc"
                                    Text="*" />
                                <asp:Label ID="lblProdDesc" runat="server" Text="Product Description" CssClass="form-label" />
                                <asp:TextBox ID="txtProdDesc" runat="server" PlaceHolder="Product Description"
                                    CssClass="form-control" Width="450" MaxLength="500" AutoPostBack="true" OnTextChanged="txtProdDesc_TextChanged" />
                                <asp:Label ID="lblproddescerr" runat="server" Text="" Font-Bold="true" CssClass="error-message" />

                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-4">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlbrand"
                                    Text="*" />
                                <asp:Label ID="lblBrand" runat="server" Text="Brand" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlbrand" runat="server" PlaceHolder="Brand"
                                        CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlbrand_SelectedIndexChanged">
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <asp:Label ID="lblBrandErr" runat="server" CssClass="error-message" Text="" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblwm" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtweight" Text="*" />
                                <asp:Label ID="lblweight" runat="server" Text="Product Weight" CssClass="form-label" />
                                <asp:TextBox ID="txtweight" runat="server" PlaceHolder="Product Weight"
                                    CssClass="form-control" Width="450" MaxLength="50" AutoPostBack="true" OnTextChanged="txtweight_TextChanged" />
                                <asp:Label ID="lblwerighterror" runat="server" CssClass="error-message" Text="" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-4">
                        <div class="row">

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblUM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlunit" Text="*" />
                                <asp:Label ID="lblUnit" runat="server" Text="Unit" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlUnit" runat="server" CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlUnit_SelectedIndexChanged">
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Label ID="lbluniterror" runat="server" CssClass="error-message" Text="" />

                                </div>
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lbl" runat="server" Text="Product Image" CssClass="form-label" />
                                <asp:FileUpload ID="FUImage" runat="server" CssClass="form-control" Width="450" title="Allowed File Types: JPEG, PNG, JPG, IMG" />
                                <asp:Label ID="lblimageerr" runat="server" CssClass="error-message" Text="" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-4">
                        <div class="row">

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlcategory"
                                    Text="*" />
                                <asp:Label ID="lblCategory" runat="server" Text="Category" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlcategory" runat="server" PlaceHolder="Category"
                                        CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <asp:Label ID="lblCatErr" runat="server" CssClass="error-message" Text="" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblNoTM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtNoofTimes"
                                    Text="*" />
                                <asp:Label ID="lblNoofT" runat="server" Text="No of Times" CssClass="form-label" />
                                <asp:TextBox ID="txtNoofTimes" runat="server" PlaceHolder="No of Times"
                                    CssClass="form-control" Width="450" MaxLength="2" onkeypress="return(!(event.keyCode>=58) && event.keyCode != 32 && !(event.keyCode<=47));" />
                                <asp:Label ID="lbltimeserr" runat="server" CssClass="error-message" Text="" />
                            </div>
                        </div>
                        <div class="form-group mt-4">
                            <div class="row">

                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lbl7" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtUPrice"
                                        Text="*" />
                                    <asp:Label ID="lblUPrice" runat="server" Text="Actual Price" CssClass="form-label" />
                                    <asp:TextBox ID="txtUPrice" runat="server" PlaceHolder="Actual Price"
                                        CssClass="form-control" Width="450" class="form-control" onkeypress="return validatePrice(event)" OnTextChanged="txtUPrice_TextChanged" AutoPostBack="true"
                                        MaxLength="10" TextMode="SingleLine" />
                                    <asp:Label ID="lblupriceerr" runat="server" CssClass="error-message" Text="" />
                                </div>

                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblCPM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtCompanyPrice"
                                        Text="*" />
                                    <asp:Label ID="lblCompanyPrice" runat="server" Text="Company Price" CssClass="form-label" />
                                    <asp:TextBox ID="txtCompanyPrice" runat="server" PlaceHolder="Company Price"
                                        CssClass="form-control" Width="450" class="form-control" onkeypress="return validateComPrice(event)"
                                        MaxLength="10" TextMode="SingleLine" Enabled="false" />
                                    <asp:Label ID="lblcpriceerr" runat="server" CssClass="error-message" Text="" />
                                </div>
                            </div>
                        </div>

                        <div class="form-group mt-4">
                            <div class="row">

                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblMPM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtMinPrice"
                                        Text="*" />
                                    <asp:Label ID="lblMinPrice" runat="server" Text="Min Price" CssClass="form-label" />
                                    <asp:TextBox ID="txtMinPrice" runat="server" PlaceHolder="Product Min Price"
                                        CssClass="form-control" Width="450" class="form-control" onkeypress="return validateMinPrice(event)"
                                        MaxLength="10" TextMode="SingleLine" Enabled="false" />
                                    <asp:Label ID="lblminpriceerr" runat="server" CssClass="error-message" Text="" />
                                </div>

                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblMaxPM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtMaxPrice"
                                        Text="*" />
                                    <asp:Label ID="lblMaxPrice" runat="server" Text="Max Price" CssClass="form-label" />
                                    <asp:TextBox ID="txtMaxPrice" runat="server" PlaceHolder="Product Max Price"
                                        CssClass="form-control" Width="450" class="form-control" onkeypress="return validateMaxPrice(event)"
                                        MaxLength="10" TextMode="SingleLine" Enabled="false" />
                                    <asp:Label ID="lblmaxpriceerr" runat="server" CssClass="error-message" Text="" />
                                </div>
                            </div>
                        </div>


                        <div class="form-group mt-4">
                            <div class="row">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblBarcode" runat="server" Text="Barcode" CssClass="form-label" />
                                    <asp:TextBox ID="txtbarcode" runat="server" PlaceHolder="Barcode"
                                        CssClass="form-control" Width="450" class="form-control" TextMode="SingleLine" onkeydown="return disableEnterKey(event);" />
                                    <asp:Label ID="lblbarcodeerr" runat="server" CssClass="error-message" Text="" />
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblautoname" runat="server" Text="System Genrated Product Name" CssClass="form-label" />
                                    <asp:TextBox ID="txtautoname" runat="server" PlaceHolder="System Generated Product Name"
                                        CssClass="form-control" Width="450" Enabled="false" />
                                </div>
                            </div>
                        </div>

                        <div class="mt-1" align="Left">
                            <asp:Button ID="btnbrcode" runat="server" Text="Barcode"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnbrcode_Click"/>
                        </div>

                        <div class="mt-1" align="Left">
                            <asp:Button ID="btnSave" runat="server" Text="Save"
                                CssClass="btn btn-primary" BackColor="Black" ValidationGroup="VgAddProdForm"
                                OnClientClick="validateBeforeSubmit(event)" OnClick="btnSave_Click" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                            &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large"
                                Visible="false" />

                        </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>


    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlbrand.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlcategory.ClientID %>").select2({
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
