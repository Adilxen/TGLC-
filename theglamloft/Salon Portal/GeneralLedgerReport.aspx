<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="GeneralLedgerReport.aspx.cs"
    Inherits="Salon_Portal.GeneralLedgerReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlAccountNo.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <form runat="server">
            <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1"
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
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblAccounttitle" runat="server" CssClass="form-label" Text="Account Title" />
                        <div><asp:DropDownList ID="ddlAccountNo" runat="server" CssClass="form-control" Width="450" /></div>
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblStartDate" runat="server" CssClass="form-label" Text="Start Date" />
                        <asp:TextBox ID="txtStartDate" runat="server" type="Date" CssClass="form-control"
                            Width="450"
                            class="form-control" MaxLength="13" />
                    </div>
                </div>
            </div>
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="form-label" Text="End Date" />
                        <asp:TextBox ID="txtEndDate" runat="server" type="Date" CssClass="form-control"
                            Width="450"
                            class="form-control" MaxLength="13" />
                    </div>
                </div>
            </div>
            <div>
                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Search" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                    BackColor="black" OnClick="btnReset_Click" />
            </div>
            <div>
                <asp:Label ID="msgerror" runat="server" Text="" CssClass="error-message"/>
            </div>
            <div style="margin-top: 30px; text-align:center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="False" Text="Sorry! No Records Found" CssClass="error-message" />
            </div>
            <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
            <rsweb:ReportViewer ID="ReportViewer5" runat="server" Height="650px" Width="1000px">
            </rsweb:ReportViewer>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>

    </div>
</asp:Content>
