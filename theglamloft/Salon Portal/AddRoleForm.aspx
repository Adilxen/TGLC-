<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddRoleForm.aspx.cs" Inherits="Salon_Portal.AddRoleForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Role"></asp:Label></h1>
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

            <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <%--<asp:Label ID="lblRoleId" runat="server" Text="" CssClass="form-label" visible="false"/>--%>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <div align="Right">
                            <asp:Button ID="btnList" runat="server" Text="Back To List"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRM" runat="server" CssClass="text-danger" AssociatedControlID="txtRoleName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblRoleName" runat="server" Text="Role Name" CssClass="form-label" />
                        <asp:TextBox ID="txtRoleName" runat="server" PlaceHolder="Role Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="30" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtRoleName" CssClass="error-message" ErrorMessage="Please Enter Role Name" ValidationGroup="VgAddRoleForm" EnableClientScript="False" />
                        <asp:CustomValidator ID="dtValidatorRName" runat="server" CssClass="error-message" ErrorMessage="Role Name Already Exist" OnServerValidate="dtValidatorRName_ServerValidate" ValidationGroup="VgAddRoleForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                    </div>
                </div>
            </div>
            <div align="Left">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" ValidationGroup="VgAddRoleForm" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                    CssClass="btn btn-primary" BackColor="Black" />
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />

            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
        </div>
</asp:Content>
