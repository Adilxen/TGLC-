<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AddAdvanceForm.aspx.cs"
    Inherits="Salon_Portal.AddAdvanceForm" %>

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
            $("#<%= ddlApproval.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlpaymentmode.ClientID %>").select2({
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


    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlApproval.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlpaymentmode.ClientID %>").select2({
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

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">

    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlbranch.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
                $("#<%= ddlApproval.ClientID %>").select2({
                    placeholder: "Please Select",
                    allowClear: true
                });
                $("#<%= ddlpaymentmode.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        }

        // Initialize Select2 on document ready
        $(document).ready(function () {
            initializeSelect2();
        });
    </script>


    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Advance"></asp:Label></h1>
        </div>        
        <hr />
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
                                        <asp:Button ID="btnreset1" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnreset1_Click" />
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
                                    </div>
                                    <div class="modal-footer">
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
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblAdvanceamount" runat="server" Text="Advance Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtAdvanceamount" runat="server" CssClass="form-control" Width="450"
                                    onkeypress="return isNumeric(event)" MaxLength="5" AutoPostBack="true" OnTextChanged="txtAdvanceamount_TextChanged" />
                                <asp:Label ID="lbladvamtMessage" runat="server" Text="Please Insert Amount" ForeColor="Red"
                                    Font-Bold="true" Visible="false" />
                            </div>

                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblApprovalperson" runat="server" Text="Approval Person" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlApproval" runat="server" CssClass="form-control" Width="450">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblapprovalMessage" runat="server" Text="Please Select Approval Person"
                                        ForeColor="Red"
                                        Font-Bold="true" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblPaymentmode" runat="server" Text="Payment Mode" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value="0" />
                                        <asp:ListItem Text="Cash" Value="1" />
                                        <asp:ListItem Text="Bank" Value="2" />
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblmodeMessage" runat="server" Text="Please Payment Mode" ForeColor="Red"
                                        Font-Bold="true" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="mt-3">
                        <asp:FileUpload ID="fupImage" runat="server" Text="Choose Image" title="Allowed File Types: JPEG, PNG, JPG, IMG, DOC, DOCX, PDF" />
                        <asp:Button ID="btnImageUpload" Text="Upload" runat="server" OnClick="btnImageUpload_Click" />
                        <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                        <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                        <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />
                    </div>
                    <div class="mt-3">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save" BackColor="Black"
                            OnClick="btnSave_Click" />
                        <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                            BackColor="Black" OnClick="btnReset_Click" />
                        <asp:Label ID="lblMsg" runat="server" Font-Bold="true" Text="" />
                        <asp:Label ID="lblerror" runat="server" CssClass="error-message" />
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnImageUpload" />
                </Triggers>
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
            $("#<%= ddlApproval.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlpaymentmode.ClientID %>").select2({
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
