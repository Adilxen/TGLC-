<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddSubsidiaryForm.aspx.cs"
    Inherits="Salon_Portal.AddSubsidiaryForm" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= drpControl.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Subsidiary Account"></asp:Label></h1>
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
                        <asp:Label ID="lblRA" runat="server" Text="*" CssClass="text-danger" />
                        <asp:Label ID="lblTitile" runat="server" CssClass="form-label" Text="Account Title" />
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" Width="450" PlaceHolder="Account Title" MaxLength="50"/>
                        <asp:Label ID="lblTitleMessage" runat="server" CssClass="error-message" Visible="false" />
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblRC" runat="server" Text="*" CssClass="text-danger" />
                        <asp:Label ID="lblControl" runat="server" CssClass="form-label" Text="Control Account" />
                        <div><asp:DropDownList ID="drpControl" runat="server" CssClass="form-control" Width="450" /></div>
                        <div><asp:Label ID="lblControlMessage" runat="server" CssClass="error-message" Visible="false" /></div>
                    </div>
                </div>
            </div>
            <div class="form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblAccountNo" runat="server" CssClass="form-label" Text="Account No" />
                        <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control" Text="Account No"
                            Width="450" Enabled="false" />
                    </div>
                </div>
            </div>
            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click"/>
                <asp:Button ID="btnReset" runat="server" Text="Clear" CssClass="btn btn-primary" BackColor="Black" OnClick="btnReset_Click"/>
                <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= drpControl.ClientID %>").select2({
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


