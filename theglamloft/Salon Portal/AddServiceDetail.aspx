<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="AddServiceDetail.aspx.cs" Inherits="Salon_Portal.AddServiceDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .gridview-scroll {
            height: 280px;
            overflow: auto;
            position: relative;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#<%= ddlservice.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlgender.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlproduct.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1"><asp:Label runat="server" ID="lblheading" Text="Add Service Detail"></asp:Label></h1>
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
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>

            <div class="form-group">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <div align="Right">
                            <asp:Button ID="btnList" runat="server" Text="Back To List"
                                CssClass="btn btn-primary" BackColor="Black" OnClick="btnList_Click" />
                        </div>
                    </div>
                </div>
            </div>


            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblSM" runat="server" Font-Bold="true" CssClass="text-danger" AssociatedControlID="ddlservice"
                            Text="*" />
                        <asp:Label ID="serviceLabel" runat="server" Text="Service" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlservice" runat="server" PlaceHolder="Service"
                                CssClass="form-control" Width="450" class="form-control" OnSelectedIndexChanged="ddlservice_SelectedIndexChanged"
                                AutoPostBack="true">
                                <asp:ListItem Text="Please Select" Value=""></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <%--<div><asp:CompareValidator ID="cvService" runat="server" ControlToValidate="ddlservice" Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a Service" ValidationGroup="VgAddSPForm" CssClass="error-message" EnableClientScript="False" /></div>--%>
                        <asp:Label ID="lblserviceErr" runat="server" CssClass="error-message" Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblDM" runat="server" CssClass="text-danger" AssociatedControlID="txtDuration"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblDuration" runat="server" Text="Service Duration (mins)" CssClass="form-label" />
                        <asp:TextBox ID="txtDuration" runat="server" PlaceHolder="Service Duration" onkeypress="return(!(event.keyCode>=58) && event.keyCode != 32 && !(event.keyCode<=47));"
                            CssClass="form-control" Width="450" MaxLength="3" />
                        <asp:RequiredFieldValidator ID="rfvDuration" runat="server" ControlToValidate="txtDuration"
                            CssClass="error-message" ErrorMessage="Please Enter Duration of Service in Minutes"
                            ValidationGroup="VgAddSPForm" EnableClientScript="False" />
                    </div>
                </div>
            </div>

            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblGM" runat="server" Font-Bold="true" CssClass="text-danger"
                            AssociatedControlID="ddlgender" Text="*" />
                        <asp:Label ID="lblGender" runat="server" Text="Service For" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlgender" runat="server" PlaceHolder="Service
                For"
                                CssClass="form-control" Width="450">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <%--                        <div><asp:CompareValidator ID="cvgender" runat="server" ControlToValidate="ddlgender"
                Operator="NotEqual" Type="Integer" ValueToCompare="0" ErrorMessage="Please Select a gender" ValidationGroup="VgAddSPForm" CssClass="error-message" EnableClientScript="False"
                /></div>--%>
                        <asp:Label ID="lblgenderErr" runat="server" CssClass="error-message" Text="" />
                    </div>

                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblproduct" runat="server" Text="Product" CssClass="form-label" />
                        <div>
                            <asp:DropDownList ID="ddlproduct" runat="server" PlaceHolder="Product"
                                CssClass="form-control" Width="450" OnSelectedIndexChanged="ddlproduct_SelectedIndexChanged"
                                AutoPostBack="true">
                                <asp:ListItem Text="Please Select" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div>
                            <asp:Label ID="lblproductErr" runat="server" CssClass="error-message" AssociatedControlID="ddlproduct"
                                Text="" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="form-group mt-0">
                <div class="row">
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblNoofUsage" runat="server" Text="No of Usage" CssClass="form-label" />
                        <asp:TextBox ID="txtNoofUsage" runat="server" PlaceHolder="No of Usage"
                            onkeypress="return(!(event.keyCode>=58) && event.keyCode != 32 && !(event.keyCode<=47));"
                            CssClass="form-control" Width="450" MaxLength="2" ReadOnly="true" />
                        <%--                        <asp:CompareValidator ID="cvNoOfUsage" runat="server" ControlToValidate="txtNoofUsage"
                            Operator="NotEqual" ValueToCompare="0" Type="Integer" ErrorMessage="Please Enter
            Valid No of Usage" ValidationGroup="VgAddSPForm" CssClass="error-message" />--%>
                        <asp:Label ID="lblusageerror" runat="server" CssClass="error-message" Text="" />
                    </div>
                    <div class="col-sm-6 col-md-6">
                        <asp:Label ID="lblStepsM" runat="server" CssClass="text-danger" AssociatedControlID="txtSteps"
                            Text="*" Font-Bold="true" />
                        <asp:Label ID="lblSteps" runat="server" Text="Steps" CssClass="form-label" />
                        <asp:TextBox ID="txtSteps" runat="server" PlaceHolder="Steps"
                            CssClass="form-control" Width="450" MaxLength="280" />
                        <asp:RequiredFieldValidator ID="rfvSteps" runat="server" ControlToValidate="txtSteps"
                            CssClass="error-message" ErrorMessage="Please Enter Steps" ValidationGroup="VgAddSPForm"
                            EnableClientScript="False" />
                    </div>
                </div>
            </div>


            <div align="Left">
                <asp:Button ID="btnAdd" runat="server" Text="Add"
                    CssClass="btn btn-primary" BackColor="Black" ValidationGroup="VgAddSPForm"
                    OnClick="btnAdd_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="btn btn-primary" BackColor="Black" OnClick="btnClear_Click" />
                <asp:CustomValidator ID="dtValidatorService" runat="server" CssClass="error-message"
                    ErrorMessage="Service and Product Mapping Already Exist" OnServerValidate="dtValidatorService_ServerValidate"
                    ValidationGroup="VgAddRWForm" EnableClientScript="False" Display="None"></asp:CustomValidator>
            </div>
            <div class="gridview-scroll" runat="server" id="recipeMasterdiv">
                <asp:GridView runat="server" ID="grdServiceProduct" HorizontalAlign="Center"
                    AutoGenerateColumns="false"
                    CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top"
                    OnRowDeleting="grdServiceProduct_RowDeleting" DataKeyNames="Service_Id, Product_Id">
                    <Columns>
                        <asp:TemplateField HeaderText="RecipeMaster_Id" Visible="false">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hdnRecipeMasterId" Value='<%#
            Eval("RecipeMaster_Id") %>' />
                                <asp:HiddenField runat="server" ID="hdnRecipeDetailId" Value='<%#
            Eval("RecipeDetail_Id") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Service Id" DataField="Service_Id" Visible="false" />
                        <asp:BoundField HeaderText="Service Name" DataField="Service_Name" Visible="false" />
                        <asp:BoundField HeaderText="Product Id" DataField="Product_Id" Visible="false" />
                        <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                        <asp:BoundField HeaderText="No of Usage" DataField="No_of_Usage" HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="right-header" />
                        <asp:BoundField HeaderText="Steps" DataField="Steps" />
                        <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-CssClass="center-header">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn
            btn-primary"
                                    BackColor="Black" CommandName="Delete" OnClientClick="return confirm('Are
            you sure you want to delete this Service Detail?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div align="Left">
                <div runat="server" id="btnSavediv">
                    <asp:Button ID="btnSave" runat="server" Text="Save"
                        CssClass="btn btn-primary" BackColor="Black" OnClick="btnSave_Click" ValidationGroup="checkAddDetails" />
                </div>
                &nbsp&nbsp<asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large"
                    Visible="false" />
                <asp:CustomValidator ID="dtValidatorAddDetail" runat="server" CssClass="error-message"
                    ErrorMessage="Please Add Details" OnServerValidate="dtValidatorAddDetail_ServerValidate"
                    ValidationGroup="checkAddDetails" EnableClientScript="False" Display="None"></asp:CustomValidator>
            </div>
                        </ContentTemplate>
                </asp:UpdatePanel>
        </form>
    </div>
    <script type="text/javascript">
        // Define the function to initialize Select2
        function initializeSelect2() {
            $("#<%= ddlservice.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlgender.ClientID %>").select2({
                placeholder: "Please Select",
                allowClear: true
            });
            $("#<%= ddlproduct.ClientID %>").select2({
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
