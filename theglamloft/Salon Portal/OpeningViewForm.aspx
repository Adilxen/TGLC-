<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="OpeningViewForm.aspx.cs"
    Inherits="Salon_Portal.OpeningViewForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Product Adjustment</h1>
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
            <asp:DropDownList ID="drpsearchby" runat="server" AutoPostBack="true">
                <asp:ListItem Text="Please Select" Value="0" />
                <asp:ListItem Text="Adjustment No" Value="1" />
                <asp:ListItem Text="Product Code" Value="2" />
                <asp:ListItem Text="Product Name" Value="3" />
                <asp:ListItem Text="Adjusted In" Value="4" />
            </asp:DropDownList>
            <asp:TextBox ID="txtSearch" runat="server" />
            <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                Style="background-color: black" OnClick="btnSearch_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                Style="background-color: black;" OnClick="btnReset_Click" />
            <asp:Button ID="btnAdd" runat="server" Text="Add Adjustment" CssClass="btn btn-primary"
                Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
            <div style="margin-top: 30px; text-align: center">
                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
            </div>
            
                <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdOpening" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" DataKeyNames="Opening_Id" OnRowDeleting="grdOpening_RowDeleting" OnRowCommand="grdOpening_RowCommand">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnOpenId" runat="server" Value='<%# Eval("Opening_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Adjustment No" DataField="Opening_No" />
                            <asp:BoundField HeaderText="Product Code" DataField="Product_Code" />
                            <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                            <asp:BoundField HeaderText="Adjusted Qty In" DataField="Qty" ItemStyle-HorizontalAlign="right" ItemStyle-Width="80"  />
                            <asp:BoundField HeaderText="Adjusted Qty Out" DataField="Qty_Out" ItemStyle-HorizontalAlign="right" ItemStyle-Width="80"  />
                            <%--<asp:BoundField HeaderText="Adjustment Date" DataField="Insert_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <asp:TemplateField HeaderText="Adjustment Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblAdjustmentDate" runat="server" Text='<%# FormatSaleDate(Eval("Insert_Date").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Adjusted In" DataField="Opening_In" />
                            <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary"
                                ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Product Adjustment?');">Delete</asp:LinkButton>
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