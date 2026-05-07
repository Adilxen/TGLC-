<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="LoanViewForm.aspx.cs" Inherits="Salon_Portal.LoanViewForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
     <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Loan</h1>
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
                <asp:DropDownList ID="drpSearchby" runat="server" OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged"
                    AutoPostBack="true">
                    <asp:ListItem Text="Please Select" Value="0" />
                    <asp:ListItem Text="Loan Code" Value="1" />
                    <asp:ListItem Text="Employee Code" Value="2" />
                    <asp:ListItem Text="Employee Name" Value="3" />
                    <asp:ListItem Text="Loan Approve Month" Value="4" />

                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:TextBox ID="txtDatePicker" runat="server" type="month" Visible="false" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click" />
                <asp:Button ID="btnAdd" runat="server" Text="Add Loan" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align: center">
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                        CssClass="error-message" />
                </div>
                <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdLoan" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top"
                         DataKeyNames="Loan_Id"  OnRowEditing="grdLoan_RowEditing">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnLoanid" runat="server" Value='<%# Eval("Loan_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Loan Code" DataField="Loan_Code" />
                            <asp:BoundField HeaderText="Employee Code" DataField="Employee_Code" />
                            <asp:BoundField HeaderText="Employee Name" DataField="Employee_Name" />
                            <asp:BoundField HeaderText="Loan Amount" DataField="Loan_Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                            <%--<asp:BoundField HeaderText="Loan Approve Date" DataField="Loan_Approve_Month" DataFormatString="{0:d}"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />--%>
                            <asp:TemplateField HeaderText="Loan Approve Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblLoanApproveDate" runat="server" Text='<%# FormatSaleDate(Eval("Loan_Approve_Month").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Payment Mode" DataField="PaymentMode_Name" />
                            <asp:BoundField HeaderText="Approval Person Name" DataField="Approval_PersonName" />
                           <%-- <asp:BoundField HeaderText="Approval Document" DataField="Approval_DocImage" />--%>
                            <asp:TemplateField HeaderText="Approval Document">
                                <ItemTemplate>
                                    <a href='<%# Eval("Approval_DocImage") %>' target="_blank">
                                    <asp:Image ID="ImgDoc" runat="server" CssClass="grid-image" ImageUrl='<%# GetImageUrl(Eval("Approval_DocImage")) %>'  />
                                    </a>
                                </ItemTemplate>  <%--ImageUrl='<%# Eval("Approval_DocImage") %>'--%>
                            </asp:TemplateField>
                           
                           <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="View" ControlStyle-CssClass="btn btn-primary"
                                ControlStyle-BackColor="Black" EditText="View" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-CssClass="center-header" />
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
