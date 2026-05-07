<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CashReceiptVoucherViewForm.aspx.cs" Inherits="Salon_Portal.CashReceiptVoucherViewForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Cash Receipt Voucher</h1>
            <hr />
        </div>
        <div>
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
                    <asp:ListItem Text="Voucher No" Value="1" />
                    <asp:ListItem Text="Debit Account Name" Value="2" />
                    <asp:ListItem Text="Credit Account Name" Value="3" />
                    <asp:ListItem Text="Voucher Date" Value="4" />
                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:TextBox ID="txtDatePicker" runat="server" type="Date" Visible="false" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click" />
                <asp:Button ID="btnAdd" runat="server" Text="Add Voucher" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align:center">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="Sorry! No Records Found" CssClass="error-message" />
                    </div>

                <div>
                    <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdCRVoucher" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowCommand="grdCRVoucher_RowCommand" OnRowEditing="grdCRVoucher_RowEditing" OnRowDeleting="grdCRVoucher_RowDeleting" OnRowDataBound="grdCRVoucher_RowDataBound" DataKeyNames="CashReceiptVoucher_Id">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnCrvId" runat="server" Value='<%# Eval("CashReceiptVoucher_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Voucher No" DataField="CRV_Code" />
                            <asp:BoundField HeaderText="Debit Account Name" DataField="DebitAccountName" />
                            <asp:BoundField HeaderText="Credit Account Name" DataField="CreditAccountName" />
                            <asp:BoundField HeaderText="Amount" DataField="Amount" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                            <asp:BoundField HeaderText="Description" DataField="Description" />
                            <%--<asp:BoundField HeaderText="Voucher Date" DataField="VoucherDate" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <asp:TemplateField HeaderText="Voucher Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVoucherDate" runat="server" Text='<%# FormatSaleDate(Eval("VoucherDate").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary" ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" Visible="false"/>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black" CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Voucher?');">Delete</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                        </div>
                    <%--<div style="margin-bottom: 30px;">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" Font-Bold="true" ForeColor="Red" />
                    </div>--%>
                    <div>
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                        <asp:DropDownList ID="ddlPageNo" runat="server" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                        <%--<asp:TextBox ID="txtPageNo" runat="server" Width="30px" Text="1"/>--%>
                        <asp:Label ID="lblNoofRecord" runat="server" Text="No of Record" />
                        <asp:DropDownList ID="drpNoofRecord" runat="server" OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                        </asp:DropDownList>
                        <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="float-end" />
                    </div>
                </div>
                         </ContentTemplate>
                </asp:UpdatePanel>
            </form>
        </div>
    </div>
</asp:Content>
