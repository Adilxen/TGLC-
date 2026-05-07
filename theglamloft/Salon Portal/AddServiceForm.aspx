<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddServiceForm.aspx.cs" Inherits="Salon_Portal.AddServiceForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>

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
            $("#<%= ddlgender.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>

    <%--<script>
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

                // Insert the period (dot) after 6 digits
                if (currentValue.indexOf('.') === -1 && currentValue.length >= 6 && keyCode !== 8 && keyCode !== 46) {
                    var dotIndex = 6;
                    if (cursorPosition <= dotIndex) {
                        dotIndex++;
                    }
                    priceTextBox.value = currentValue.slice(0, dotIndex) + '.' + currentValue.slice(dotIndex);

                    // Adjust the cursor position after inserting the dot
                    priceTextBox.setSelectionRange(dotIndex + 1, dotIndex + 1);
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
    </script>--%>

    <script>
        //This Script is Approved for Price MASKED EDITOR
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
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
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
                <div class="container-fluid px-4">
                    <div class="sticky-heading">
                        <h1 class="mt-1">
                            <asp:Label runat="server" ID="lblheading" Text="Add Service"></asp:Label></h1>
                        <hr />
                    </div>
                    <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblServCode" runat="server" Text="Service Code" CssClass="form-label" />
                                <asp:TextBox ID="txtServCode" runat="server" PlaceHolder="Service Code"
                                    CssClass="form-control" Width="140" class="form-control"
                                    onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);" MaxLength="4" Enabled="false" />
                                <asp:Label ID="lbl1" runat="server" Text="" Font-Bold="true" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <div align="Right">
                                    <asp:Button ID="btnList" runat="server" Text="Back To List"
                                        CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-0">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSM" runat="server" CssClass="text-danger" AssociatedControlID="txtServName" Text="*" Font-Bold="true" />
                                <asp:Label ID="lblServName" runat="server" Text="Service Name" CssClass="form-label" />
                                <asp:TextBox ID="txtServName" runat="server" PlaceHolder="Service Name"
                                    CssClass="form-control" Width="450" MaxLength="50" />
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtServName" CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                                <asp:CustomValidator ID="dtValidatorServName" runat="server" CssClass="error-message" ErrorMessage="Service Name Already Exist" OnServerValidate="dtValidatorServName_ServerValidate" ValidationGroup="VgAddServForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtServDesc" Text="*" />
                                <asp:Label ID="lblServDesc" runat="server" Text="Service Description" CssClass="form-label" />
                                <asp:TextBox ID="txtServDesc" runat="server" PlaceHolder="Service Description"
                                    CssClass="form-control" Width="450" MaxLength="280" />
                                <asp:RequiredFieldValidator ID="rfvServDesc" runat="server" ControlToValidate="txtServDesc" CssClass="error-message" ErrorMessage="Please Enter Description" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-0">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtPrice" Text="*" />
                                <asp:Label ID="price" runat="server" Text="Price" CssClass="form-label" />
                                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" MaxLength="9" PlaceHolder="Price" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" CssClass="error-message" ErrorMessage="Please Enter Price" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblCM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlcategory" Text="*" />
                                <asp:Label ID="lblCategory" runat="server" Text="Category" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlcategory" runat="server" PlaceHolder="Category"
                                        CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:CompareValidator ID="cvCategory" runat="server" ControlToValidate="ddlcategory" Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Category" ValidationGroup="VgAddServForm" CssClass="error-message" EnableClientScript="False" />
                                </div>
                                <asp:Label ID="lblCategoryErr" runat="server" CssClass="error-message" AssociatedControlID="ddlcategory" Text="" />
                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-0">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblGM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlgender" Text="*" />
                                <asp:Label ID="lblGender" runat="server" Text="Service For" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlgender" runat="server" PlaceHolder="Service For"
                                        CssClass="form-control" Width="450" class="form-control">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:CompareValidator ID="cvGender" runat="server" ControlToValidate="ddlgender" Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Gender" ValidationGroup="VgAddServForm" CssClass="error-message" EnableClientScript="False" />
                                </div>
                                <asp:Label ID="lblGenderErr" runat="server" CssClass="text-danger" AssociatedControlID="ddlgender" Text="" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPO" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtPoint" Text="*" />
                                <asp:Label ID="lblPoints" runat="server" Text="Points" CssClass="form-label" />
                                <asp:TextBox ID="txtPoint" runat="server" CssClass="form-control" MaxLength="3" PlaceHolder="Points" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPoint" runat="server" ControlToValidate="txtPoint" CssClass="error-message" ErrorMessage="Please Enter Point" ValidationGroup="VgAddServForm" EnableClientScript="False" />

                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-0">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSP" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtServicePoints" Text="*" />
                                <asp:Label ID="lblSpoints" runat="server" Text="ServicePoints" CssClass="form-label" />
                                <asp:TextBox ID="txtServicePoints" runat="server" CssClass="form-control" MaxLength="4" PlaceHolder="ServicePoints" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvServicePoints" runat="server" ControlToValidate="txtServicePoints" CssClass="error-message" ErrorMessage="Please Enter ServicePoints" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblma" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtMinAmount" Text="*" />
                                <asp:Label ID="lblminamt" runat="server" Text="Min Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtMinAmount" runat="server" CssClass="form-control" MaxLength="4" PlaceHolder="Min Amount" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvminamt" runat="server" ControlToValidate="txtMinAmount" CssClass="error-message" ErrorMessage="Please Enter Min Amount" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                            </div>
                        </div>
                        <div class="form-group mt-0">
                            <div class="row">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblDisAmt" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtDisAmt" Text="*" />
                                    <asp:Label ID="lblDiscountAmount" runat="server" Text="Discounted Amount" CssClass="form-label" />
                                    <asp:TextBox ID="txtDisAmt" runat="server" CssClass="form-control" MaxLength="4" PlaceHolder="Discounted Amount" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                    </asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDiscountAmount" runat="server" ControlToValidate="txtDisAmt" CssClass="error-message" ErrorMessage="Please Enter Discount Amount" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <%--                                    <asp:FileUpload ID="fupImage" runat="server" Text="Choose Image" title="Allowed File Types: JPEG, PNG, JPG, IMG, DOC, DOCX, PDF" />
                                    <asp:Button ID="btnImageUpload" Text="Upload" runat="server" OnClick="btnImageUpload_Click" />
                                    <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                                    <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                                    <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />--%>
                                    <asp:Label ID="lblAppPr" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtappprice" Text="*" />
                                    <asp:Label ID="lblappprice" runat="server" Text="App Price" CssClass="form-label" />
                                    <asp:TextBox ID="txtappprice" runat="server" CssClass="form-control" MaxLength="4" PlaceHolder="App Price" server="" TextMode="SingleLine" Width="450" onkeypress="return validatePrice(event);">
                                    </asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvAppPrice" runat="server" ControlToValidate="txtappprice" CssClass="error-message" ErrorMessage="Please Enter App Price" ValidationGroup="VgAddServForm" EnableClientScript="False" />
                                </div>
                            </div>
                        </div>
                        <div class="form-group mt-0">
                            <div class="row">
                                <div class="col-sm-6 col-md-6">
                                    <asp:FileUpload ID="fupImage" runat="server" Text="Choose Image" title="Allowed File Types: JPEG, PNG, JPG, IMG, DOC, DOCX, PDF" />
                                    <asp:Button ID="btnImageUpload" Text="Upload" runat="server" OnClick="btnImageUpload_Click" />
                                    <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                                    <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                                    <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />
                                </div>
                            </div>
                        </div>
                    </div>


                    <div align="Left">
                        <asp:Button ID="btnSave" runat="server" Text="Save"
                            CssClass="btn btn-primary" BackColor="Black" ValidationGroup="VgAddServForm" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear"
                            CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                        &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />
                    </div>

                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnImageUpload" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlcategory.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlgender.ClientID %>").select2({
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
