<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="Salon_Portal.Home" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Playfair+Display:wght@400;600&family=DM+Sans:wght@300;400;500;600&display=swap" rel="stylesheet">
    <!-- Dashboard CSS - FullCalendar dark theme overrides + stats + modal -->
    <link href="/css/dashboard.css?v=2.5" rel="stylesheet" />
    <style>
        :root {
            --bg: #212529;
            --surface: #111111;
            --surface2: #1a1a1a;
            --border: rgba(255,255,255,0.1);
            --accent: #ffffff;
            --accent2: #cccccc;
            --text: #ffffff;
            --muted: #666666;
            --today: #ffffff;
            --event-bg: linear-gradient(135deg, #1a1a1a 0%, #222222 100%);
            --glow: 0 0 30px rgba(255,255,255,0.08);
        }

        .custom-card-width {
            width: 150px;
        }

        .mr-2 {
            margin-right: 0.5rem;
        }

        /* Seat Status Colors */
        .vacant-card {
            background-color: #28a745 !important;
            color: #ffffff;
        }

        .busy-card {
            background-color: #dc3545 !important;
            color: #ffffff;
        }

        .in-progress-card {
            background-color: #007bff !important;
            color: #ffffff;
        }

        .reserved-card {
            background-color: #ffc107 !important;
            color: #212529;
        }
    </style>

    <!-- Hidden input for current date -->
    <input type="hidden" id="currentDateHidden" value="<%= DateTime.Now.ToString("yyyy-MM-dd") %>" />
    
    <!-- Dashboard JavaScript - Calendar initialization + stats + modal logic -->
    <script src="/js/dashboard.js?v=2.9"></script>
    <script type="text/javascript">
        // Fast navigation to AddServiceSale - direct redirect, no server call
        function navigateToAddServiceSale() {
            // Get branch ID from hidden field or use default
            var branchId = document.getElementById('<%= hiddenBranchId.ClientID %>');
            var branch = branchId ? branchId.value : '1';
            
            // If branch is 0 or empty, try to get from session via hidden field
            if (!branch || branch === '0' || branch === '') {
                var hiddenField = document.getElementById('<%= hiddenField.ClientID %>');
                if (hiddenField && hiddenField.value) {
                    branch = hiddenField.value;
                } else {
                    branch = '1'; // Default to branch 1
                }
            }
            
            var seatid = '0'; // Default seatid
            
            // Direct redirect - instant, no server call
            // Session variables will be set on AddServiceSale page load
            window.location.href = 'AddServiceSale.aspx?ditaes=' + seatid + branch + '&branch=' + branch + '&seatid=' + seatid;
        }
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid ">
        <form runat="server">
            <!-- Hidden input for branch ID - must be inside form tag -->
            <asp:HiddenField ID="hiddenBranchId" runat="server" />
            <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                <ProgressTemplate>
                    <div class="modal" id="modal">
                        <div class="center">
                            <img src="Images_Server/Loader.gif" />
                        </div>
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <!-- Action Buttons - Moved outside UpdatePanel for faster navigation -->
            <div class="sticky-heading" style="margin-bottom: 36px;">
                <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 8px; width: 100%; position: relative;">
                    <div class="m-2" style="flex: 1;">
                        <h1  style="font-family: 'Playfair Display', serif; font-size: 28px; font-weight: 600; letter-spacing: -0.3px; color: #000000; margin: 0;">Dashboard</h1>
                        <p id="currentMonthLabel" style="font-size: 13px; color: #666666; margin: 4px 0 0 0; letter-spacing: 0.5px; text-transform: uppercase; font-family: 'DM Sans', sans-serif;"></p>
                    </div>
                    <!-- Action Buttons - Right side of Dashboard heading -->
                    <div id="headerActionButtons" style="display: flex !important; gap: 12px !important; align-items: center !important; flex-shrink: 0 !important; visibility: visible !important; opacity: 1 !important; position: relative !important; z-index: 9999 !important; margin-left: auto !important; min-width: 300px !important; justify-content: flex-end !important;">
                        <a href="BookingForm.aspx" style="display: inline-flex !important; align-items: center !important; justify-content: center !important; padding: 12px 28px !important; background-color: rgba(255,255,255,0.4) !important; border: 2px solid rgba(255,255,255,0.7) !important; color: #000000 !important; border-radius: 12px !important; font-weight: 600 !important; font-family: 'DM Sans', sans-serif !important; text-decoration: none !important; cursor: pointer !important; transition: all 0.2s ease !important; white-space: nowrap !important; font-size: 14px !important; box-shadow: 0 4px 16px rgba(0,0,0,0.4) !important; visibility: visible !important; opacity: 1 !important;">
                            <i class="fas fa-calendar-plus" style="margin-right: 8px; color: #000000 !important; font-size: 14px !important;"></i><span style="color: #000000 !important; font-weight: 600 !important;">Booking</span>
                        </a>
                        <a href="javascript:void(0);" id="btnAddServiceSaleLink" onclick="navigateToAddServiceSale(); return false;" style="display: inline-flex !important; align-items: center !important; justify-content: center !important; padding: 12px 28px !important; background-color: rgba(255,255,255,0.35) !important; border: 2px solid rgba(255,255,255,0.6) !important; color: #ffffff !important; border-radius: 12px !important; font-weight: 600 !important; font-family: 'DM Sans', sans-serif !important; text-decoration: none !important; cursor: pointer !important; transition: all 0.2s ease !important; white-space: nowrap !important; font-size: 14px !important; box-shadow: 0 4px 16px rgba(0,0,0,0.4) !important; visibility: visible !important; opacity: 1 !important;">
                            <i class="fas fa-plus-circle" style="margin-right: 8px; color: #000000 !important; font-size: 14px !important;"></i><span style="color: #000000 !important; font-weight: 600 !important;">Add Service Sale</span>
                        </a>
                    </div>
                </div>
                <hr style="border-color: rgba(255,255,255,0.1);" />
            </div>

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>

                        <div class="mb-4 form-group mt-4">
                            <div class="row">
                                <div class="col-sm-6 col-md-6" id="divddlbranch" runat="server" visible="false">
                                    <asp:Label ID="lblBranch" runat="server" CssClass="form-label" Text="Branch" />
                                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="form-control" Width="400" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged">
                                        <asp:ListItem Text="Please Select" Value="" />
                                    </asp:DropDownList>
                                    <asp:Label ID="lblBranchErr" runat="server" CssClass="error-message" Text="" />
                                </div>
                                <div class="col-sm-6 col-md-6" id="divbtnReports" runat="server" visible="false">
                                    <br />
                                    <asp:Button ID="btnReports" runat="server" Text="Reporting Dashboard" CssClass="btn btn-primary" BackColor="Black" OnClick="btnReports_Click" />
                                </div>
                            </div>
                        </div>

                        <!-- Seats and Queue sections hidden for now -->
                        <div id="Seatbtns" runat="server" style="display: none;"></div>
                        <asp:Panel ID="cardContainer" runat="server" CssClass="card-group" style="display: none;"></asp:Panel>

                        <div class="que-info mb-2" style="display: none;">
                            <asp:Label ID="lblCurrentQue" runat="server" CssClass="que-label" />
                            <br />
                            <asp:Label ID="lblUpcomingQue" runat="server" CssClass="que-label" />
                        </div>

                        <!-- Stats Strip -->
                        <div class="stats-grid">
                            <div class="stat-card" id="scToday">
                                <div class="stat-top">
                                    <i class="fas fa-calendar-day stat-icon"></i>
                                    <span class="stat-badge">Today</span>
                                </div>
                                <div class="stat-number" id="statToday">—</div>
                                <div class="stat-desc">Bookings Today</div>
                            </div>
                            <div class="stat-card" id="scWeek">
                                <div class="stat-top">
                                    <i class="fas fa-calendar-week stat-icon"></i>
                                    <span class="stat-badge">Week</span>
                                </div>
                                <div class="stat-number" id="statWeek">—</div>
                                <div class="stat-desc">This Week</div>
                            </div>
                            <div class="stat-card" id="scMonth">
                                <div class="stat-top">
                                    <i class="fas fa-calendar-alt stat-icon"></i>
                                    <span class="stat-badge">Month</span>
                                </div>
                                <div class="stat-number" id="statMonth">—</div>
                                <div class="stat-desc">This Month</div>
                        </div>
                    </div>

                        <!-- Calendar Container -->
                            <div id="bookingCalendar"></div>
                    </div>

                    <asp:HiddenField runat="server" ID="hiddenField" />
                </ContentTemplate>
            </asp:UpdatePanel>
        </form>
    </div>

    <!-- Booking Details Modal -->
    <div class="modal fade" id="bookingDetailsModal" tabindex="-1" aria-labelledby="bookingDetailsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="bookingDetailsModalLabel">Booking Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <!-- Booking Information -->
                    <div class="booking-details-section">
                        <h6>Booking Information</h6>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Booking Date:</span>
                            <span class="booking-details-value" id="modalBookingDate"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Booking Time:</span>
                            <span class="booking-details-value" id="modalBookingTime"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Status:</span>
                            <span class="status-badge" id="modalBookingStatus"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Created By:</span>
                            <span class="booking-details-value" id="modalCreatedBy"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Created Date:</span>
                            <span class="booking-details-value" id="modalCreatedDate"></span>
                        </div>
                    </div>

                    <!-- Customer Information -->
                    <div class="booking-details-section">
                        <h6>Customer Information</h6>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Booking No:</span>
                            <span class="booking-details-value" id="modalBookingNo"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Customer Name:</span>
                            <span class="booking-details-value" id="modalCustomerName"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Phone:</span>
                            <span class="booking-details-value" id="modalPhone"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Customer Code:</span>
                            <span class="booking-details-value" id="modalCustomerCode"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Source:</span>
                            <span class="booking-details-value" id="modalCustomerSource"></span>
                        </div>
                    </div>

                    <!-- Services & Deals -->
                    <div class="booking-details-section">
                        <h6>Services & Deals</h6>
                        <ol id="modalServicesList" style="margin: 0; padding-left: 20px;">
                            <!-- Populated via JavaScript -->
                        </ol>
                    </div>

                    <!-- Payment Information -->
                    <div class="booking-details-section">
                        <h6>Payment Information</h6>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Total Amount:</span>
                            <span class="booking-details-value" id="modalTotalAmount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Discount:</span>
                            <span class="booking-details-value" id="modalDiscount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">After Discount:</span>
                            <span class="booking-details-value" id="modalAfterDiscount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Payment Method:</span>
                            <span class="booking-details-value" id="modalPaymentMethod"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Received Amount:</span>
                            <span class="booking-details-value" id="modalReceivedAmount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Remaining Amount:</span>
                            <span class="booking-details-value" id="modalRemainingAmount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Cash Received:</span>
                            <span class="booking-details-value" id="modalCashAmount"></span>
                        </div>
                        <div class="booking-details-row">
                            <span class="booking-details-label">Bank Received:</span>
                            <span class="booking-details-value" id="modalBankAmount"></span>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Day Bookings Lookup Modal - Dark Theme Popup -->
    <div class="modal fade" id="dayBookingsModal" tabindex="-1" aria-labelledby="dayBookingsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <div style="flex: 1;">
                        <div id="modalDateTag" style="display: inline-flex; align-items: center; gap: 6px; background: rgba(255,255,255,0.07); border: 1px solid rgba(255,255,255,0.15); border-radius: 8px; padding: 5px 10px; font-size: 11px; font-weight: 600; color: #aaaaaa; letter-spacing: 0.5px; text-transform: uppercase; margin-bottom: 10px; font-family: 'DM Sans', sans-serif;"><i class="fas fa-calendar-alt" style="font-size: 10px; margin-right: 4px;"></i> <span id="modalDate"></span></div>
                        <h5 class="modal-title" id="dayBookingsModalLabel" style="margin: 0;">
                            <span id="modalAppointmentCount">0</span> Booking<span id="modalAppointmentPlural">s</span>
                    </h5>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div id="dayBookingsAppointments" style="display: flex; flex-direction: column; gap: 10px;">
                                <!-- Populated via JavaScript -->
                    </div>
                </div>
                <div class="modal-footer" style="display: flex; gap: 10px;">
                    <button type="button" class="btn btn-primary" style="flex: 1;" onclick="window.location.href='BookingForm.aspx'">+ Add Booking</button>
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Time Slot Bookings Modal -->
    <div class="modal fade" id="timeSlotBookingsModal" tabindex="-1" aria-labelledby="timeSlotBookingsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <div style="flex: 1;">
                        <div id="timeSlotTime"></div>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div id="timeSlotBookingsList" class="list-group">
                        <!-- Populated via JavaScript -->
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>