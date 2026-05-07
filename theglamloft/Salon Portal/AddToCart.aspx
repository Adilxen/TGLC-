<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddToCart.aspx.cs" Inherits="Salon_Portal.AddToCart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Add To Cart</h1>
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
                    <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                    <asp:DropDownList ID="drpSearchby" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged">
                        <asp:ListItem Text="Please Select" Value="0" />
                        <asp:ListItem Text="Customer Name" Value="1" />
                        <asp:ListItem Text="Customer PhoneNo" Value="2" />
                        <asp:ListItem Text="Date" Value="3" />
                    </asp:DropDownList>
                    <asp:TextBox ID="txtSearch" runat="server" />
                    <asp:TextBox ID="txtDatePicker" runat="server" type="Date" Visible="false" />
                    <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                        Style="background-color: black" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                        Style="background-color: black;" OnClick="btnReset_Click" />
                    <div style="margin-top: 30px; text-align: center">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                            CssClass="error-message" />
                    </div>

                    <div class="gridview-scroll">
                        <asp:GridView runat="server" ID="grdAddToCart" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" DataKeyNames="Id">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnAppointmentid" runat="server" Value='<%# Eval("Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Customer Name" DataField="Customer_Name" />
                                <asp:BoundField HeaderText="Customer Phone" DataField="Mobile_No" />
                                <asp:BoundField HeaderText="Service Name" DataField="Service_Name" />
                                <asp:BoundField HeaderText="Deal Name" DataField="Deal_Name" />
                                <asp:TemplateField HeaderText="Entry Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEntryDate" runat="server" Text='<%# FormatSaleDate(Eval("Insert_Date").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div>
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                        <asp:DropDownList ID="ddlPageNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:Label ID="lblNoofRecord" runat="server" Text="No of Record" />
                        <asp:DropDownList ID="drpNoofRecord" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                        </asp:DropDownList>
                        <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="float-end" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
