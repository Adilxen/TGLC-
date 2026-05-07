<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="BookingviewForm.aspx.cs" Inherits="Salon_Portal.BookingviewForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Bookings</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                <ProgressTemplate>
                    <div class="modal" id="modal">
                        <div class="center">
                            <img src="Images_Server/Loader.gif" />
                        </div>
                    </div>
                    <script type="text/javascript">
                        document.querySelector('.modal').style.display = 'block';
                        document.querySelector('.center').style.display = 'block';
                    </script>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <!-- 🔹 Filters -->
                    <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                    <asp:DropDownList ID="drpSearchby" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged">
                        <asp:ListItem Text="Please Select" Value="0" />
                        <asp:ListItem Text="Booking No" Value="1" />
                        <asp:ListItem Text="Customer Name" Value="2" />
                        <asp:ListItem Text="Booking Status" Value="3" />
                        <asp:ListItem Text="Booking Date" Value="4" />
                        <asp:ListItem Text="Sale Date" Value="5" />
                        <asp:ListItem Text="Created Date" Value="6" />
                    </asp:DropDownList>

                    <asp:TextBox ID="txtSearch" runat="server" />
                    <asp:TextBox ID="txtDatePicker" runat="server" type="Date" Visible="false" />

                    <asp:Label ID="lblBookingStatus" runat="server" Text="Booking Status" CssClass="form-label" Visible="false" />
                    <asp:DropDownList ID="drpBookingStatus" runat="server" Visible="false">
                        <asp:ListItem Text="Please Select" Value="0" />
                        <asp:ListItem Text="Pending" Value="1" />
                        <asp:ListItem Text="Complete" Value="2" />
                        <asp:ListItem Text="Cancel" Value="3" />
                        <asp:ListItem Text="Closed" Value="4" />
                    </asp:DropDownList>

                    <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary" Style="background-color: black" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnReset" Text="Reset" runat="server" CssClass="btn btn-primary" Style="background-color: black;" CausesValidation="false" OnClick="btnReset_Click" />
                    <asp:Button ID="btnAdd" Text="Add Booking" runat="server" CssClass="btn btn-primary" Style="background-color: black; float: right;" OnClick="btnAdd_Click" />

                    <div style="margin-top: 30px; text-align: center;">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="Sorry! No Records Found" CssClass="error-message" />
                    </div>

                    <!-- 🔹 GridView -->
                    <style>
                        .gridview-scroll {
                            width: 100%;
                            max-height: 65vh;
                            overflow-x: auto;
                            overflow-y: auto;
                            border: 1px solid #dee2e6;
                            border-radius: 6px;
                        }

                        .table-fixed {
                            width: 100%;
                            min-width: 1950px; /* Keep columns readable when content grows */
                            table-layout: fixed; /* Header-body alignment fix */
                            border-collapse: collapse;
                        }

                            .table-fixed th,
                            .table-fixed td {
                                word-wrap: break-word; /* Wrap long text */
                                word-break: break-word;
                                overflow-wrap: anywhere;
                                white-space: normal !important; /* Allow wrapping */
                                vertical-align: middle !important;
                                text-align: center;
                                padding: 8px;
                                min-width: 130px;
                            }

                            .table-fixed th {
                                background-color: #f8f9fa;
                                font-weight: 600;
                                position: sticky;
                                top: 0;
                                z-index: 2;
                            }

                            .table-fixed td {
                                line-height: 1.4;
                            }

                            .table-fixed td:nth-child(4),
                            .table-fixed th:nth-child(4) {
                                width: 420px;
                                min-width: 420px; /* Services column is usually long */
                            }

                            /* Optional: subtle hover effect */
                            .table-fixed tbody tr:hover {
                                background-color: #f2f2f2;
                            }
                    </style>

                    <div class="gridview-scroll">
                        <asp:GridView
                            ID="grdBooking"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table table-fixed table-bordered table-striped"
                            HeaderStyle-CssClass="table-header"
                            DataKeyNames="BookingId"
                            GridLines="None"
                            OnRowDataBound="grdBooking_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="BookingNo" HeaderText="Booking No" />
                                <asp:BoundField DataField="Customer_Name" HeaderText="Customer Name" />
                                <asp:BoundField DataField="Booking_Status" HeaderText="Status" />
                                <asp:BoundField DataField="ServicesList" HeaderText="Services" />
                                <asp:BoundField DataField="Total_Amount" HeaderText="Total Amount"
                                    DataFormatString="{0:N}"
                                    ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField DataField="Received_Amount" HeaderText="Received Amount"
                                    DataFormatString="{0:N}"
                                    ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField DataField="Remaining_Amount" HeaderText="Remaining Amount"
                                    DataFormatString="{0:N}"
                                    ItemStyle-HorizontalAlign="Right" />
                                <asp:TemplateField HeaderText="Booking Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBookingDate" runat="server"
                                            Text='<%# Convert.ToDateTime(Eval("BookingDate")).ToString("dd-MMM-yyyy") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sale Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaleDate" runat="server" Text="">
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Created Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInsertDate" runat="server" Text="">
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Booking Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBookingTime" runat="server" Text="">
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                        

                    <!-- 🔹 Pagination Info -->
                    <div>
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                        <asp:DropDownList ID="ddlPageNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged"></asp:DropDownList>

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
