<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddBrandForm.aspx.cs" Inherits="Salon_Portal.AddBrandForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">

    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Brand"></asp:Label></h1>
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
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
            <%--<div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" />
            </div>--%>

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
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblBM" runat="server" CssClass="text-danger" AssociatedControlID="txtBrandName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblBrandName" runat="server" Text="Brand Name" CssClass="form-label" />
                        <asp:TextBox ID="txtBrandName" runat="server" PlaceHolder="Brand Name"
                            CssClass="form-control" Width="450" class="form-control" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtBrandName" ForeColor="Red" ErrorMessage="Please Enter Brand Name" ValidationGroup="VgAddBrandForm" EnableClientScript="False" />
                        <asp:CustomValidator ID="dtValidatorBName" runat="server" CssClass="error-message" ErrorMessage="Brand Name Already Exist" OnServerValidate="dtValidatorBName_ServerValidate" ValidationGroup="VgAddBrandForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                    </div>
                </div>
            </div>
            <div align="Left">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" ValidationGroup="VgAddBrandForm" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                    CssClass="btn btn-primary" BackColor="Black" />
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />

            </div>
                     </ContentTemplate>
                </asp:UpdatePanel>
        </form>
        </div>
</asp:Content>