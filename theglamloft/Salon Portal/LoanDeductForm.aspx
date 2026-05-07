<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="LoanDeductForm.aspx.cs" Inherits="Salon_Portal.LoanDeductForm" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlbranch.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <%--<div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Loan Deduction"></asp:Label></h1>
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
                                        <div class="gridview-scroll" >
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
                                                     <asp:TemplateField HeaderText="Loan Amount" Visible ="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLoanAmount" runat="server" Text='<%# Eval("Loan_Amount") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remaining Loan" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRemainingLoan" runat="server" Text='<%# Eval("Remaining_Loan") %>' />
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
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Loan Deduction"></asp:Label></h1>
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
                                <asp:Label ID="lblLAM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblLoanAmount" runat="server" Text="Loan Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtLoanAmount" runat="server" CssClass="form-control"
                                    Width="450" MaxLength="10" Enabled="false" />
                                <asp:Label ID="lblLoanAmountMsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblRAM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblRemainAmt" runat="server" Text="Remaining Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtRemainAmount" runat="server" CssClass="form-control"
                                    Width="450" MaxLength="10" Enabled="false" />
                                <asp:Label ID="lblRemainAmtMsg" runat="server" CssClass="error-message" />
                            </div>
                            
                        </div>
                    </div>
                  
                              
                     <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblDAM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblDeductionAmount" runat="server" Text="Deduction Amount" CssClass="form-label" />
                                <asp:TextBox ID="txtDeductionAmount" runat="server" CssClass="form-control" Width="450"
                                    MaxLength="10" Enabled="false" AutoPostBack="true" OnTextChanged="txtDeductionAmount_TextChanged"/>
                                <asp:Label ID="lblDeductionAmountMsg" runat="server" CssClass="error-message" />
                            </div>
                            <div class="col-sm-6 col-md-6">
                                <asp:Label ID="lblNIM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblNOI" runat="server" Text="No of Installments" CssClass="form-label" />
                                <asp:TextBox ID="txtNoofInstall" runat="server" CssClass="form-control" Width="450"
                                    Enabled="false" />
                                <asp:Label ID="lblNoofInstallMsg" runat="server" CssClass="error-message" />
                            </div>
                            
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblBM" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div><asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                    CssClass="form-control" Width="450" class="form-control">
                                    <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                </asp:DropDownList></div>
                                <div><asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" /></div>
                            </div>
                        </div>
                    </div>
                    <div class="mt-2">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Save" OnClientClick="return validateForm(this);" OnClick="btnSave_Click"/>
                        <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                            Text="Clear" OnClick="btnClear_Click"/>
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
