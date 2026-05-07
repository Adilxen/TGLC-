<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddCustomerForm.aspx.cs" Inherits="Salon_Portal.AddCustomerForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">

    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Customer"></asp:Label></h1>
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

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCustCode" runat="server" Text="Customer Code" CssClass="form-label" />
                        <asp:TextBox ID="txtCustCode" runat="server" PlaceHolder="Customer Code"
                            CssClass="form-control" Width="140" class="form-control"
                            onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);" MaxLength="6" Enabled="false" />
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
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCNM" runat="server" CssClass="text-danger" AssociatedControlID="txtCustName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblCustName" runat="server" Text="Customer Name" CssClass="form-label" />
                        <asp:TextBox ID="txtCustName" runat="server" PlaceHolder="Customer Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtCustName" CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddCustForm" EnableClientScript="False" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblCNSWB" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtSOWO" Text="*" />--%>
                        <asp:Label ID="lblSW" runat="server" Text="S/o / D/o / W/o" CssClass="form-label" />
                        <asp:TextBox ID="txtSOWO" runat="server" PlaceHolder="S/o / D/o / W/o"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <%--<asp:RequiredFieldValidator ID="rfvSOWO" runat="server" ControlToValidate="txtSOWO" ForeColor="Red" ErrorMessage="Please Enter S/O / W/O" ValidationGroup="VgAddCustForm" EnableClientScript="False" />--%>
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblMM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtMobNo" Text="*" />
                        <asp:Label ID="LblMob" runat="server" Text="Mobile Number" CssClass="form-label" />
                        <asp:TextBox ID="txtMobNo" runat="server" PlaceHolder="Mobile Number" CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                        <asp:RequiredFieldValidator ID="rfvMob" runat="server" ControlToValidate="txtMobNo" CssClass="error-message" ErrorMessage="Please Enter Mobile No" ValidationGroup="VgAddCustForm" EnableClientScript="False" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid Mobile No Starting with +92" EnableClientScript="False" ValidationGroup="VgAddCustForm" ValidationExpression="^(\+92)(3[0-9]{2})([0-9]{7})$" ControlToValidate="txtMobNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorMob" runat="server" CssClass="error-message" ErrorMessage="Mobile No Already Exist" OnServerValidate="dtValidatorMob_ServerValidate" ValidationGroup="VgAddCustForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="dtRegDate" Text="*" />
                        <asp:Label ID="RegDate" runat="server" Text="Registration Date" CssClass="form-label" />
                        <asp:TextBox ID="dtRegDate" runat="server" type="Date" PlaceHolder="Registration Date"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" />
                        <asp:RequiredFieldValidator ID="rfvRegDate" runat="server" ControlToValidate="dtRegDate" CssClass="error-message" ErrorMessage="Please Select a Date" ValidationGroup="VgAddCustForm" EnableClientScript="False" />
                    </div>                   
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblCM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtCNICNo" Text="*" />--%>
                        <asp:Label ID="lblCNICNo" runat="server" Text="CNIC Number" CssClass="form-label" />
                        <asp:TextBox ID="txtCNICNo" runat="server" PlaceHolder="xxxxxxxxxxxxx"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                        <%--<asp:RequiredFieldValidator ID="rfvCnic" runat="server" ControlToValidate="txtCNICNo" ForeColor="Red" ErrorMessage="Please Enter CNIC No without Dashes" ValidationGroup="VgAddCustForm" EnableClientScript="False" Display="Dynamic" />--%>
                        <asp:RegularExpressionValidator ID="revCnic" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid CNIC No without Dashes" EnableClientScript="False" ValidationGroup="VgAddCustForm" ValidationExpression="^\d{13}$" ControlToValidate="txtCNICNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorCNIC" runat="server" CssClass="error-message" ErrorMessage="CNIC Already Exist" OnServerValidate="dtValidatorCNIC_ServerValidate" ValidationGroup="VgAddCustForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCategory" runat="server" Text="Customer Category" CssClass="form-label" />
                        <asp:DropDownList ID="ddlCustomerCategory" runat="server" CssClass="form-control" Width="450"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlCustomerCategory_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:Label ID="lblCategoryMsg" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-3">
                <div class="row">
                    <asp:Panel ID="pnlExecutiveAssign" runat="server" Visible="false">
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblExecutiveQr" runat="server" Text="Assign Executive QR" CssClass="form-label" /><br />
                            <asp:DropDownList ID="ddlExecutiveQr" runat="server" CssClass="form-control" Width="450">
                            </asp:DropDownList>
                            <asp:Label ID="lblExecutiveQrMsg" runat="server" CssClass="error-message" Visible="false" />
                        </div>
                    </asp:Panel>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBrMan" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlbranch" Text="*" />
                        <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                        <div><asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                            CssClass="form-control" Width="450" class="form-control">
                            <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        </asp:DropDownList></div>
                        <div><asp:CompareValidator ID="cvBranch" runat="server" ControlToValidate="ddlbranch" Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Branch" ValidationGroup="VgAddCustForm" CssClass="error-message" EnableClientScript="False" /></div>
                        <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" AssociatedControlID="ddlbranch" Text="" />
                    </div>
                </div>
            </div>
            
            <!-- Customer Source -->
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSourceMan" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblCustomerSource" runat="server" Text="Customer Source" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlCustomerSource" runat="server" CssClass="form-control" Width="450">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <asp:Label ID="lblCustomerSourceError" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                </div>
            </div>
            
            <%--<div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="dtRegDate" Text="*" />
                        <asp:Label ID="RegDate" runat="server" Text="Registration Date" CssClass="form-label" />
                        <asp:TextBox ID="dtRegDate" runat="server" type="Date" PlaceHolder="Registration Date"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" />
                        <asp:RequiredFieldValidator ID="rfvRegDate" runat="server" ControlToValidate="dtRegDate" ForeColor="Red" ErrorMessage="Please Select a Date" ValidationGroup="VgAddCustForm" EnableClientScript="False" />
                    </div>
                </div>
            </div>--%>
            <div align="Left">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" ValidationGroup="VgAddCustForm" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                    CssClass="btn btn-primary" BackColor="Black" />
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />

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

            var $qrDdl = $("#<%= ddlExecutiveQr.ClientID %>");
            if ($qrDdl.length && $qrDdl.is(":visible")) {
                $qrDdl.select2({
                    placeholder: "Search QR Code...",
                    allowClear: true,
                    width: '450px'
                });
            }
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
