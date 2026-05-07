<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="InsertDealFrom.aspx.cs"
    Inherits="Salon_Portal.InserDealFrom" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview-scroll {
            height: 415px;
            overflow: auto;
            position: relative;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= drpDeal.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= drpService.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
    <script>
<%--This Script is Approved for Price MASKED EDITOR--%>
        function validatePrice(event) {
            var priceTextBox = document.getElementById('<%= txtDealPrice.ClientID %>');
            var keyCode = event.which ? event.which : event.keyCode;
            var cursorPosition = priceTextBox.selectionStart;
            var currentValue = priceTextBox.value;

            // Allow only numeric digits, backspace, and period
            if ((keyCode >= 48 && keyCode <= 57) || keyCode === 8 || keyCode === 46) {
                // Check if the period (dot) has already been entered
                if (currentValue.indexOf('.') !== -1 && keyCode === 46) {
                    event.preventDefault();
                    return false;
                }

                // Restrict entering more than 7 digits before the dot
                if (currentValue.indexOf('.') === -1 && currentValue.length >= 7 && keyCode !== 8 && keyCode !== 46) {
                    event.preventDefault();
                    return false;
                }

                // Allow only 2 digits after the period
                if (currentValue.indexOf('.') !== -1) {
                    var parts = currentValue.split('.');
                    if (cursorPosition > currentValue.indexOf('.') && parts[1].length >= 2 && keyCode !== 8 && keyCode !== 46) {
                        event.preventDefault();
                        return false;
                    }
                }
            } else {
                event.preventDefault();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">
                <asp:Label runat="server" ID="lblheading" Text="Add Deal"></asp:Label></h1>
            <hr />
        </div>
        <div>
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
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div>
                            <asp:Button ID="btnAddmaster" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                Text="Add Deal" OnClick="btnAddmaster_Click" />
                        </div>
                        <div align="Right">
                            <asp:Button ID="btnList" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                Text="Back To List" OnClick="btnList_Click" />
                        </div>
                        <div id="masterpage" runat="server" visible="false">
                            <div class="form-group">
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lblDM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                        <asp:Label ID="lblDeal" runat="server" CssClass="form-label" Text="Deals" />
                                        <asp:TextBox ID="txtDeal" runat="server" CssClass="form-control" Width="400" PlaceHolder="Deal Name" MaxLength="50" />
                                        <asp:Label ID="lblDealMessage" runat="server" CssClass="error-message" Visible="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lblDPM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                        <asp:Label ID="lblDealPrice" runat="server" CssClass="form-label" Text="Deal Price" />
                                        <asp:TextBox ID="txtDealPrice" runat="server" CssClass="form-control" Width="400" PlaceHolder="Deal Price" MaxLength="10" onkeypress="return validatePrice(event)" />
                                        <asp:Label ID="lblDealPriceMessage" runat="server" CssClass="error-message" Visible="false" />
                                    </div>
                                    <div class="col-sm-4 col-md-4">
                                        <asp:Label ID="lblCM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                        <asp:Label ID="lblcat" runat="server" CssClass="form-label" Text="Deal Category" />
                                        <div>
                                            <asp:DropDownList ID="drpCat" runat="server" CssClass="form-control" Width="400">
                                            </asp:DropDownList>
                                        </div>
                                        <asp:Label ID="lblcatMessage" runat="server" CssClass="error-message" Visible="false" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-4 col-md-4">
                                        <br>
                                        <asp:CheckBox ID="chktype" runat="server" />
                                        &nbsp<asp:Label ID="lblDealType" runat="server" CssClass="form-label" Text="Monthly Deal" />
                                    </div>

                                    <div class="col-sm-4 col-md-4">
                                        <asp:FileUpload ID="fupImage" runat="server" Text="Choose Image" title="Allowed File Types: JPEG, PNG, JPG, IMG, DOC, DOCX, PDF" />
                                        <asp:Button ID="btnImageUpload" Text="Upload" runat="server" OnClick="btnImageUpload_Click" />
                                        <asp:Image ID="imgImage" runat="server" ImageUrl="" Width="80px" Height="80px" />
                                        <asp:HyperLink ID="ImageViewLink" runat="server" Visible="false" Target="_blank">View Image</asp:HyperLink>
                                        <asp:Label ID="lblimageMessage" runat="server" ForeColor="Red" Font-Bold="true" Text="" />
                                    </div>
                                </div>
                            </div>
                            <div class="mt-4">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    Text="Save" OnClick="btnSave_Click" />
                                <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    Text="Clear" OnClick="btnClear_Click" />
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="true" Text="" />
                            </div>
                        </div>
                        <h2 class="mt-1ss mt-4">Add Services in Deals</h2>
                        <div class="form-group">
                            <div class="row">
                                <div class="col-sm-4 col-md-4">
                                    <asp:Label ID="lblDDM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                    <asp:Label ID="lblDealDropdown" runat="server" CssClass="form-label" Text="Deals" />
                                    <div>
                                        <asp:DropDownList ID="drpDeal" runat="server" CssClass="form-control" Width="400" OnSelectedIndexChanged="drpDeal_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div>
                                        <asp:Label ID="lblDealDropMessage" runat="server" CssClass="error-message"
                                            Visible="false" />
                                    </div>
                                </div>
                                <div class="col-sm-4 col-md-4">
                                    <asp:Label ID="lblSM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                    <asp:Label ID="lblService" runat="server" CssClass="form-label" Text="Services" />
                                    <div>
                                        <asp:DropDownList ID="drpService" runat="server" CssClass="form-control" Width="400">
                                        </asp:DropDownList>
                                    </div>
                                    <div>
                                        <asp:Label ID="lblServiceMessage" runat="server" CssClass="error-message"
                                            Visible="false" />
                                    </div>
                                </div>
                                <div class="col-sm-4 col-md-4">
                                    <asp:Label ID="lblNM" runat="server" CssClass="text-danger" Text="*" Font-Bold="true" />
                                    <asp:Label ID="lblum" runat="server" CssClass="form-label" Text="No of Times" />
                                    <asp:TextBox ID="txtNum" runat="server" CssClass="form-control" Width="80" onkeypress="return(!(event.keyCode>=65) && event.keyCode != 32);" MaxLength="2" />
                                    <asp:Label ID="lblNumMessage" runat="server" CssClass="error-message" Visible="false" />
                                </div>
                            </div>
                        </div>
                        <div class="mt-3">
                            <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                Text="Add" OnClick="btnAdd_Click" />
                            <asp:Label ID="lblAddMessage" runat="server" CssClass="error-message" Visible="false" />
                        </div>
                        <div class="mt-3">
                            <asp:GridView ID="grdService" runat="server" HorizontalAlign="Center" AutoGenerateColumns="false"
                                CssClass="table table-striped" OnRowDeleting="grdService_RowDeleting">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnDealid" runat="server" Value='<%# Bind("Deal_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnServiceid" runat="server" Value='<%# Bind("Service_Id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDealName" runat="server" Text='<%# Eval("Deal_Name") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Service Name" DataField="Service_Name" />
                                    <asp:BoundField HeaderText="No of Times" DataField="No_of_Times" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" />
                                    <asp:CommandField ButtonType="Button" ShowDeleteButton="true" ShowHeader="true" HeaderText="Action" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
                                </Columns>
                            </asp:GridView>
                            <div class="mt-2">
                                <asp:Button ID="btnSaveSer" runat="server" Text="Save" CssClass="btn btn-primary"
                                    BackColor="Black" OnClick="btnSaveSer_Click" />
                                <asp:Button ID="btnClear2" runat="server" CssClass="btn btn-primary" BackColor="Black"
                                    Text="Clear" OnClick="btnClear2_Click" />
                                <asp:Label ID="lblSaveSerMessage" runat="server" Text="" Font-Bold="true" />
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnImageUpload" />
                    </Triggers>
                </asp:UpdatePanel>
            </form>
        </div>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= drpDeal.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= drpService.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= drpCat.ClientID %>").select2({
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
