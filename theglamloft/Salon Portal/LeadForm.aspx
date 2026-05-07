<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LeadForm.aspx.cs" Inherits="Salon_Portal.LeadForm" MasterPageFile="~/Site1.Master" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        .error {
            color: red;
            font-size: 14px;
        }

        .success {
            color: green;
            font-weight: bold;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Lead Form"></asp:Label>
            </h1>
            <hr />
        </div>

        <form runat="server" class="">

            <!-- Name + Phone -->
            <div class="mb-3 form-group mt-3">
                <div class="row">
                    <!-- Name -->
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblStarName" runat="server" CssClass="text-danger" Text="*" />
                        <asp:Label ID="lblName" runat="server" CssClass="form-label" Text="Name" />
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Width="520" />
                        <asp:Label ID="lblNameError" runat="server" CssClass="error"></asp:Label>
                    </div>

                    <!-- Phone -->
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="LblMob" runat="server" Text="Mobile Number" CssClass="form-label" />
                        <asp:TextBox ID="txtMobNo" runat="server" CssClass="form-control" Width="450" MaxLength="13" Text="+92" />
                        <asp:Label ID="lblPhoneError" runat="server" CssClass="error"></asp:Label>
                    </div>
                </div>
            </div>

            <!-- Message + Medium -->
            <div class="row">
                <div class="col-sm-6 col-md-6">
                    <label for="message">Message:</label>
                    <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                    <asp:Label ID="lblMessageError" runat="server" CssClass="error"></asp:Label>
                </div>

                <div class="col-sm-6 col-md-6">
                    <asp:Label ID="lblMedium" runat="server" CssClass="form-label" Text="Medium" />
                    <asp:DropDownList ID="ddlMedium" runat="server" CssClass="form-control" Width="450">
                        <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                        <asp:ListItem Text="WhatsApp" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Facebook" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Instagram" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Snapchat" Value="4"></asp:ListItem>

                    </asp:DropDownList>
                    <asp:Label ID="lblMediumError" runat="server" CssClass="error"></asp:Label>
                </div>
            </div>

            <!-- Buttons -->
            <div class="mt-2">
                <asp:Button ID="submitButton" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="clearButton" runat="server" CssClass="btn btn-primary" BackColor="Black"
                    Text="Clear" OnClick="btnClear_Click" />
            </div>

            <div class="mt-2">
                <asp:Label ID="statusLabel" runat="server"></asp:Label>
            </div>
        </form>
    </div>

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var txtMobNo = document.getElementById('<%= txtMobNo.ClientID %>');
            var btnSave = document.getElementById('<%= submitButton.ClientID %>');
            var btnClear = document.getElementById('<%= clearButton.ClientID %>');

            var lblNameError = document.getElementById('<%= lblNameError.ClientID %>');
            var lblPhoneError = document.getElementById('<%= lblPhoneError.ClientID %>');
            var lblMessageError = document.getElementById('<%= lblMessageError.ClientID %>');
            var lblMediumError = document.getElementById('<%= lblMediumError.ClientID %>');
            var statusLabel = document.getElementById('<%= statusLabel.ClientID %>');

            // Force +92 in phone input
            txtMobNo.addEventListener("focus", function () {
                if (!txtMobNo.value.startsWith("+92")) {
                    txtMobNo.value = "+92";
                }
            });

            txtMobNo.addEventListener("input", function () {
                if (!txtMobNo.value.startsWith("+92")) {
                    txtMobNo.value = "+92" + txtMobNo.value.replace(/^\+92/, "").replace(/\D/g, "");
                } else {
                    txtMobNo.value = "+92" + txtMobNo.value.substring(3).replace(/\D/g, "");
                }
            });

            txtMobNo.addEventListener("paste", function (e) {
                e.preventDefault();
                var text = (e.clipboardData || window.clipboardData).getData("text");
                text = text.replace(/\D/g, "");
                txtMobNo.value = text.startsWith("92") ? "+" + text : "+92" + text;
            });

            // Save button click validation
            btnSave.addEventListener("click", function (event) {
                var name = document.getElementById('<%= txtName.ClientID %>').value.trim();
                var phone = txtMobNo.value.trim();
                var message = document.getElementById('<%= txtMessage.ClientID %>').value.trim();
                var medium = document.getElementById('<%= ddlMedium.ClientID %>').value;

                // Reset errors
                lblNameError.innerText = "";
                lblPhoneError.innerText = "";
                lblMessageError.innerText = "";
                lblMediumError.innerText = "";
                statusLabel.innerText = "";
                statusLabel.className = "";

                var valid = true;
                var phoneRegex = /^\+92\d{10}$/;

                if (!name) { lblNameError.innerText = "Name is required."; valid = false; }
                if (!phoneRegex.test(phone)) { lblPhoneError.innerText = "Format: +92xxxxxxxxxxx"; valid = false; }
                if (!message) { lblMessageError.innerText = "Message is required."; valid = false; }
                if (!medium) { lblMediumError.innerText = "Please select medium."; valid = false; }

                if (!valid) {
                    event.preventDefault(); // stop server call if validation fails
                    statusLabel.className = "error";
                    statusLabel.innerText = "Please fix errors above.";
                } else {
                    statusLabel.className = "success";
                    statusLabel.innerText = "Submitting...";
                }
            });

            // Clear button click
            btnClear.addEventListener("click", function (event) {
                document.getElementById('<%= txtName.ClientID %>').value = "";
                txtMobNo.value = "+92";
                document.getElementById('<%= txtMessage.ClientID %>').value = "";
                document.getElementById('<%= ddlMedium.ClientID %>').value = "";
                statusLabel.innerText = "";
                lblNameError.innerText = "";
                lblPhoneError.innerText = "";
                lblMessageError.innerText = "";
                lblMediumError.innerText = "";
            });
        });
    </script>
</asp:Content>
