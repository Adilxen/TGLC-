<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddControlForm.aspx.cs"
    Inherits="Salon_Portal.AddControlForm" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= drpMaster.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Control Account"></asp:Label></h1>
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
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
            <div align="Right">
                <asp:Button ID="btnList" runat="server" Text="Back To List"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblCode" runat="server" Text="Account Code" CssClass="form-label" />
                        <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" Width="100" Enabled="false" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRT" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblTitle" runat="server" Text="Account Title" CssClass="form-label" />
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" Width="450" PlaceHolder="Account Title" MaxLength="50"/>
                        <asp:Label ID="lblTitleMessage" runat="server" CssClass="error-message" Visible="false"
                            Text="" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRM" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblMasterAccount" runat="server" Text="Master Account" CssClass="form-label" />
                        <div><asp:DropDownList ID="drpMaster" runat="server" CssClass="form-control" Width="450"/></div>
                        <div><asp:Label ID="lblMasterMessage" runat="server" CssClass="error-message" Visible="false"
                            Text="" /></div>
                    </div>
                </div>
            </div>
            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click"/>
                <asp:Button ID="btnReser" runat="server" Text="Clear" CssClass="btn btn-primary" BackColor="Black" OnClick="btnReser_Click"/>
                <asp:Label ID="lblmsg" runat="server" Font-Bold="true"/>
            </div>
                     </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
     <script type="text/javascript">
         // Define the function to initialize Select2
         function initializeSelect2() {
             $("#<%= drpMaster.ClientID %>").select2({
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
