<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IssuanceViewForm.aspx.cs" Inherits="Salon_Portal.IssuanceViewForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Issuance</h1>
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
                <asp:DropDownList ID="drpSearchby" runat="server" OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="Please Select" Value="0" />
                    <asp:ListItem Text="Issuance No" Value="1" />
                    <asp:ListItem Text="Issuance Date" Value="2" />
                    <asp:ListItem Text="Product Code" Value="3" />
                    <asp:ListItem Text="Product Name" Value="4" />

                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:TextBox ID="txtDatePicker" runat="server" type="Date" Visible="false" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click"/>
                <asp:Button ID="btnAdd" runat="server" Text="Add Issuance" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align: center">
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                        CssClass="error-message" />
                </div>
                <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdIssue" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowEditing="grdIssue_RowEditing" OnRowDeleting="grdIssue_RowDeleting" DataKeyNames="IssuanceMaster_Id,Product_Code">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnIssueid" runat="server" Value='<%# Eval("IssuanceMaster_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Issuance No" DataField="Issuance_No" />
                           <%-- <asp:BoundField HeaderText="Issued Date" DataField="Issued_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <asp:TemplateField HeaderText="Issued Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblIssuedDate" runat="server" Text='<%# FormatSaleDate(Eval("Issued_Date").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Product Code" DataField="Product_Code" />
                            <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                            <asp:BoundField HeaderText="Issue Qty" DataField="Qty" ItemStyle-HorizontalAlign="right" HeaderStyle-CssClass="center-header" ItemStyle-Width="85px"/>
                            <asp:BoundField HeaderText="Issued By" DataField="Issued_By" ItemStyle-HorizontalAlign="center" HeaderStyle-CssClass="center-header" />
                            <asp:BoundField HeaderText="Issued To" DataField="Issued_To" ItemStyle-HorizontalAlign="center" HeaderStyle-CssClass="center-header"/>
<%--                            <asp:CommandField ButtonType="Button" ShowEditButton="False" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary"
                                ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Issuance?');">Delete</asp:LinkButton>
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
    </div>
</asp:Content>
