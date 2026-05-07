<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AdvanceViewForm.aspx.cs"
    Inherits="Salon_Portal.AdvanceViewForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Advance Form</h1>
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
                            <asp:ListItem Text="Employee Code" Value="1" />
                            <asp:ListItem Text="Employee Name" Value="2" />
                        </asp:DropDownList>
                        <asp:TextBox ID="txtSearch" runat="server" />
                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                            Style="background-color: black" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                            Style="background-color: black;" OnClick="btnReset_Click" />
                        <asp:Button ID="btnAdd" runat="server" Text="Add Advance" CssClass="btn btn-primary"
                            Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                        <div style="margin-top: 30px; text-align: center">
                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                                Font-Bold="true"
                                ForeColor="Red" />
                        </div>
                        <div class="gridview-scroll">
                            <asp:GridView ID="grdAdvance" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowCommand="grdAdvance_RowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnAdvanceid" runat="server" Value='<%# Eval("Advance_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Employee Code" DataField="Employee_Code" />
                                    <asp:BoundField HeaderText="Employee Name" DataField="Employee_Name" />
                                    <asp:BoundField HeaderText="Advance Amount" DataField="Advance_Amount" ItemStyle-HorizontalAlign="Right"
                                        HeaderStyle-CssClass="right-header" DataFormatString="{0:N}" />
                                    <%--<asp:BoundField HeaderText="Advance Date" DataField="Advance_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />--%>
                                    <asp:TemplateField HeaderText="Advance Date" HeaderStyle-CssClass="center-header"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAdvanceDate" runat="server" Text='<%# FormatSaleDate(Eval("Advance_Date").ToString()) %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DocumentPath" HeaderText="Document" HtmlEncode="False"
                                        DataFormatString="<a target='_blank' href='{0}'>View Document</a>" />
                                    <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="View" ControlStyle-CssClass="btn btn-primary"
                                        EditText="View"
                                        ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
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



