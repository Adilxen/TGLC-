<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="FeedbackForm.aspx.cs" Inherits="Salon_Portal.FeedbackForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Feed Back Form"></asp:Label></h1>
            <hr />
        </div>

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
            <%-- Trying Modal for Lookup Start --%>
            <!-- Button trigger modal -->
            <!-- Modal -->
            <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false"
                tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">Customers</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div>
                                        <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                        <asp:DropDownList ID="drpsearchby" runat="server">
                                            <asp:ListItem Text="Please Select" Value="0" />
                                            <asp:ListItem Text="Customer Code" Value="1" />
                                            <asp:ListItem Text="Customer Name" Value="2" />
                                            <asp:ListItem Text="Customer Phone No" Value="3" />
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtSearch" runat="server" />
                                        <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                            Style="background-color: black" UseSubmitBehavior="false" OnClick="btnSearch_Click" />
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                            Style="background-color: black;" OnClick="btnReset_Click" />
                                        <div style="margin-top: 30px; text-align: center">
                                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="No Record Found" CssClass="error-message" />
                                        </div>
                                        <div class="gridview-scroll">
                                            <asp:GridView runat="server" ID="grdCustomer" HorizontalAlign="Center" AutoGenerateColumns="false"
                                                CssClass="table table-striped" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="DarkGray"
                                                HeaderStyle-CssClass="sticky-top" DataKeyNames="Customer_Id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="chkSelect" runat="server" CssClass="form-check" OnCheckedChanged="chkSelect_CheckedChanged" AutoPostBack="true" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnCustomerId" runat="server" Value='<%# Eval("Customer_Id") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Code">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustCode" runat="server" Text='<%# Eval("Customer_Code") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustName" runat="server" Text='<%# Eval("Customer_Name") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Customer Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCustPhoneNo" runat="server" Text='<%# Eval("Mobile_No") %>' />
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
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div align="Right">
                                <asp:Button ID="btnList" runat="server" Text="Back To List"
                                    CssClass="btn btn-primary float-end" BackColor="Black" />
                            </div>
                        </div>
                    </div>
                    <div class="mb-3 form-group mt-3">
                        <div class="row">
                            <div class="col-sm-6 col-md-6">
                                <br />
                                <div class="input-group" style="width: 491px">
                                    <button type="button" class="btn btn-primary bg-black" data-bs-toggle="modal" data-bs-target="#staticBackdrop" runat="server" id="btnLookup">
                                        Select Customer &nbsp
                            <i class="fas fa-search"></i>
                                    </button>
                                </div>

                            </div>

                            <div class="col-sm-6 col-md-6" runat="server">
                                <asp:Label ID="lblBM" runat="server" Font-Bold="true" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" />
                                <div>
                                    <asp:DropDownList ID="ddlbranch" runat="server" PlaceHolder="Branch" Enabled="false"
                                        CssClass="form-control" Width="450" class="form-control">
                                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="lblBranchErrMsg" runat="server" CssClass="error-message" />
                                </div>
                            </div>

                            <div class="mb-3 form-group mt-3">
                                <div class="row">

                                    <div class="col-sm-6 col-md-6">
                                        <asp:Label ID="lblRC" runat="server" CssClass="text-danger" Text="*" />
                                        <asp:Label ID="lblCustomerPhone" runat="server" CssClass="form-label" Text="Phone No" />
                                        <asp:TextBox ID="txtPhone" runat="server" Width="450" CssClass="form-control" MaxLength="13"  Enabled="false"  AutoPostBack="true"/>
                                        <asp:Label ID="lblPhoneMsg" runat="server" CssClass="error-message" />
                                    </div>

                                    <div class="col-sm-6 col-md-6">
                                        <asp:Label ID="lblCustomerM" runat="server" CssClass="text-danger" Text="*" />
                                        <asp:Label ID="lblCustomerName" runat="server" CssClass="form-label" Text="Customer Name" />
                                        <asp:TextBox ID="txtCustomerName" runat="server" Width="450" CssClass="form-control" Enabled="false" AutoPostBack="true" />
                                        <asp:Label ID="lblCustomerNameMsg" runat="server" CssClass="error-message" />
                                    </div>
                                </div>
                            </div>

                            <div class="mb-3 form-group mt-3">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblq1" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblquestion1" runat="server" CssClass="form-label" Text="Question 1" />
                                    <asp:TextBox ID="txtquestion1" runat="server" Width="450" CssClass="form-control"  Enabled="false" Text="Sir How Is Our Salon Enviroment" />
                                    <asp:Label ID="lblq1Msg" runat="server" CssClass="error-message" />
                                </div>

                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lbla1" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblans1" runat="server" CssClass="form-label" Text="Q1 Rating" />
                                    <asp:DropDownList ID="ddlans1" runat="server" CssClass="form-control" Width="450">
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:Label ID="lblans1Msg" runat="server" CssClass="error-message" />
                                </div>
                            </div>

                            <div class="mb-3 form-group mt-3">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblq2" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblquestion2" runat="server" CssClass="form-label" Text="Question 2" />
                                    <asp:TextBox ID="txtquestion2" runat="server" Width="450" CssClass="form-control"  Enabled="false" Text="Sir How Is Our Services" />
                                    <asp:Label ID="lblq2Msg" runat="server" CssClass="error-message" />
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lbla2" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblans2" runat="server" CssClass="form-label" Text="Q2 Rating" />
                                    <asp:DropDownList ID="ddlans2" runat="server" CssClass="form-control" Width="450" >
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:Label ID="lblans2Msg" runat="server" CssClass="error-message" />
                                </div>
                            </div>

                            <div class="mb-3 form-group mt-3">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblq3" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblquestion3" runat="server" CssClass="form-label" Text="Question 3" />
                                    <asp:TextBox ID="txtquestion3" runat="server" Width="450" CssClass="form-control"  Enabled="false" Text="Sir In How Many Days You Take Service Again?" />
                                    <asp:Label ID="lblq3Msg" runat="server" CssClass="error-message" />
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lbla3" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblans3" runat="server" CssClass="form-label" Text="Ans 3" />
                                    <asp:TextBox ID="txtans3" runat="server" Width="450" CssClass="form-control"  Text="" />
                                    <asp:Label ID="lblans3Msg" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                            <asp:Panel ID="pnlQuestion4" runat="server" Visible="false">
                            <div class="mb-3 form-group mt-3">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lblq4" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblquestion4" runat="server" CssClass="form-label" Text="Question 4" />
                                    <asp:TextBox ID="txtquestion4" runat="server" Width="450" CssClass="form-control"  Enabled="false" Text="Sir If You Want We Schedule Your Next Appointment?" />
                                    <asp:Label ID="lblq4Msg" runat="server" CssClass="error-message" />
                                </div>
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="lbla4" runat="server" CssClass="text-danger" Text="*" />
                                    <asp:Label ID="lblans4" runat="server" CssClass="form-label" Text="Q4 Rating" />
                                    <asp:DropDownList ID="ddlans4" runat="server" CssClass="form-control" Width="450" >
                                        <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:Label ID="lblans4Msg" runat="server" CssClass="error-message" />
                                </div>
                            </div>
                                </asp:Panel>
                            <div class="mb-3 form-group mt-3">
                                <asp:Label ID="lbldes1" runat="server" CssClass="text-danger" Text="*" />
                                <asp:Label ID="lbldetaildes" runat="server" CssClass="form-label" Text="Details" />
                                <asp:TextBox ID="txtLongText" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" Width="100%"
                                    Placeholder="Enter your detailed feedback here..."> </asp:TextBox>
                                <asp:Label ID="lbldetailmsg" runat="server" CssClass="error-message" />
                            </div>

                            <div class="mt-2">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    Text="Save" OnClick="btnSave_Click" />
                                <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    Text="Clear" OnClick="btnClear_Click" />
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="true" />
                            </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
</asp:Content>
