<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CustomerViewForm.aspx.cs" Inherits="Salon_Portal.CustomerViewForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        .filter-container {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-start;
            gap: 10px;
            margin-bottom: 15px;
        }
        .filter-group {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-wrap: wrap;
        }
        .filter-group label {
            margin-bottom: 0;
            white-space: nowrap;
        }
        .source-dropdown-container {
            position: relative;
            display: inline-block;
            z-index: 1050;
        }
        .source-dropdown-btn {
            min-width: 250px;
            text-align: left;
            background: white;
            border: 1px solid #ced4da;
            padding: 6px 12px;
            border-radius: 4px;
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .source-dropdown-btn .arrow {
            margin-left: 10px;
            font-size: 10px;
        }
        .source-dropdown-menu {
            display: none;
            position: absolute;
            top: calc(100% + 2px);
            left: 0;
            z-index: 1100;
            min-width: 250px;
            max-height: 250px;
            overflow-y: auto;
            background: white;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.2);
            padding: 10px;
        }
        .source-dropdown-menu.show {
            display: block;
        }
        /* ASP.NET CheckBoxList generates table with checkbox and label in same cell */
        .source-dropdown-menu table {
            width: 100%;
            border-collapse: collapse;
        }
        .source-dropdown-menu table tr {
            cursor: pointer;
        }
        .source-dropdown-menu table tr:hover {
            background-color: #f0f0f0;
        }
        .source-dropdown-menu table td {
            padding: 8px 6px;
            white-space: nowrap;
        }
        .source-dropdown-menu table td label {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            cursor: pointer;
            font-weight: normal;
            margin: 0;
        }
        .source-dropdown-menu input[type="checkbox"] {
            width: 16px;
            height: 16px;
            cursor: pointer;
            margin: 0;
            flex-shrink: 0;
        }
        .filter-container {
            position: relative;
            z-index: 1000;
            margin-bottom: 20px;
        }
        .gridview-scroll {
            position: relative;
            z-index: 1;
        }
        /* IsApp column center alignment - 6th column (including hidden column) */
        .gridview-scroll table th:nth-child(6),
        .gridview-scroll table td:nth-child(6) {
            text-align: center !important;
        }
        /* Edit column center alignment - 8th column */
        .gridview-scroll table th:nth-child(8),
        .gridview-scroll table td:nth-child(8) {
            text-align: center !important;
        }
        .btn-group-custom {
            display: flex;
            gap: 8px;
            align-items: center;
        }
        .btn-actions {
            margin-left: auto;
            display: flex;
            gap: 8px;
        }
        .pagination-row {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 10px;
            margin-top: 10px;
        }
        .pagination-row label {
            margin-bottom: 0;
        }
        @media (max-width: 768px) {
            .filter-container {
                flex-direction: column;
                align-items: stretch;
            }
            .filter-group {
                width: 100%;
            }
            .btn-actions {
                margin-left: 0;
                width: 100%;
                justify-content: flex-start;
            }
            .source-dropdown-btn {
                width: 100%;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="main">

    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Customers</h1>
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
                            document.querySelector('.modal').style.display = 'block';
                            document.querySelector('.center').style.display = 'block';
                        </script>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        
                        <%-- Filter Row --%>
                        <div class="filter-container">
                            <%-- Search By Dropdown --%>
                            <div class="filter-group">
                                <asp:Label ID="lblSearch" runat="server" Text="Search By" CssClass="form-label" />
                                <asp:DropDownList ID="drpSearchby" runat="server" CssClass="form-select" AutoPostBack="true" 
                                    OnSelectedIndexChanged="drpSearchby_SelectedIndexChanged" style="width: auto;">
                                    <asp:ListItem Text="Please Select" Value="0" Selected="True" />
                                    <asp:ListItem Text="Customer Code" Value="1" />
                                    <asp:ListItem Text="Customer Name" Value="2" />
                                    <asp:ListItem Text="Mobile No" Value="3" />
                                    <asp:ListItem Text="Registration Date" Value="4" />
                                    <asp:ListItem Text="IsApp" Value="5" />
                                    <asp:ListItem Text="Customer Source" Value="6" />
                                </asp:DropDownList>
                            </div>
                            
                            <%-- Text Search Box --%>
                            <div class="filter-group" id="divTextSearch" runat="server">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                                    style="width: 200px;" placeholder="Enter search text..." />
                            </div>
                            
                            <%-- Date Range Filter --%>
                            <div class="filter-group" id="divDateFilter" runat="server" visible="false">
                                <asp:Label ID="lblFromDate" runat="server" Text="From:" />
                                <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" CssClass="form-control" style="width: 150px;" />
                                <asp:Label ID="lblToDate" runat="server" Text="To:" />
                                <asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" CssClass="form-control" style="width: 150px;" />
                            </div>
                            
                            <%-- IsApp Filter --%>
                            <div class="filter-group" id="divIsAppFilter" runat="server" visible="false">
                                <asp:DropDownList ID="ddlIsApp" runat="server" CssClass="form-select" style="width: 120px;">
                                    <asp:ListItem Text="All" Value="-1" Selected="True" />
                                    <asp:ListItem Text="Yes" Value="1" />
                                    <asp:ListItem Text="No" Value="0" />
                                </asp:DropDownList>
                            </div>
                            
                            <%-- Source Filter (Multiple Select Dropdown) --%>
                            <div class="filter-group" id="divSourceFilter" runat="server" visible="false">
                                <div class="source-dropdown-container">
                                    <button type="button" class="source-dropdown-btn" onclick="toggleSourceDropdown(event)">
                                        <span id="sourceSelectedText">Select Sources</span>
                                        <span class="arrow">▼</span>
                                    </button>
                                    <div class="source-dropdown-menu" id="sourceDropdownMenu">
                                        <asp:CheckBoxList ID="cblSourceFilter" runat="server" RepeatLayout="Table" 
                                            RepeatColumns="1" RepeatDirection="Vertical" onclick="updateSourceButtonText()">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>
                            
                            <%-- Action Buttons --%>
                            <div class="btn-group-custom">
                                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="btn btn-primary"
                                    Style="background-color: black" OnClick="btnSearch_Click"/>
                                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-primary"
                                    Style="background-color: black" OnClick="btnReset_Click"/>
                                <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CssClass="btn btn-success"
                                    OnClick="btnExport_Click"/>
                            </div>
                            
                            <%-- Add Customer Button --%>
                            <div class="btn-actions">
                                <asp:Button ID="btnAdd" runat="server" Text="Add Customer" CssClass="btn btn-primary"
                                    Style="background-color: black;" OnClick="btnAdd_Click" />
                            </div>
                        </div>
                        
                        <%-- Error Message --%>
                        <div style="text-align:center; margin-bottom: 10px;">
                            <asp:Label ID="lblNoRecordsFound" runat="server" Visible="false" Text="" CssClass="error-message" />
                        </div>

                        <%-- Grid --%>
                        <div>
                            <div class="gridview-scroll">
                                <asp:GridView runat="server" ID="grdCustomer" HorizontalAlign="Center" AutoGenerateColumns="false"
                                    CssClass="table table-striped table-hover" HeaderStyle-CssClass="bg-light sticky-top" 
                                    OnRowCommand="grdCustomer_RowCommand" DataKeyNames="Customer_Id">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnCustomerId" runat="server" Value='<%# Eval("Customer_Id") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Customer Code" DataField="Customer_Code" />
                                        <asp:BoundField HeaderText="Customer Name" DataField="Customer_Name" />
                                        <asp:BoundField HeaderText="Mobile No" DataField="Mobile_No" />
                                        <asp:BoundField HeaderText="Registration Date" DataField="Registration_Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                        <asp:TemplateField HeaderText="IsApp" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <%# Convert.ToInt32(Eval("IsApp")) == 1 ? "Yes" : "No" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Source" DataField="Source_Name" />
                                        <asp:CommandField ButtonType="Button" ShowEditButton="true" HeaderText="Edit" 
                                            ControlStyle-CssClass="btn btn-primary btn-sm" ControlStyle-BackColor="Black" 
                                            ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="center-header"/>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            
                            <%-- Pagination Row --%>
                            <div class="pagination-row">
                                <asp:Label ID="lblPageNo" runat="server" Text="Page No:" />
                                <asp:DropDownList ID="ddlPageNo" runat="server" CssClass="form-select" style="width: auto;"
                                    OnSelectedIndexChanged="ddlPageNo_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                                
                                <asp:Label ID="lblNoofRecord" runat="server" Text="Records per page:" />
                                <asp:DropDownList ID="drpNoofRecord" runat="server" CssClass="form-select" style="width: auto;"
                                    OnSelectedIndexChanged="drpNoofRecord_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="10" Value="10" />
                                    <asp:ListItem Text="15" Value="15" />
                                    <asp:ListItem Text="20" Value="20" />
                                </asp:DropDownList>
                                
                                <asp:Label ID="lblRecordCount" runat="server" Text="Record Count: " CssClass="ms-auto" style="font-weight: bold;" />
                            </div>
                        </div>
                        
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnExport" />
                    </Triggers>
                </asp:UpdatePanel>
            </form>
        </div>
    </div>
    
    <script type="text/javascript">
        // Toggle source dropdown
        function toggleSourceDropdown(event) {
            event.preventDefault();
            event.stopPropagation();
            var menu = document.getElementById('sourceDropdownMenu');
            if (menu) {
                menu.classList.toggle('show');
            }
        }

        // Close dropdown when clicking outside
        document.addEventListener('click', function (e) {
            var menu = document.getElementById('sourceDropdownMenu');
            var btn = document.querySelector('.source-dropdown-btn');
            if (menu && btn) {
                // Check if click is outside both button and menu
                if (!menu.contains(e.target) && !btn.contains(e.target)) {
                    menu.classList.remove('show');
                }
            }
        });

        // Prevent dropdown from closing when clicking inside menu
        document.addEventListener('DOMContentLoaded', function() {
            var menu = document.getElementById('sourceDropdownMenu');
            if (menu) {
                menu.addEventListener('click', function(e) {
                    e.stopPropagation();
                });
            }
        });

        // Update button text based on selected checkboxes
        function updateSourceButtonText() {
            var menu = document.getElementById('sourceDropdownMenu');
            if (!menu) return;
            
            var checkboxes = menu.querySelectorAll('input[type="checkbox"]');
            var selected = [];
            
            checkboxes.forEach(function (cb) {
                if (cb.checked) {
                    // Find the label text - could be in different structures
                    var labelText = '';
                    var parentLabel = cb.closest('label');
                    if (parentLabel) {
                        labelText = parentLabel.textContent.trim();
                    } else {
                        // For table layout, label might be next to checkbox
                        var td = cb.closest('td');
                        if (td) {
                            var label = td.querySelector('label');
                            if (label) {
                                labelText = label.textContent.trim();
                            }
                        }
                    }
                    if (labelText) {
                        selected.push(labelText);
                    }
                }
            });
            
            var textSpan = document.getElementById('sourceSelectedText');
            if (textSpan) {
                if (selected.length === 0) {
                    textSpan.textContent = 'Select Sources';
                } else if (selected.length === 1) {
                    textSpan.textContent = selected[0];
                } else if (selected.length === 2) {
                    textSpan.textContent = selected.join(', ');
                } else {
                    textSpan.textContent = selected.length + ' sources selected';
                }
            }
        }

        // Re-initialize after UpdatePanel postback
        if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                updateSourceButtonText();
                // Re-attach click handler for menu
                var menu = document.getElementById('sourceDropdownMenu');
                if (menu) {
                    menu.onclick = function(e) { e.stopPropagation(); };
                }
            });
        }

        // Initial call
        document.addEventListener('DOMContentLoaded', function() {
            updateSourceButtonText();
        });
    </script>
</asp:Content>
