<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AssignEmployee.aspx.cs" Inherits="Salon_Portal.AssignEmployee" Async="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function enforcePlus92(input) {
            // Always start with +92
            if (!input.value.startsWith("+92")) {
                input.value = "+92";
            }

            // Prevent cursor before +92
            if (input.selectionStart < 3) {
                input.setSelectionRange(3, 3);
            }
        }

        function allowOnlyPhoneDigits(e) {
            let input = e.target;
            let key = e.key;

            // Allow backspace, arrows, delete
            const allowedKeys = ["Backspace", "ArrowLeft", "ArrowRight", "Delete"];

            if (!/[0-9]/.test(key) && !allowedKeys.includes(key)) {
                e.preventDefault();
                return;
            }

            // Prevent editing before +92
            if (input.selectionStart < 3) {
                e.preventDefault();
            }
        }

        function initPlus92(input) {
            if (input.value === "" || !input.value.startsWith("+92")) {
                input.value = "+92";
            }
        }

        function validatePhone(sender, args) {
            const val = args.Value;
            if (val.trim() === "+92") {
                args.IsValid = false;
            } else {
                args.IsValid = true;
            }
        }

        // Optional: Initialize on page load
        window.onload = function () {
            const phoneInput = document.getElementById('<%= txtCustomerPhone.ClientID %>');
            if (phoneInput) {
                initPlus92(phoneInput);
                phoneInput.addEventListener("focus", () => initPlus92(phoneInput));
            }
        };
    </script>

    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = evt.which || evt.keyCode;
            return (charCode >= 48 && charCode <= 57);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Assign Employee"></asp:Label>
            </h1>
        </div>
        <hr />
        <form runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

            <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="0">
                <ProgressTemplate>
                    <div class="modal" id="modal">
                        <div class="center">
                            <img src="Images_Server/Loader.gif" />
                        </div>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                    <!-- Dropdown Mode -->
                    <div class="form-group mb-3">
                        <label for="ddlMode">Select Mode:</label>
                        <asp:DropDownList ID="ddlMode" runat="server" CssClass="form-control" AutoPostBack="true" Width="450" OnSelectedIndexChanged="ddlMode_SelectedIndexChanged">
                            <asp:ListItem Text="Barcode" Value="1" />
                            <asp:ListItem Text="Manual" Value="2" />
                        </asp:DropDownList>
                    </div>

                    <!-- Barcode + Branch side by side -->
                    <div class="form-group mb-3 row">
                        <div class="col-md-6">
                            <label for="txtBarcode">Barcode:</label>
                            <asp:TextBox ID="txtBarcode" runat="server" CssClass="form-control" Width="450" AutoPostBack="true" OnTextChanged="txtBarcode_TextChanged" />
                            <asp:RequiredFieldValidator ID="rfvBarcode" runat="server" ControlToValidate="txtBarcode"
                                ErrorMessage="Barcode is required" ForeColor="Red" Display="Dynamic" />

                        </div>
                        <div class="col-md-6">
                            <label for="ddlBranch">Branch:</label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control" Enabled="false" Width="450">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- Customer Info Row -->
                    <%--<asp:ScriptManager ID="ScriptManager2" runat="server" EnablePageMethods="true" />--%>
                    <div class="form-group mb-3 row">
                        <div class="col-md-4">
                            <label for="txtCustomerPhone">Customer Phone:</label>
                            <asp:TextBox ID="txtCustomerPhone" runat="server" CssClass="form-control" oninput="enforcePlus92(this)" onkeypress="allowOnlyPhoneDigits(event)" MaxLength="13" OnTextChanged="txtCustomerPhone_TextChanged" AutoPostBack="true" />
                            <asp:CustomValidator ID="cvPhone" runat="server" ControlToValidate="txtCustomerPhone"
                                ClientValidationFunction="validatePhone" ErrorMessage="Valid phone number required"
                                ForeColor="Red" Display="Dynamic" />
                        </div>

                        <div class="col-md-4">
                            <label for="txtCustomerName">Customer Name:</label>
                            <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvCustomerName" runat="server" ControlToValidate="txtCustomerName"
                                ErrorMessage="Customer name is required" ForeColor="Red" Display="Dynamic" />
                        </div>
                        <div class="col-md-4">
                            <label for="txtDate">Date:</label>
                            <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                            <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate"
                                ErrorMessage="Date is required" ForeColor="Red" Display="Dynamic" />
                        </div>
                    </div>

                    <!-- Service Person Dropdown -->
                    <div class="form-group mb-3">
                        <label for="ddlServicePerson">Select Service Person:</label>
                        <asp:DropDownList ID="ddlServicePerson" runat="server" CssClass="form-control" Width="450">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvServicePerson"
                            runat="server"
                            ControlToValidate="ddlServicePerson"
                            InitialValue="0"
                            ErrorMessage="Please select a service person"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </div>

                    <div align="Left">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" BackColor="Black" CausesValidation="true" OnClick="btnSave_Click"/>
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" />
                    </div>

                    <asp:GridView ID="gvQueList" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered"
                        DataKeyNames="Id">

                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="true" />
                            <asp:BoundField DataField="Customer_Name" HeaderText="Customer Name" ReadOnly="true" />
                            <asp:BoundField DataField="Customer_Phone" HeaderText="Customer Phone" ReadOnly="true" />
                            <asp:BoundField DataField="Service_Person_Name" HeaderText="Service Person" ReadOnly="true" />
                            <asp:BoundField DataField="Que_No" HeaderText="Que No" ReadOnly="true" />

                            <asp:TemplateField HeaderText="System Serial">
                                <ItemTemplate>
                                    <%# Eval("System_Serial") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>
</asp:Content>
