<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="PassCodeUpload.aspx.cs" Inherits="Salon_Portal.PassCodeUpload" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>


<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Upload Passcode"></asp:Label></h1>
            <hr />
            <form runat="server">
                <div class="mt-3">
                    <asp:FileUpload ID="fupExcel" runat="server" Text="Select Excel File" title="Allowed File Types: XLS, XLSX" />
                    <asp:Button ID="btnUploadPassCode" Text="Upload" runat="server" OnClick="btnUploadPassCode_Click" />
                    <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                    <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                    <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />
                </div>
            </form>
        </div>
    </div>
</asp:Content>


