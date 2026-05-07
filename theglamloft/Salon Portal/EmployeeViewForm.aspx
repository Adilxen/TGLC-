<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="EmployeeViewForm.aspx.cs" Inherits="Salon_Portal.EmployeeViewForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <%--<style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>--%>
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <%--<script>
        function confirmDelete() {
            if (confirm("Are you sure you want to delete this record?")) {
                return true;
            }
            else {
                return false;
            }
        }

        function showAlert() {
            alert("Your message here");
        }

        function showCustomAlert() {
            var projectName = "My Project"; // replace with your project name
            var message = "Your message here";
            var alertMessage = projectName + "\n\n" + message;
            alert(alertMessage);
        }
    </script>--%>

    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Employees</h1>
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
                <asp:Label ID="lblSearch" runat="server" Text="Search By" />
                <asp:DropDownList ID="drpsearchby" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpsearchby_SelectedIndexChanged">
                    <asp:ListItem Text="Please Select" Value="0" />
                    <asp:ListItem Text="Employee Code" Value="1" />
                    <asp:ListItem Text="Employee Name" Value="2" />
                    <asp:ListItem Text="Phone No" Value="3" />
                    <asp:ListItem Text="Joining Date" Value="4" />
                    <asp:ListItem Text="Employee Designation" Value="5" />
                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:TextBox ID="dtJoinDate" runat="server" type="Date" PlaceHolder="Joining Date" Width="188" Visible="false" />                
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary" ValidationGroup="VgAddEmpForm"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click" />
                <asp:Button ID="btnAdd" runat="server" Text="Add Employee" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align: center">                    
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                </div>
                
                <div>
                    <div class="gridview-scroll">
                        <asp:GridView runat="server" ID="grdEmployee" HorizontalAlign="Center" AutoGenerateColumns="false"
                            CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowCommand="grdEmployee_RowCommand" OnRowDeleting="grdEmployee_RowDeleting" DataKeyNames="Employee_Id">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnEmployeeId" runat="server" Value='<%# Eval("Employee_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Employee Code" DataField="Employee_Code" />
                                <asp:BoundField HeaderText="Employee Name" DataField="Employee_Name" />
                                <asp:BoundField HeaderText="Phone No" DataField="Phone_No" />
                               <%-- <asp:BoundField HeaderText="Joining Date" DataField="Joining_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>  --%>   
                                <asp:TemplateField HeaderText="Joining Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblJoiningDate" runat="server" Text='<%# FormatSaleDate(Eval("Joining_Date").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Employee Designation" DataField="Category_Name" />
                                <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary" ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>
                                <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black" CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Employee?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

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
