<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="MedicalForm.aspx.cs" Inherits="Salon_Portal.MedicalForm" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlemployee.ClientID %>").select2({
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Medical Report"></asp:Label></h1>
        </div>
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

            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEmployee" runat="server" Text="Employees" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlemployee" runat="server" CssClass="form-control" Width="450">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblbranch" runat="server" Text="Branch" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="450" Enabled="false">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="form-group mt-3">
                    <div class="row">
                        <div class="col-sm-6 col-md-6">
                            <asp:FileUpload ID="fupImage" runat="server" Text="Choose Image" title="Allowed File Types: JPEG, PNG, JPG, IMG, DOC, DOCX, PDF" />
                            <asp:Button ID="btnImageUpload" Text="Upload" runat="server" OnClick="btnImageUpload_Click" />
                            <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                            <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                            <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />
                        </div>
                        <div class="col-sm-6 col-md-6">
                            <asp:Label ID="lblexpiry" runat="server" Text="Expiry Date" CssClass="form-label" />
                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" Width="450"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div>
                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save" BackColor="Black" OnClick="btnSave_Click"/>
                    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                        BackColor="Black" OnClick="btnReset_Click"/>
                    <asp:Label ID="lblMsg" runat="server" Font-Bold="true" Text="" />
                    <asp:Label ID="lblerror" runat="server" CssClass="error-message" />
                </div>
            </div>
        </form>
    </div>
</asp:Content>
