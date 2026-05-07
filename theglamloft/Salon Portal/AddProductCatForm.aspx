<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddProductCatForm.aspx.cs" Inherits="Salon_Portal.AddProductCatForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Product Category"></asp:Label></h1>
        <hr />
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
            <div class="form-group">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblPCatCode" runat="server" Text="Category Code" CssClass="form-label" />
                        <asp:TextBox ID="txtPCatCode" runat="server" PlaceHolder="Category Code"
                            CssClass="form-control" Width="140"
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
            <%-- PCat stands for ProductCategory --%>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSCM" runat="server" CssClass="text-danger" AssociatedControlID="txtPCatName" Text="*" Font-Bold="true" />
                        <asp:Label ID="lblPCatName" runat="server" Text="Product Category Name" CssClass="form-label" />
                        <asp:TextBox ID="txtPCatName" runat="server" PlaceHolder="Product Category Name"
                            CssClass="form-control" Width="450" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtPCatName" CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddPCatForm" EnableClientScript="False" />
                        <asp:CustomValidator ID="dtValidatorPCatName" runat="server" CssClass="error-message" ErrorMessage="Product Category Name Already Exist" OnServerValidate="dtValidatorPCatName_ServerValidate" ValidationGroup="VgAddPCatForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSCDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtPCatDesc" Text="*" />
                        <asp:Label ID="lblPCatDesc" runat="server" Text="Product Category Description" CssClass="form-label" />
                        <asp:TextBox ID="txtPCatDesc" runat="server" PlaceHolder="Product Category Description"
                            CssClass="form-control" Width="450" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvPCatDesc" runat="server" ControlToValidate="txtPCatDesc" CssClass="error-message" ErrorMessage="Please Enter Description" ValidationGroup="VgAddPCatForm" EnableClientScript="False" />
                    </div>
                </div>
            </div>

            <div align="Left">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn btn-primary" BackColor="Black" ValidationGroup="VgAddPCatForm" OnClick="btnSave_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />
            </div>
                         </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
