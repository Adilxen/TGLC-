<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ProductCatViewForm.aspx.cs" Inherits="Salon_Portal.ProductCatViewForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>--%>
    <%--<script type="text/javascript">
        function confirmDelete() {
            return confirm('Are you sure you want to delete this category?');
        }
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">    
      <div class="container-fluid px-4">
          <div class="sticky-heading">
              <h1 class="mt-1">Products Category</h1>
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
                <asp:DropDownList ID="drpSearchby" runat="server">
                    <asp:ListItem Text="Please Select" Value="0" />
                    <asp:ListItem Text="Category Name" Value="1" />
                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click" />
                <asp:Button ID="btnAdd" runat="server" Text="Add Category" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align:center">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                    </div>


                <div>
                    <div class="gridview-scroll">
                        <asp:GridView runat="server" ID="grdPCategory" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowCommand="grdPCategory_RowCommand" OnRowDeleting="grdPCategory_RowDeleting" DataKeyNames="Category_Id" >
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnCategoryId" runat="server" Value='<%# Eval("Category_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Category Name" DataField="Category_Name" />
                                <asp:BoundField HeaderText="Category Description" DataField="Category_Description" />
                                <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary" ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>
                                <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black" CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this category?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView></div>
                    <%--<div style="margin-bottom: 30px;">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" Font-Bold="true" ForeColor="Red" />
                    </div>--%>
                    <div>
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                        <%--<asp:TextBox ID="txtPageNo" runat="server" Width="30px" Text="1" />--%>
                        <asp:DropDownList ID="ddlPageNo" runat="server" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" AutoPostBack="true">
                            <%--<asp:ListItem Text="1" Value="1" />--%>
                        </asp:DropDownList>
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
