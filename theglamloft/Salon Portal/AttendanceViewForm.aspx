<%@ Page Title="" Language="C#" Async="true" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="AttendanceViewForm.aspx.cs" Inherits="Salon_Portal.AttendanceViewForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modal {
            position: fixed;
            inset: 0;
            background: rgba(0, 0, 0, 0.4);
            z-index: 9999;
            display: none;
        }

        .center {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            display: none;
        }

            .center img {
                width: 100px;
                height: 100px;
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Attendance</h1>
            <hr />
        </div>

        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

            <!-- Loader -->
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                <ProgressTemplate>
                    <div class="modal">
                        <div class="center">
                            <img src="Images_Server/Loader.gif" alt="Loading..." />
                        </div>
                    </div>
                    <script>
                        var modal = document.querySelector('.modal');
                        var center = document.querySelector('.center');
                        if (modal && center) {
                            modal.style.display = 'block';
                            center.style.display = 'block';
                        }
                    </script>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                    <asp:DropDownList ID="drpSearchby" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged">
                        <asp:ListItem Text="Please Select" Value="0" />
                        <asp:ListItem Text="Employee Code" Value="1" />
                        <asp:ListItem Text="Employee Name" Value="2" />
                        <asp:ListItem Text="In Date" Value="3" />
                    </asp:DropDownList>

                    <asp:TextBox ID="txtSearch" runat="server" />
                    <asp:TextBox ID="txtDatePicker" runat="server" type="date" Visible="false" />

                    <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                        Style="background-color: black" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                        Style="background-color: black" OnClick="btnReset_Click" />
                    <asp:Button ID="btnAdd" runat="server" Text="Add Attendance" CssClass="btn btn-primary"
                        Style="background-color: black; float: right;" OnClick="btnAdd_Click" Enabled="false" />
                    <asp:Button ID="btnMigrate" runat="server" Text="Migrate Attendance"
                        CssClass="btn btn-primary"
                        Style="background-color: black; float: right;"
                        OnClientClick="return startMigration();"
                        OnClick="btnMigrate_Click" />


                    <div style="margin-top: 30px; text-align: center">
                        <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                            CssClass="error-message" />
                    </div>

                    <!-- Attendance Grid -->
                    <div class="gridview-scroll">
                        <asp:GridView runat="server" ID="grdAttendance" HorizontalAlign="Center"
                            AutoGenerateColumns="false" CssClass="table table-striped"
                            HeaderStyle-CssClass="bg-light sticky-top" OnRowEditing="grdAttendance_RowEditing"
                            DataKeyNames="Attendance_Id">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnAttendanceid" runat="server"
                                            Value='<%# Eval("Attendance_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField HeaderText="Employee Code" DataField="Employee_Code" />
                                <asp:BoundField HeaderText="Employee Name" DataField="Employee_Name" />
                                <asp:TemplateField HeaderText="In Date" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInDate" runat="server"
                                            Text='<%# FormatSaleDate(Eval("In_Date").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Out Date" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOutDate" runat="server"
                                            Text='<%# FormatSaleDate(Eval("Out_Date").ToString()) %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField HeaderText="In Time" DataField="In_Time" ItemStyle-HorizontalAlign="Center"
                                    DataFormatString="{0:hh\\:mm}" />
                                <asp:BoundField HeaderText="Out Time" DataField="Out_Time" ItemStyle-HorizontalAlign="Center" />
                                <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" ControlStyle-CssClass="btn btn-primary"
                                    ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"
                                    Visible="true" />
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div>
                        <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                        <asp:DropDownList ID="ddlPageNo" runat="server" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged">
                        </asp:DropDownList>

                        <asp:Label ID="lblNoofRecord" runat="server" Text="No of Record" />
                        <asp:DropDownList ID="drpNoofRecord" runat="server" AutoPostBack="true"
                            OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                        </asp:DropDownList>

                        <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="float-end" />
                    </div>
                </ContentTemplate>

                <Triggers>
                    <asp:PostBackTrigger ControlID="btnMigrate" />
                </Triggers>
            </asp:UpdatePanel>

            <script type="text/javascript">
                // Loader hide + button restore after postback
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    var modal = document.querySelector('.modal');
                    var center = document.querySelector('.center');
                    if (modal) modal.style.display = 'none';
                    if (center) center.style.display = 'none';

                    var btn = document.getElementById('<%= btnMigrate.ClientID %>');
                    if (btn) {
                        btn.disabled = false;
                        btn.value = 'Migrate Attendance';
                    }
                });

                // Loader show before migration
                function startMigration() {
                    var btn = document.getElementById('<%= btnMigrate.ClientID %>');
                    if (btn) {
                        btn.disabled = true;
                        btn.value = 'Migrating...';
                    }

                    var modal = document.querySelector('.modal');
                    var center = document.querySelector('.center');
                    if (modal) modal.style.display = 'block';
                    if (center) center.style.display = 'block';

                    // ✅ Force full form submission manually
                    setTimeout(function () {
                        __doPostBack('<%= btnMigrate.UniqueID %>', '');
                    }, 100);

                    return false; // Prevent default double postback
                }

            </script>
        </form>
    </div>
</asp:Content>
