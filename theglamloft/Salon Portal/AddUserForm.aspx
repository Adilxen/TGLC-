<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddUserForm.aspx.cs"
    Inherits="Salon_Portal.AddUserForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlBranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">

    <div class="container-fluid px-4">
        <div class="sticky-heading">
        <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add User"></asp:Label></h1>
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
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblBrandId" runat="server" Text="" CssClass="form-label" visible="false"/>--%>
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
                        <asp:Label ID="lblUM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true"/>
                        <asp:Label ID="lblUser" runat="server" Text="User Name" CssClass="form-label" />
                        <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" Width="450"
                            PlaceHolder="User Name" MaxLength="50"/>
                        <asp:Label ID="lblUserNameMessage" runat="server" CssClass="error-message"
                            Visible="false" />
                    </div>

                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true"/>
                        <asp:Label ID="lblEmail" runat="server" Text="Email" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Width="450" PlaceHolder="Email"  MaxLength="50"/>
                        <asp:Label ID="lblEmailMessage" runat="server" CssClass="error-message"  Visible="false" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblPM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true"/>
                        <asp:Label ID="lblPhoneNo" runat="server" Text="Phone No" CssClass="form-label" />
                        <asp:TextBox ID="txtPhoneNo" runat="server" CssClass="form-control" Width="450" PlaceHolder="Phone No" MaxLength="13"/>
                        <asp:Label ID="lblPhoneNoMessage" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblPassM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true"/>
                        <asp:Label ID="lblPassword" runat="server" Text="Password" CssClass="form-label" />
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" Width="450"
                            PlaceHolder="Password" MaxLength="50"/>
                        <div Style="width:450px">
                        <asp:Label ID="lblPasswordMessage" runat="server" CssClass="error-message" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="form-group mt-4">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true"/>
                        <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                        <div><asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control" Width="450" Enabled="false"/></div>
                        <div><asp:Label ID="lblBranchMessage" runat="server" CssClass="error-message" Visible="false" /></div>
                    </div>
                </div>
            </div>

            <div class="mt-4">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Clear" CssClass="btn btn-primary"
                    BackColor="Black" OnClick="btnReset_Click"/>
                <asp:Label ID="lblmsg" runat="server" Text="" Font-Bold="true" />
            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlBranch.ClientID %>").select2({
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

