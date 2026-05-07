<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AppointmentViewForm.aspx.cs" Inherits="Salon_Portal.AppointmentViewForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Appointment</h1>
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
                    <asp:ListItem Text="Appointment No" Value="1" />
                    <asp:ListItem Text="Customer Name" Value="2" />
                    <asp:ListItem Text="Customer PhoneNo" Value="3" />
                    <%--<asp:ListItem Text="Service Name" Value="4" />--%>
                    <asp:ListItem Text="Appointment Date" Value="5" />
                </asp:DropDownList>
                <asp:TextBox ID="txtSearch" runat="server" />
                <asp:TextBox ID="txtDatePicker" runat="server" type="Date" Visible="false" />
                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                    Style="background-color: black" OnClick="btnSearch_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                    Style="background-color: black;" OnClick="btnReset_Click"/>
                <asp:Button ID="btnAdd" runat="server" Text="Add Appointment" CssClass="btn btn-primary"
                    Style="background-color: black; float: right;" OnClick="btnAdd_Click" />
                <div style="margin-top: 30px; text-align: center">
                    <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                        CssClass="error-message" />
                </div>
                <div class="gridview-scroll">
                    <asp:GridView runat="server" ID="grdAppointment" HorizontalAlign="Center" AutoGenerateColumns="false"
                        CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" OnRowEditing="grdAppointment_RowEditing" OnRowDeleting="grdAppointment_RowDeleting" DataKeyNames="Appointment_Id">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnAppointmentid" runat="server" Value='<%# Eval("Appointment_Id") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Appointment No" DataField="Appointment_No" />
                            <asp:BoundField HeaderText="Customer Name" DataField="Customer_Name" />
                            <asp:BoundField HeaderText="Customer Phone No" DataField="Customer_PhoneNo" />
                            <%--<asp:BoundField HeaderText="ServiceId" DataField="Service_Id" Visible="false" />
                            <asp:BoundField HeaderText="Service Name" DataField="Service_Name"/>--%>
                            <asp:BoundField HeaderText="Total Amount" DataField="Total_Amount" ItemStyle-HorizontalAlign="right" HeaderStyle-CssClass="right-header" DataFormatString="{0:N}"/>
                            <%--<asp:BoundField HeaderText="Entry Date" DataField="Insert_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <%--<asp:BoundField HeaderText="Appointment Date" DataField="Appointment_Date" DataFormatString="{0:d}" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>--%>
                            <asp:TemplateField HeaderText="Entry Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblEntryDate" runat="server" Text='<%# FormatSaleDate(Eval("Insert_Date").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Appointment Date" HeaderStyle-CssClass="center-header" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblAppointmentDate" runat="server" Text='<%# FormatSaleDate(Eval("Appointment_Date").ToString()) %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary" ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                        CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Appointment?');">Delete</asp:LinkButton>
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
