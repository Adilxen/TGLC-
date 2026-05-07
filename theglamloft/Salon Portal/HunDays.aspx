<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="HunDays.aspx.cs" Inherits="Salon_Portal.HunDays" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">100 Days Lapsed Employees</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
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
                    <div class="gridview-scroll">
                        <asp:GridView runat="server" ID="grdCustomer" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top">
                            <Columns>
                                <asp:BoundField HeaderText="Customer Code" DataField="Customer_Code" />
                                <asp:BoundField HeaderText="Customer Name" DataField="Customer_Name" />
                                <asp:BoundField HeaderText="Mobile No" DataField="Mobile_No" />
                                <asp:BoundField HeaderText="Last Sale Date" DataField="LastSaleDate" />
                                <asp:BoundField HeaderText="Last Branch" DataField="LastServiceBranch" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
