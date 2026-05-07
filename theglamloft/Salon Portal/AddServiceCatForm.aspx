<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddServiceCatForm.aspx.cs" Inherits="Salon_Portal.AddServiceCatForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Service Category"></asp:Label></h1>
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

                    <div class="form-group">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <div align="Right">
                                    <asp:Button ID="btnList" runat="server" Text="Back To List"
                                        CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <%-- SCat stands for ServiceCategory --%>
                    <div class="form-group mt-0">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSCM" runat="server" CssClass="text-danger" AssociatedControlID="txtSCatName" Text="*" Font-Bold="true" />
                                <asp:Label ID="lblSCatName" runat="server" Text="Service Category Name" CssClass="form-label" />
                                <asp:TextBox ID="txtSCatName" runat="server" PlaceHolder="Service Category Name"
                                    CssClass="form-control" Width="450" MaxLength="50" />
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtSCatName" CssClass="error-message" ErrorMessage="Please Enter Name" ValidationGroup="VgAddSCatForm" EnableClientScript="False" />
                                <asp:CustomValidator ID="dtValidatorSCatName" runat="server" CssClass="error-message" ErrorMessage="Service Category Name Already Exist" OnServerValidate="dtValidatorSCatName_ServerValidate" ValidationGroup="VgAddSCatForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblSCDM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="txtSCatDesc" Text="*" />
                                <asp:Label ID="lblSCatDesc" runat="server" Text="Service Category Description" CssClass="form-label" />
                                <asp:TextBox ID="txtSCatDesc" runat="server" PlaceHolder="Service Category Description"
                                    CssClass="form-control" Width="450" MaxLength="50" />
                                <asp:RequiredFieldValidator ID="rfvSCatDesc" runat="server" ControlToValidate="txtSCatDesc" CssClass="error-message" ErrorMessage="Please Enter Description" ValidationGroup="VgAddSCatForm" EnableClientScript="False" />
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

                    <div align="Left">
                        <asp:Button ID="btnSave" runat="server" Text="Save"
                            CssClass="btn btn-primary" BackColor="Black" ValidationGroup="VgAddSCatForm" OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear"
                            CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                        &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" Visible="false" />
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnImageUpload" />
                </Triggers>
            </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
