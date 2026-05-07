<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="AddAttendanceForm.aspx.cs" Inherits="Salon_Portal.AddAttendanceForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script>
        var object = { status: false, ele: null }
        function validateForm(btn) {
            // Get the values of the input fields and dropdowns
            var EmpNameValue = document.getElementById('<%= ddlEmployeeName.ClientID %>').value;
            var EmpCodeValue = document.getElementById('<%= txtEmpCode.ClientID %>').value;
            var InDateValue = document.getElementById('<%= txtInDate.ClientID %>').value;
            var InTimeValue = document.getElementById('<%= txtInTime.ClientID %>').value;
            var OutDateValue = document.getElementById('<%= txtOutDate.ClientID %>').value;
            var OutTimeValue = document.getElementById('<%= txtOutTime.ClientID %>').value;
            var sessionPageModeValue = document.getElementById('<%= sessionPageModeHidden.ClientID %>').value;
            console.log(sessionPageModeValue, "PageModeValue")
            // Perform the validation
            if (sessionPageModeValue !== 'U') {
                if (EmpNameValue !== "0" && EmpCodeValue !== "" && InDateValue !== "" && InTimeValue !== "") {
                    if (object.status) { return true }
                    {
                        swal({
                            title: "Are you sure",
                            text: "you want to Save?",
                            icon: "warning",
                            buttons: true,
                            dangerMode: true,
                        })
                            .then((willDelete) => {
                                if (willDelete) {
                                    console.log(willDelete, "if user clicked yes;")
                                    object.status = true
                                    btn.click();

                                } else {
                                    console.log(willDelete, "if user clicked NO;")

                                }
                            });
                        return false;
                    }
                } else {
                    return true;
                }
            }
            else if (sessionPageModeValue === 'U') {
                if (EmpNameValue !== "0" && EmpCodeValue !== "" && InDateValue !== "" && InTimeValue !== "" && OutDateValue !== "" && OutTimeValue !== "") {
                    if (object.status) { return true }
                    {
                        swal({
                            title: "Are you sure",
                            text: "you want to Save?",
                            icon: "warning",
                            buttons: true,
                            dangerMode: true,
                        })
                            .then((willDelete) => {
                                if (willDelete) {
                                    console.log(willDelete, "if user clicked yes;")
                                    object.status = true
                                    btn.click();

                                } else {
                                    console.log(willDelete, "if user clicked NO;")

                                }
                            });
                        return false;
                    }
                } else {
                    return true;
                }
            }

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <%--<div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Attendance"></asp:Label></h1>
            <hr />
        </div>--%>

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
            <!-- Modal -->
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
                                        <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Employee Code" Value="1" />
                                            <asp:ListItem Text="Employee Name" Value="2" />
                                            <asp:ListItem Text="Employee Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found"
                                                CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdEmployee" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Employee_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelect" runat="server" CssClass="form-check" AutoPostBack="true"
                                                                OnCheckedChanged="chkSelect_CheckedChanged" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnEmployeeId" runat="server" Value='<%# Eval("Employee_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpCode" runat="server" Text='<%# Eval("Employee_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpName" runat="server" Text='<%# Eval("Employee_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Employee Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmpPhoneNo" runat="server" Text='<%# Eval("Phone_No") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                    <div class="modal-footer">
                                        <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%-- Trying Modal for Lookup End --%>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Attendance"></asp:Label></h1>
            <hr />
        </div>
                    <asp:HiddenField ID="sessionPageModeHidden" runat="server" />
                    <div class="mb-3 form-group mt-3">
                        <div class="row justify-content-between">

                            <div class="col-sm-6 col-md-6">
                                <%--<asp:Label ID="Label2" runat="server" Text="Search Employee" CssClass="form-label" />--%>
                                <div class="input-group" style="width: 491px">

                                    <%-- Trying Modal for Lookup Start --%>
                                    <!-- Button trigger modal -->
                                    <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdrop"
                                        runat="server" id="btnLookup">
                                        Select Employee &nbsp
                            <i class="fas fa-search"></i>
                                    </button>
                                </div>
                                <asp:Label ID="lblSelectEmpMsg" runat="server" CssClass="error-message" />


                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Button ID="btnList" runat="server" Text="Back To List"
                                    CssClass="btn btn-primary float-end" BackColor="Black" OnClick="btnList_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblECM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblEmployeeCode" runat="server" CssClass="form-label" Text="Employee Code" />
                                <asp:TextBox ID="txtEmpCode" runat="server" Width="450" CssClass="form-control" MaxLength="4"
                                    Enabled="false" />
                                <asp:Label ID="lblEmpCodeMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblEmployeeM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblEmployeeName" runat="server" CssClass="form-label" Text="Employee Name" />
                                <asp:DropDownList ID="ddlEmployeeName" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="ddlEmployeeNameMsg" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblIDM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblInDate" runat="server" Text="In Date" CssClass="form-label" />
                                <asp:TextBox ID="txtInDate" runat="server" type="Date" PlaceHolder="In Date"
                                    CssClass="form-control" Width="450" class="form-control" MaxLength="13" AutoPostBack="true" OnTextChanged="txtInDate_TextChanged"/>
                                <asp:Label ID="lblInDateMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblODM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblOutDate" runat="server" Text="Out Date" CssClass="form-label" />
                                <asp:TextBox ID="txtOutDate" runat="server" type="Date" PlaceHolder="Out Date"
                                    CssClass="form-control" Width="450" MaxLength="13" AutoPostBack="true"
                                    OnTextChanged="txtOutDate_TextChanged" />
                                <asp:Label ID="lblOutDateMsg" runat="server" CssClass="error-message" />
                            </div>

                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblITM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblintime" runat="server" Text="In Time" CssClass="form-label" />
                                <asp:TextBox ID="txtInTime" runat="server" PlaceHolder="In Time"
                                    CssClass="form-control" Width="450" class="form-control" TextMode="Time" Text=""/>
                                <asp:Label ID="lblInTimeMsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblOTM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblouttime" runat="server" Text="Out Time" CssClass="form-label" />
                                <asp:TextBox ID="txtOutTime" runat="server" PlaceHolder="Out Time"
                                    CssClass="form-control" Width="450" class="form-control" TextMode="Time" AutoPostBack="true"
                                    OnTextChanged="txtOutTime_TextChanged" />
                                <asp:Label ID="lblOuttimeMsg" runat="server" CssClass="error-message" />
                            </div>
                        </div>
                    </div>

                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div><asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                    CssClass="form-control" Width="450" class="form-control">
                                    <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                </asp:DropDownList></div>
                                <div><asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" /></div>
                            </div>
                            <div class="col-sm-6 col-md-6" runat="server" id="divchkisOff">                                
                                <br>
                                <asp:CheckBox ID="chkisOff" runat="server" AutoPostBack="true" OnCheckedChanged="chkisOff_CheckedChanged"/>
                                &nbsp<asp:Label ID="lblIsOff" runat="server" CssClass="form-label" Text="Is Off"/>
                            </div>
                        </div>
                    </div>


                    <div class="mt-2">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Save"  OnClientClick="return validateForm(this);"  OnClick="btnSave_Click" />
                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Clear" OnClick="btnClear_Click" />
                        <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" />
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
