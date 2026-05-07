<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ControlAccountView.aspx.cs"
    Inherits="Salon_Portal.MasterAccountView" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <%--<style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>--%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
   <%-- <script type="text/javascript">
        function showAlert() {
            alert('Unable To Delete.');
        }
    </script>--%>
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Control Accounts</h1>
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
                    <asp:ListItem Text="Account Code" Value="1" />
                    <asp:ListItem Text="Account Title" Value="2" />
                    <asp:ListItem Text="Master Account" Value="3" />
                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click" />
                <asp:Button ID="btnAdd" runat="server" Text="Add Control Account" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align: center">
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                       CssClass="error-message" />
                </div>
                <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdcontrol" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowEditing="grdcontrol_RowEditing" OnRowDeleting="grdcontrol_RowDeleting"
                        DataKeyNames="Control_Account_Id">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAccountid" runat="server" Value='<%# Eval("Control_Account_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Account Code" DataField="Account_Code" />
                            <asp:BoundField HeaderText="Account Title" DataField="Account_Title" />
                            <asp:BoundField HeaderText="Master Account" DataField="Master_Account" />
                            <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary"
                                ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Control Account?');">Delete</asp:LinkButton>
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
