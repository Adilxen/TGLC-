<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddEmployeeForm.aspx.cs"
    Inherits="Salon_Portal.AddEmployeeForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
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
                $("#<%= ddlvaccination.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $("#<%= ddlEmployeeType.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $("#<%= ddlAvail.ClientID %>").select2({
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
                $("#<%= ddlBen.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $("#<%= ddlBenefitType.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
        </script>
    <script>
        <%--This Script is Approved for Price MASKED EDITOR--%>
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtSal.ClientID %>');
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

    <script>
        var objectx = { status: false, ele: null };
        function validateDate(btn) {
            var selectedDate = new Date(document.getElementById('<%= dtCNICexpiry.ClientID %>').value);
            var currentDate = new Date();
            if (selectedDate <= currentDate) {
                if (objectx.status) { return true }
                {
                    swal({
                        text: "Your CNIC has Expired. Kindly renew your CNIC",
                        icon: "info",
                        button: true,
                        dangerMode: true,
                    })
                        .then((willDelete) => {

                            console.log(willDelete, "if user clicked yes;")
                            objectx.status = true
                            btn.click();
                        });
                    return false;
                }
                //alert('Your CNIC has Expired. Kindly renew your CNIC');
                return true;
            }
            return true; // Allow form submission
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <%-- This Code is used to Display Preview of uploaded image (Start here)--%>
    <%--<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script type="text/javascript">
    function previewImage(input) {
        if (input.files && input.files[0]) {
            var reader = new FileReader();
            reader.onload = function (e) {
                $('#imgPreview').attr('src', e.target.result);
                $('#imgPreview').show();
            }
            reader.readAsDataURL(input.files[0]);
        }
    }
    </script>--%>
    <%-- This Code is used to Display Preview of uploaded image (End here) --%>


    


    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Employee"></asp:Label></h1>
            <hr />
        </div>
        <form runat="server">
            <asp:ScriptManager ID="main_scriptmanager1" runat="server"></asp:ScriptManager>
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
            <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>

            <div class="form-group">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEmpCode" runat="server" Text="Employee Code" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpCode" runat="server" PlaceHolder="Employee Code"
                            CssClass="form-control" Width="140" class="form-control"
                            onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);" MaxLength="4"
                            Enabled="false" />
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
                        <asp:Label ID="lbl2" runat="server" CssClass="text-danger" AssociatedControlID="txtEmpName"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblEmpName" runat="server" Text="Employee Name" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpName" runat="server" PlaceHolder="Employee Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtEmpName"
                            CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lbl3" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtEmpLaName"
                            Text="*" />
                        <asp:Label ID="lblEmpLaName" runat="server" Text="Employee Last Name" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpLaName" runat="server" PlaceHolder="Employee Last Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvEmpLName" runat="server" ControlToValidate="txtEmpLaName"
                            CssClass="error-message" ErrorMessage="Please Enter Last Name" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblFNM" runat="server" CssClass="text-danger" AssociatedControlID="txtEmpFName"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblEmpFName" runat="server" Text="Employee Father Name" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpFName" runat="server" PlaceHolder="Employee Father Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvFName" runat="server" ControlToValidate="txtEmpFName"
                            CssClass="error-message" ErrorMessage="Please Enter Father Name" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblEEM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtEmpEmail" Text="*" />--%>
                        <asp:Label ID="lblEmpEmail" runat="server" Text="Employee Email" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpEmail" runat="server" PlaceHolder="Employee Email"
                            CssClass="form-control" Width="450" MaxLength="50" TextMode="Email" />
                        <%--<asp:RequiredFieldValidator ID="rfvEmpEmail" runat="server" ControlToValidate="txtEmpEmail" ForeColor="Red" ErrorMessage="Please Enter Email" ValidationGroup="VgAddEmpForm" EnableClientScript="False" />--%>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid Email"
                            EnableClientScript="False" ValidationGroup="VgAddEmpForm" ValidationExpression="^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$"
                            ControlToValidate="txtEmpEmail" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
            </div>

            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lbl5" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtCNICNo"
                            Text="*" />
                        <asp:Label ID="lblCNICNo" runat="server" Text="CNIC Number" CssClass="form-label" />
                        <asp:TextBox ID="txtCNICNo" runat="server" PlaceHolder="xxxxxxxxxxxxx"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                        <asp:RequiredFieldValidator ID="rfvCnic" runat="server" ControlToValidate="txtCNICNo"
                            CssClass="error-message" ErrorMessage="Please Enter CNIC No without Dashes" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revCnic" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid CNIC No"
                            EnableClientScript="False" ValidationGroup="VgAddEmpForm" ValidationExpression="^\d{13}$"
                            ControlToValidate="txtCNICNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorCNIC" runat="server" CssClass="error-message" ErrorMessage="CNIC Already Exist"
                            OnServerValidate="dtValidatorCNIC_ServerValidate" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblcnicExM" runat="server" Font-Bold="true" CssClass="text-danger"
                            AssociatedControlID="dtCNICexpiry" Text="*" />
                        <asp:Label ID="lblcnicExp" runat="server" Text="CNIC Expiry Date" CssClass="form-label" />
                        <asp:TextBox ID="dtCNICexpiry" runat="server" type="Date" PlaceHolder="CNIC Expiry Date"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" />
                        <asp:RequiredFieldValidator ID="rfvCNICexp" runat="server" ControlToValidate="dtCNICexpiry"
                            CssClass="error-message" ErrorMessage="Please Select a Date" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="Label2" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtMobNo"
                            Text="*" />
                        <asp:Label ID="LblMob" runat="server" Text="Mobile Number" CssClass="form-label" />
                        <asp:TextBox ID="txtMobNo" runat="server" PlaceHolder="Mobile Number"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                        <asp:RequiredFieldValidator ID="rfvMob" runat="server" ControlToValidate="txtMobNo"
                            CssClass="error-message" ErrorMessage="Please Enter Mobile No" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid Mobile No Starting with +92"
                            EnableClientScript="False" ValidationGroup="VgAddEmpForm" ValidationExpression="^(\+92)(3[0-9]{2})([0-9]{7})$"
                            ControlToValidate="txtMobNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorMob" runat="server" CssClass="error-message" ErrorMessage="Mobile No Already Exist"
                            OnServerValidate="dtValidatorMob_ServerValidate" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEAM" runat="server" CssClass="text-danger" AssociatedControlID="txtEmpAddress"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblEmpAddress" runat="server" Text="Employee Address" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpAddress" runat="server" PlaceHolder="Employee Postal Address"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmpAddress"
                            CssClass="error-message" ErrorMessage="Please Enter Postal Address" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>

                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblZCM" runat="server" CssClass="text-danger" AssociatedControlID="txtEmpZipCode"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblZipCode" runat="server" Text="Employee's Zip Code" CssClass="form-label" />
                        <asp:TextBox ID="txtEmpZipCode" runat="server" PlaceHolder="Employee's Zip Code"
                            onkeypress="return(!(event.keyCode>=58) && event.keyCode != 32 && !(event.keyCode<=47));"
                            CssClass="form-control" Width="450" MaxLength="5" />
                        <asp:RequiredFieldValidator ID="rfvZipCode" runat="server" ControlToValidate="txtEmpZipCode"
                            CssClass="error-message" ErrorMessage="Please Enter Zip Code" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lbl4" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlcategory"
                            Text="*" />
                        <asp:Label ID="roleLabel" runat="server" Text="Employee Designation" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlcategory" runat="server" PlaceHolder="Designation"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvRole" runat="server" ControlToValidate="ddlcategory"
                            Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Designation"
                            ValidationGroup="VgAddEmpForm" CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="lblRoleErr" runat="server" CssClass="error-message" AssociatedControlID="ddlcategory"
                            Text="" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlvaccination"
                            Text="*" />
                        <asp:Label ID="lblVaccine" runat="server" Text="Vaccination" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlvaccination" runat="server" PlaceHolder="Vaccination"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvVaccination" runat="server" ControlToValidate="ddlvaccination"
                            Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select an Option"
                            ValidationGroup="VgAddEmpForm" CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="Label4" runat="server" CssClass="error-message" AssociatedControlID="ddlvaccination"
                            Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblCM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtCertification" Text="*" />--%>
                        <asp:Label ID="lblCertification" runat="server" Text="Certifications" CssClass="form-label" />
                        <asp:TextBox ID="txtCertification" runat="server" PlaceHolder="Certification"
                            CssClass="form-control" Width="450" MaxLength="50" />
                        <%--<asp:RequiredFieldValidator ID="rfvCertification" runat="server" ControlToValidate="txtCertification" ForeColor="Red" ErrorMessage="Please Enter Certificate Name" ValidationGroup="VgAddEmpForm" EnableClientScript="False" />--%>
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblSM" runat="server" CssClass="text-danger" AssociatedControlID="txtSkills" Text="*" Font-Bold="true" />--%>
                        <asp:Label ID="lblSkills" runat="server" Text="Skills" CssClass="form-label" />
                        <asp:TextBox ID="txtSkills" runat="server" PlaceHolder="Skill"
                            CssClass="form-control" Width="450" MaxLength="50" />
                        <%--<asp:RequiredFieldValidator ID="rfvSkills" runat="server" ControlToValidate="txtSkills" ForeColor="Red" ErrorMessage="Please Enter Skills" ValidationGroup="VgAddEmpForm" EnableClientScript="False" />--%>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblYOEM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtYOE"
                            Text="*" />
                        <asp:Label ID="lblYOE" runat="server" Text="Years of Experience" CssClass="form-label" />
                        <asp:TextBox ID="txtYOE" runat="server" PlaceHolder="Years Of Experience"
                            CssClass="form-control" Width="450" class="form-control" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                            MaxLength="2" TextMode="SingleLine" />
                        <asp:RequiredFieldValidator ID="rfvYOE" runat="server" ControlToValidate="txtYOE"
                            CssClass="error-message" ErrorMessage="Please Enter Years of Experience" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>

                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                   
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblETM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblEmptype" runat="server" Text="Employee Type" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlEmployeeType" runat="server" PlaceHolder="Employee Type" 
                            CssClass="form-control" Width="450" AutoPostBack="true" OnSelectedIndexChanged="ddlEmployeeType_SelectedIndexChanged">
                            <asp:ListItem Text="Please Select Type" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvEmployeeType" runat="server" ControlToValidate="ddlEmployeeType"
                            Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select Type"
                            ValidationGroup="VgAddEmpForm" CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="lblEmpTypeMsg" runat="server" CssClass="error-message" AssociatedControlID="ddlEmployeeType" />                        
                    </div>


                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lbl7" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtSal"
                            Text="*" />
                        <asp:Label ID="salary" runat="server" Text="Salary" CssClass="form-label" />
                        <asp:TextBox ID="txtSal" runat="server" PlaceHolder="Salary" CssClass="form-control" Enabled="false" Text="0"
                            Width="450" class="form-control" MaxLength="10" TextMode="SingleLine" onkeypress="return validatePrice(event);" />
                        <asp:RequiredFieldValidator ID="rfvSal" runat="server" ControlToValidate="txtSal"
                            CssClass="error-message" ErrorMessage="Please Enter Salary" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                         <asp:Label ID="lblsalaryMsg" runat="server" CssClass="error-message" />
                    </div>
                    <%--onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"--%>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                     <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lbl6" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="dtJoinDate"
                            Text="*" />
                        <asp:Label ID="JoinDate" runat="server" Text="Joining Date" CssClass="form-label" />
                        <asp:TextBox ID="dtJoinDate" runat="server" type="Date" PlaceHolder="Joining Date"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" />
                        <asp:RequiredFieldValidator ID="rfvJoinDate" runat="server" ControlToValidate="dtJoinDate"
                            CssClass="error-message" ErrorMessage="Please Select a Date" ValidationGroup="VgAddEmpForm"
                            EnableClientScript="False" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblAM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlAvail"
                            Text="*" />
                        <asp:Label ID="lblAvail" runat="server" Text="Availability" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlAvail" runat="server" PlaceHolder="Availability"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvAvail" runat="server" ControlToValidate="ddlAvail" Operator="NotEqual"
                            Type="Integer" ValueToCompare="0" ErrorMessage="Please Select Availability" ValidationGroup="VgAddEmpForm"
                            CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="lblAvailErr" runat="server" CssClass="error-message" AssociatedControlID="ddlAvail"
                            Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBrMan" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlbranch"
                            Text="*" />
                        <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvBranch" runat="server" ControlToValidate="ddlbranch"
                            Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Branch"
                            ValidationGroup="VgAddEmpForm" CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" AssociatedControlID="ddlbranch"
                            Text="" />
                    </div>

                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="Benefits" runat="server" Text="Benefits" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlBen" runat="server" PlaceHolder="Benefits"
                            CssClass="form-control" Width="450" class="form-control" OnSelectedIndexChanged="ddlBen_SelectedIndexChanged"
                            AutoPostBack="true">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:Label ID="lblBenErr" runat="server" CssClass="error-message" AssociatedControlID="ddlBen"
                            Text="" /></div>
                        
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBenType" runat="server" CssClass="form-label" Text="Benefit Type" />
                        <div><asp:DropDownList ID="ddlBenefitType" runat="server" CssClass="form-control" Width="450"
                            Enabled="false" /></div>
                        <div><asp:Label ID="lblBenTypeErr" runat="server" CssClass="error-message" /></div>
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBenPercent" runat="server" Text="Benefit Percentage" CssClass="form-label" />
                        <asp:TextBox ID="txtBenPer" runat="server" CssClass="form-control" Width="450" class="form-control" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                            MaxLength="2" TextMode="SingleLine" Enabled="false" />
                        <asp:Label ID="lblBenPercentErr" runat="server" CssClass="error-message" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="Label3" runat="server" Text="Amount" CssClass="form-label" />
                        <asp:TextBox ID="txtBenAmount" runat="server" CssClass="form-control" Width="450" class="form-control" onkeypress="if ((event.keyCode === 46) && (this.value.indexOf('.') !== -1)) return false; return(!(event.keyCode>=58) && event.keyCode != 32 && event.keyCode != 47 && !(event.keyCode<=45));"
                            MaxLength="6" TextMode="SingleLine" Enabled="false" />
                        <asp:Label ID="lblBenAmountErr" runat="server" CssClass="error-message" />
                    </div>
                </div>
            </div>
            <div class="mt-4" id="divAddbtn" runat="server" visible="false">
                <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Add" OnClick="btnAdd_Click" />

                <asp:Label ID="lblerror" runat="server" CssClass="error-message" Text="" />
                <asp:CustomValidator ID="dtValidatorEmpType" runat="server" CssClass="error-message" OnServerValidate="dtValidatorEmpType_ServerValidate" ValidationGroup="VgAddEmpForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
            </div>

            <div class="mt-4 gridview-scroll" id="divgrdBen" runat="server" visible="false">
                <asp:GridView ID="grdEmpBenefit" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                    CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowDeleting="grdEmpBenefit_RowDeleting">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblBenId" runat="server" Text='<%# Eval("BenefitId") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Benefit Name" DataField="Benefit_Name" />
                        <asp:BoundField HeaderText="Benefit Amount" DataField="Benefit_Amount" ItemStyle-HorizontalAlign="Right"
                            HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                        <asp:BoundField HeaderText="Benefit Percent" DataField="Benefit_Percent" ItemStyle-HorizontalAlign="Right"
                            HeaderStyle-CssClass="right-header"/>
                        <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Benefit?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div align="Left" class="mt-2">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" OnClientClick="return validateDate(this);"
                    ValidationGroup="VgAddEmpForm" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                    CssClass="btn btn-primary" BackColor="Black" />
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
            $("#<%= ddlcategory.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
            });
            $("#<%= ddlvaccination.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });            
            $("#<%= ddlEmployeeType.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
            });
            $("#<%= ddlAvail.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlBen.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlBenefitType.ClientID %>").select2({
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
