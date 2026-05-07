<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ProductApproval.aspx.cs" Inherits="Salon_Portal.ProductApproval" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Products Approval</h1>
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
                        <div>

                            <div style="margin-top: 30px; text-align: center">
                                <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                            </div>

                            <div class="gridview-scroll">
                                <asp:GridView runat="server" ID="grdProduct" HorizontalAlign="Center" AutoGenerateColumns="false"
                                    CssClass="table table-striped" HeaderStyle-CssClass="bg-light sticky-top" DataKeyNames="Product_Id" OnRowCommand="grdProduct_RowCommand">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnProductId" runat="server" Value='<%# Eval("Product_Id") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Product Name" DataField="Product_Name" />
                                        <asp:BoundField HeaderText="Product Description" DataField="Product_Description" />
                                        <asp:BoundField HeaderText="Product Brand" DataField="Brand_Name" />
                                        <asp:BoundField HeaderText="Product Category" DataField="Category_Name" />
                                        <asp:CommandField ButtonType="Button" ShowEditButton="true" EditText="Update" HeaderText="Update" ControlStyle-CssClass="btn btn-primary" ControlStyle-BackColor="Black" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </form>
        </div>
    </div>
</asp:Content>
