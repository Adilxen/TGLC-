<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DailyClosing.aspx.cs" Inherits="Salon_Portal.DailyClosing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        <div class="sticky-heading">
            <h1 class="mt-1">Daily Closing</h1>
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
                        <div class="mt-4">
                            <div class="row">
                                <div class="col-sm-6 col-md-6">
                                    <asp:Label ID="VoucherDate" runat="server" Text="Voucher Date" CssClass="form-label" />
                                    <asp:TextBox
                                        ID="dtVoucherDate"
                                        runat="server"
                                        type="Date"
                                        PlaceHolder="Voucher Date"
                                        CssClass="form-control"
                                        Width="450"
                                        MaxLength="13" />
                                </div>
                            </div>
                        </div>
                        <div>
                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lblcount" runat="server" Text="Count" CssClass="form-label" />
                                        <asp:TextBox ID="txtc1" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" OnTextChanged="txtc1_TextChanged" AutoPostBack="true" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lbldenomination" runat="server" Text="Denomination" CssClass="form-label" />
                                        <asp:TextBox ID="txtd1" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="5000" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lbltotal" runat="server" Text="Total" CssClass="form-label" />
                                        <asp:TextBox ID="txtt1" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc2" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc2_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd2" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="1000" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt2" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc3" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc3_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd3" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="500" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt3" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>

                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc4" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc4_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd4" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="100" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt4" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>

                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc5" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc5_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd5" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="50" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt5" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc6" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc6_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd6" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="20" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt6" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc7" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc7_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd7" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="10" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt7" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc8" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc8_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd8" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="5" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt8" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc9" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc9_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd9" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="2" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt9" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div class="mt-4">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtc10" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="4" onkeypress="return isNumeric(event)" AutoPostBack="true" OnTextChanged="txtc10_TextChanged" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtd10" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="1" Enabled="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:TextBox ID="txtt10" runat="server" CssClass="form-control" Placeholder="Enter value" MaxLength="20" Text="0" Enabled="false" />
                                    </div>
                                </div>
                            </div>


                            <div>
                                <asp:Label ID="lblerrMessage" runat="server" Text=""
                                    Font-Bold="true" ForeColor="Red" Visible="false" />

                                <asp:Label ID="lblMsg" runat="server" Font-Bold="true" Text="" />
                            </div>
                            <div class="mt-3">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save" BackColor="Black" OnClick="btnSave_Click" />
                                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-primary" Text="Reset"
                                    BackColor="Black" OnClick="btnReset_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </form>
        </div>
    </div>
</asp:Content>
