<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddVendorForm.aspx.cs" Inherits="Salon_Portal.AddVendorForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
     <div class="container-fluid px-4">
         <div class="sticky-heading">
             <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Vendor"></asp:Label></h1>
             <hr />
         </div>

        <form runat="server">
            <asp:ScriptManager ID="main_scriptmanager1" runat="server"></asp:ScriptManager>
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
            <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>

            <div class="form-group">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVenCode" runat="server" Text="Vendor Code" CssClass="form-label" />
                        <asp:TextBox ID="txtVenCode" runat="server" PlaceHolder="Vendor Code"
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
                        <asp:Label ID="lbl2" runat="server" CssClass="text-danger" AssociatedControlID="txtVenName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblVenName" runat="server" Text="Vendor Name" CssClass="form-label" />
                        <asp:TextBox ID="txtVenName" runat="server" PlaceHolder="Vendor Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtVenName" CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddVenForm" EnableClientScript="False" />
                        <asp:CustomValidator ID="dtValidatorVName" runat="server" CssClass="error-message" ErrorMessage="Vendor Name Already Exist" OnServerValidate="dtValidatorVName_ServerValidate" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVenNTN" runat="server" Text="Vendor NTN" CssClass="form-label" />
                        <asp:TextBox ID="txtVenNTN" runat="server" PlaceHolder="Vendor NTN"
                            CssClass="form-control" Width="450" MaxLength="9" />                        
                        <asp:CustomValidator ID="dtValidatorVNTN" runat="server" CssClass="error-message" ErrorMessage="NTN Already Exist" OnServerValidate="dtValidatorVNTN_ServerValidate" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVMM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtVenMobNo" Text="*" />
                        <asp:Label ID="LblVenMob" runat="server" Text="Mobile Number" CssClass="form-label" />
                        <asp:TextBox ID="txtVenMobNo" runat="server" PlaceHolder="Mobile Number"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                       <%-- <asp:RequiredFieldValidator ID="rfvMob" runat="server" ControlToValidate="txtVenMobNo" CssClass="error-message" ErrorMessage="Please Enter Mobile No" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="Dynamic" />--%>
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid Mobile No Starting with +92" EnableClientScript="False" ValidationGroup="VgAddVenForm" ValidationExpression="^(\+92)(3[0-9]{2})([0-9]{7})$" ControlToValidate="txtVenMobNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorMob" runat="server" CssClass="error-message" ErrorMessage="Mobile No Already Exist" OnServerValidate="dtValidatorMob_ServerValidate" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEAM" runat="server" CssClass="text-danger" AssociatedControlID="txtVenAddress" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblVenAddress" runat="server" Text="Vendor Address" CssClass="form-label" />
                        <asp:TextBox ID="txtVenAddress" runat="server" PlaceHolder="Vendor Postal Address"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtVenAddress" CssClass="error-message" ErrorMessage="Please Enter Postal Address" ValidationGroup="VgAddVenForm" EnableClientScript="False" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVRNM" runat="server" CssClass="text-danger" AssociatedControlID="txtVenRepName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblVenRepName" runat="server" Text="Vendor Representative Name" CssClass="form-label" />
                        <asp:TextBox ID="txtVenRepName" runat="server" PlaceHolder="Vendor Representative Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <%--<asp:RequiredFieldValidator ID="rfvRepName" runat="server" ControlToValidate="txtVenRepName" CssClass="error-message" ErrorMessage="Please Enter Representative Name" ValidationGroup="VgAddVenForm" EnableClientScript="False" />--%>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblVRMM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtVenRepMobNo" Text="*" />
                        <asp:Label ID="lblVRepMob" runat="server" Text="Representative Mobile Number" CssClass="form-label" />
                        <asp:TextBox ID="txtVenRepMobNo" runat="server" PlaceHolder="Representative Mobile Number"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="13" TextMode="SingleLine" />
                        <%--<asp:RequiredFieldValidator ID="rfvRMob" runat="server" ControlToValidate="txtVenRepMobNo" CssClass="error-message" ErrorMessage="Please Enter Representative Mobile No" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="Dynamic" />--%>
                        <asp:RegularExpressionValidator ID="revRMob" runat="server" CssClass="error-message" ErrorMessage="Please Enter Valid Mobile No Starting with +92" EnableClientScript="False" ValidationGroup="VgAddVenForm" ValidationExpression="^(\+92)(3[0-9]{2})([0-9]{7})$" ControlToValidate="txtVenRepMobNo" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:CustomValidator ID="dtValidatorRepMob" runat="server" CssClass="error-message" ErrorMessage="Mobile No Already Exist" OnServerValidate="dtValidatorRepMob_ServerValidate" ValidationGroup="VgAddVenForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblAccountNo" runat="server" Text="Account No" CssClass="form-group"/>
                        <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control" Width="450" Enabled="false"/>
                    </div>
                </div>
            </div>
            <div align="Left">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" ValidationGroup="VgAddVenForm" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                    CssClass="btn btn-primary" BackColor="Black" />
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />

            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
