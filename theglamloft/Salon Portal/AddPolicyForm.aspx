<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddPolicyForm.aspx.cs"
    Inherits="Salon_Portal.AddPolicyForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddloffday.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlweekdays.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
            });
    </script>
    <script>
        function isNumeric(event) {
            // Allow only digits and backspace
            var charCode = (event.which) ? event.which : event.keyCode;
            if (charCode != 8 && (charCode < 48 || charCode > 57)) {
                return false; // Not a valid digit
            }

            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <%--<div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Policy"></asp:Label></h1>
        </div>
        <hr />--%>
        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" 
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
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Employees</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearchby" runat="server" />
                                        <asp:DropDownList ID="ddlsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Employee Code" Value="1" />
                                            <asp:ListItem Text="Employee Name" Value="2" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdEmp" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-HorizontalAlign="left" HeaderStyle-ForeColor="White"
                                                HeaderStyle-BackColor="DarkGray" HeaderStyle-CssClass="bg-light sticky-top">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnEmployeeID" runat="server" Value='<%# Eval("Employee_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmployeeCode" runat="server" Text='<%# Eval("Employee_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("Employee_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <div style="margin-bottom: 30px;">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" Font-Bold="true"
                                                ForeColor="Red" />
                                        </div>
                                        <%--<div>
                            <asp:Label ID="lblPageNo" runat="server" Text="Page No" />
                            <asp:DropDownList ID="ddlPageNo" runat="server" OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                            <asp:Label ID="lblNoofRecord" runat="server" Text="No of Record" />
                            <asp:DropDownList ID="drpNoofRecord" runat="server" OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="15" Value="15" />
                            <asp:ListItem Text="20" Value="20" />
                            </asp:DropDownList>
                            <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="float-end" />
                            </div>--%>
                                    </div>
                                    <div class="modal-footer">
                                        <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                                        <%-- <button type="button" class="btn btn-primary">Save changes</button>--%>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- TryingModal for Lookup End --%>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <div class="sticky-heading">
                        <h1 class="mt-1">
                            <asp:Label runat="server" ID="lblheading" Text="Add Policy"></asp:Label></h1>
                    </div>
                    <hr />

                    <div align="Right">
                        <asp:Button ID="btnList" runat="server" Text="Back To List"
                            CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                    </div>


                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="btnEmployeeLookup" runat="server" Text="Search Employee" CssClass="form-label" />
                                <div style="display: flex; flex-direction: column; align-items: flex-start;">
                                    <button type="button" class="btn btn-primary bg-black form-control" data-bs-toggle="modal"
                                        data-bs-target="#staticBackdrop" style="width: 200px">
                                        Employee LookUp<i class="fa-solid fa-magnifying-glass" style="margin-left: 5px; color: #fafafa"></i></button>
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee Code" CssClass="form-label" />
                                <asp:TextBox ID="txtemployeecode" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblemployeecodeMessage" runat="server" Text="Please Select Employee"
                                    Font-Bold="true" ForeColor="Red" Visible="false" />
                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="form-label" />
                                <asp:TextBox ID="txtEmployeeName" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblEmployeeNameMessage" runat="server" Text="Please Select Employee"
                                    Font-Bold="true" ForeColor="Red" Visible="false" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="450"
                                        Enabled="false">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchMessage" runat="server" Text="Please Select Branch" ForeColor="Red"
                                        Font-Bold="true" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6" runat="server" visible="false">
                                <asp:Label ID="lbloffday" runat="server" Text="Off Day" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddloffday" runat="server" CssClass="form-control" Width="450"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddloffday_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lbloffdayMessage" runat="server" Text="Please Select Off Day"
                                        ForeColor="Red" Font-Bold="true" Visible="false" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblNoofWorkingdays" runat="server" Text="No of Working Days" CssClass="form-label" />
                                <asp:TextBox ID="txtNoofWorkingDays" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lbldays" runat="server" Text=" Working Days" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlweekdays" runat="server" CssClass="form-control" Width="450">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblweekdaysMessage" runat="server" Text="Please Select week Day"
                                        ForeColor="Red" Font-Bold="true" Visible="false" />
                                </div>
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblintime" runat="server" Text="In Time" CssClass="form-label" />
                                <asp:TextBox ID="txtintime" runat="server" CssClass="form-control" Width="450" TextMode="Time"
                                    OnTextChanged="txtintime_TextChanged" AutoPostBack="true" />
                                <asp:Label ID="lblintimeMessage" runat="server" Text="Please Select In Time" ForeColor="Red"
                                    Font-Bold="true" Visible="false" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblouttime" runat="server" CssClass="form-label" Text="Out Time" />
                                <asp:TextBox ID="txtouttime" runat="server" CssClass="form-control" Width="450" TextMode="Time"
                                    OnTextChanged="txtouttime_TextChanged" AutoPostBack="true" />
                                <asp:Label ID="lblouttimeMessage" runat="server" Text="Please Select Out Time" ForeColor="Red"
                                    Font-Bold="true" Visible="false" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblworkinghours" runat="server" CssClass="form-label" Text="Working Hours" />
                                <asp:TextBox ID="txtworkinghours" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblleavesallow" runat="server" Text="Is Leave Allow" CssClass="form-label" />
                                <asp:CheckBox ID="chkleave" runat="server" CssClass="form-check" AutoPostBack="true"
                                    OnCheckedChanged="chkleave_CheckedChanged" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblnoofleaves" runat="server" Text="No of Leaves" CssClass="form-label" />
                                <asp:TextBox ID="txtnoofleaves" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" onkeypress="return isNumeric(event)" MaxLength="2" />
                                <asp:Label ID="lblnoofleavesMessage" runat="server" Text="Please Insert No of Leaves"
                                    ForeColor="Red" Font-Bold="true" Visible="false" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblhalfday" runat="server" Text="Is Half Day Allow" CssClass="form-label" />
                                <asp:CheckBox ID="chkhalfday" runat="server" CssClass="form-check" AutoPostBack="true"
                                    OnCheckedChanged="chkhalfday_CheckedChanged" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblnoofhalfday" runat="server" Text="No of Half Day" CssClass="form-label" />
                                <asp:TextBox ID="txtnoofhalfday" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" onkeypress="return isNumeric(event)" MaxLength="2" />
                                <asp:Label ID="lblnoofhalfdayMessage" runat="server" Text="Please Insert No of Half Day"
                                    ForeColor="Red"
                                    Font-Bold="true" Visible="false" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblhalfdayhours" runat="server" Text="Half Day Hours" CssClass="form-label" />
                                <asp:TextBox ID="txthalfdayhours" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" onkeypress="return isNumeric(event)" MaxLength="2" OnTextChanged="txthalfdayhours_TextChanged"
                                    AutoPostBack="true" />
                                <asp:Label ID="lblhalfdayhoursMessage" runat="server" Text="Please Insert Hours"
                                    ForeColor="Red" Font-Bold="true" Visible="false" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lbladvance" runat="server" Text="Is Advance Allow" CssClass="form-label" />
                                <asp:CheckBox ID="chkadvance" runat="server" CssClass="form-check" />
                            </div>
                        </div>
                    </div>
                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblloan" runat="server" Text="Is Loan Allow" CssClass="form-label" />
                                <asp:CheckBox ID="chkloan" runat="server" CssClass="form-check" />
                            </div>
                        </div>
                    </div>
                    <div class="mt-3">
                        <asp:Button ID="txtAdd" runat="server" Text="Add" CssClass="btn btn-primary" BackColor="Black"
                            OnClick="txtAdd_Click" />
                        <asp:Button ID="btnReset1" runat="server" Text="Reset" CssClass="btn btn-primary"
                            BackColor="Black" OnClick="btnReset1_Click" />
                        <asp:Label ID="lblerror1" runat="server" Text="" ForeColor="Red" Font-Bold="true"
                            Visible="false" />
                    </div>

                    <div id="grid" class="mt-3">
                        <asp:GridView ID="grdinout" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                            HorizontalAlign="Center" OnRowDeleting="grdinout_RowDeleting">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnDayId" runat="server" Value='<%# Eval("Day_Id") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Day" DataField="Day" />
                                <asp:BoundField HeaderText="Time In" DataField="Time_In" DataFormatString="{0:hh:mm tt}" />
                                <asp:BoundField HeaderText="Time Out" DataField="Time_Out" DataFormatString="{0:hh:mm tt}" />
                                <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                            CommandName="Delete" OnClientClick="return confirmDelete(this,'you want to delete this Working Day?');">Delete</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black"
                            Visible="false" OnClick="btnSave_Click" />
                        <asp:Button ID="btnUpdateall" runat="server" Text="Update All" CssClass="btn btn-primary"
                            BackColor="Black" Visible="false" OnClientClick="return confirmDelete(this,'Are you sure you want to update the policy of all the Employees?');"
                            OnClick="btnUpdateall_Click" />
                        <asp:Label ID="lblmsg" runat="server" Text="" Font-Bold="true" />
                        <asp:Label ID="lblerror2" runat="server" Text="" Font-Bold="true" ForeColor="Red" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
        <script type="text/javascript">
            // Define the function to initialize Select2
            function initializeSelect2() {
                $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddloffday.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlweekdays.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });

            }
            // Initialize Select2 on document ready
            $(document).ready(function () {
                initializeSelect2();
            });
            // Reinitialize Select2 after UpdatePanel updates
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                initializeSelect2();
            });
        </script>
</asp:Content>
