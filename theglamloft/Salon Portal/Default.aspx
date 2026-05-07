<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Salon_Portal.Default" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="author" content="" />
    <title>Login - THE GLAM LOFT</title>
    <link href="css/styles.css" rel="stylesheet" />
    <script src="https://use.fontawesome.com/releases/v6.1.0/js/all.js" crossorigin="anonymous"></script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            var passwordField = document.getElementById("<%= txtPassword.ClientID %>");
            var toggleButton = document.getElementById("togglePassword");

            if (passwordField.type === "password") {
                passwordField.type = "password";
                toggleButton.innerHTML = '<i class="fas fa-eye-slash"></i>';
            }
        });
        function togglePasswordVisibility() {
            var passwordField = document.getElementById("<%= txtPassword.ClientID %>");
            var toggleButton = document.getElementById("togglePassword");

            if (passwordField.type === "password") {
                passwordField.type = "text";
                toggleButton.innerHTML = '<i class="fas fa-eye"></i>';
            } else {
                passwordField.type = "password";
                toggleButton.innerHTML = '<i class="fas fa-eye-slash"></i>';
            }
        }
    </script>
</head>
<body style="background-color: #2F2E2D">
    <div id="layoutAuthentication">
        <div id="layoutAuthentication_content">
            <main>
                <div class="container">
                    <div class="row justify-content-center">
                        <div class="col-lg-5">
                            <div class="card shadow-lg border-0 rounded-lg mt-5">
                                <div class="card-header">
                                    <h3 class="text-center font-weight-light my-4">Login</h3>
                                </div>

                                <div style="padding: 10px">
                                    <div>
                                        <div style="display: flex; justify-content: center; align-items: center;">
                                            <img src="assets/img/logoblack.jpeg" width="150px" height="150px" aling="center" />
                                        </div>

                                        <h4 class="text-center font-weight-light my-4">THE GLAM LOFT</h4>

                                    </div>
                                </div>
                                <div class="card-body">
                                    <form runat="server">
                                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                    <ProgressTemplate>
                        <div style="position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(47, 46, 45, 0.6); z-index: 9999; display: flex; justify-content: center; align-items: center;">
                            <div style="background-color: #FFFFFF; padding: 20px; border-radius: 5px; text-align: center; border: 1px solid rgba(47, 46, 45, 0.2);">
                                <div class="spinner-border" role="status" style="color: #2F2E2D;">
                                    <span class="visually-hidden">Loading...</span>
                                </div>
                                <p style="margin-top: 10px; color: #2F2E2D;">Sending OTP, please wait...</p>
                            </div>
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                                        <div class="form-group mb-3">
                                            <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="form-label" ForeColor="DimGray" />
                                            <asp:DropDownList ID="drpBranch" runat="server" CssClass="form-control">
                                                <%--<asp:ListItem Text="Please select" Value=""></asp:ListItem>--%>
                                            </asp:DropDownList>
                                            <%-- <label for="drpBranch">Branch</label>--%>
                                        </div>
                                        <div class="form-group mb-3">
                                            <asp:Label ID="lblUserName" runat="server" Text="User Name" CssClass="form-label" ForeColor="DimGray" />
                                            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" />
                                            <%--<label for="txtUserName">User Name </label>--%>
                                        </div>
                                        <div class="form-floating mb-3">
                                            <asp:Label ID="lblPassword" runat="server" Text="Password" CssClass="form-label" ForeColor="DimGray" />
                                            <div class="input-group">
                                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                                <button type="button" class="btn btn-outline-secondary" id="togglePassword" onclick="togglePasswordVisibility()">
                                                    <i class="fas fa-eye"></i>
                                                </button>
                                            </div>
                                            <%--<label for="txtPassword">Password</label>--%>
                                        </div>

                                        <div class="d-flex align-items-center justify-content-end mt-4 mb-0">
                                            <div class="row">
                                                <div class="col-auto">
                                                    <asp:CheckBox ID="chkIsSuperAdmin" runat="server" AutoPostBack="True" OnCheckedChanged="chkIsSuperAdmin_CheckedChanged"/>
                                                    &nbsp<asp:Label ID="lblchkSAdmin" runat="server" CssClass="form-label" Text="Super Admin" />
                                                </div>

                                                <div class="col">
                                                    <asp:Button ID="btnLogin" runat="server" CssClass="btn btn-primary" Style="background-color: #2F2E2D"
                                                Text="Login" OnClick="btnLogin_Click" />
                                            <asp:Label ID="lblmsg" runat="server" CssClass="error-message" ForeColor="Red"/>
                                                </div>

                                                
                                            </div>                          
                                            
                                        </div>
                                        </ContentTemplate>
                </asp:UpdatePanel>

                <!-- OTP Verification Modal - Must be inside form tag -->
                <div class="modal fade" id="otpModal" tabindex="-1" aria-labelledby="otpModalLabel" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content shadow-lg">
                            <div class="modal-header" style="background-color: #2F2E2D; color: #FFFFFF;">
                                <h5 class="modal-title" id="otpModalLabel" style="color: #FFFFFF;">
                                    <i class="fas fa-shield-alt me-2"></i>OTP Verification
                                </h5>
                                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <div class="text-center mb-3">
                                    <i class="fas fa-shield-alt fa-3x mb-2" style="color: #2F2E2D;"></i>
                                    <h5 class="mb-2" style="color: #2F2E2D;">OTP Verification Required</h5>
                                </div>
                                <asp:Label ID="lblOtpMessage" runat="server" CssClass="d-block mb-3 text-center" Text=""></asp:Label>
                                <div id="otpTimerContainer" class="text-center mb-3" style="display: none;">
                                    <small class="text-muted">
                                        <i class="fas fa-clock me-1"></i>
                                        <span id="otpTimerText">Time remaining: <span id="otpTimerValue">--:--</span></span>
                                    </small>
                                </div>
                                <div class="form-group mb-3">
                                    <asp:Label ID="lblOtp" runat="server" Text="Enter 6-Digit OTP" CssClass="form-label fw-bold" ForeColor="DimGray" />
                                    <asp:TextBox ID="txtOtp" runat="server" CssClass="form-control form-control-lg text-center" MaxLength="6" placeholder="000000" Style="font-size: 24px; letter-spacing: 8px; font-weight: bold;" autocomplete="off" />
                                </div>
                                <asp:Label ID="lblOtpError" runat="server" CssClass="alert alert-danger d-block mb-2" Visible="false" role="alert"></asp:Label>
                                <asp:Label ID="lblOtpSuccess" runat="server" CssClass="alert d-block mb-2" Visible="false" role="alert"></asp:Label>
                            </div>
                            <div class="modal-footer" style="background-color: #FFFFFF;">
                                <asp:LinkButton ID="btnResendOtp" runat="server" CssClass="btn btn-outline-secondary" OnClick="btnResendOtp_Click" Style="display: none; color: #2F2E2D; border-color: #2F2E2D;">
                                    <i class="fas fa-redo"></i> Resend OTP
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnVerifyOtp" runat="server" CssClass="btn btn-primary" OnClick="btnVerifyOtp_Click" Style="background-color: #2F2E2D; border-color: #2F2E2D; color: #FFFFFF;">
                                    <i class="fas fa-check-circle"></i> Verify OTP
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </main>
        </div>
<%--        <div id="layoutAuthentication_footer">
            <footer class="py-4 bg-light mt-auto">
                <div class="container-fluid px-4">
                    <div class="d-flex align-items-center justify-content-between small">
                        <div class="text-muted">Copyright &copy; Xenasys PVT Limited</div>
                    </div>
                </div>
            </footer>
        </div>--%>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"
        crossorigin="anonymous"></script>
    <script src="js/scripts.js"></script>
    <script>
        var otpCountdownInterval = null;
        var otpExpiryTime = null;

        // Start OTP countdown timer
        function startOtpCountdown(expiryMinutes) {
            // Clear any existing interval
            if (otpCountdownInterval) {
                clearInterval(otpCountdownInterval);
            }

            // Calculate expiry time
            var now = new Date();
            otpExpiryTime = new Date(now.getTime() + expiryMinutes * 60 * 1000);

            // Show timer container
            var timerContainer = document.getElementById('otpTimerContainer');
            if (timerContainer) {
                timerContainer.style.display = 'block';
            }

            // Update timer immediately
            updateOtpTimer();

            // Update timer every second
            otpCountdownInterval = setInterval(function() {
                updateOtpTimer();
                updateOtpButtons();
            }, 1000);
        }

        // Update OTP timer display
        function updateOtpTimer() {
            if (!otpExpiryTime) return;

            var now = new Date();
            var timeLeft = otpExpiryTime.getTime() - now.getTime();

            // Add small buffer (1 second) to prevent showing 00:00 prematurely
            if (timeLeft <= 1000) {
                // Timer expired
                var timerValue = document.getElementById('otpTimerValue');
                if (timerValue) {
                    timerValue.textContent = '00:00';
                    timerValue.parentElement.className = 'text-danger fw-bold';
                }
                if (otpCountdownInterval) {
                    clearInterval(otpCountdownInterval);
                    otpCountdownInterval = null;
                }
                updateOtpButtons();
                return;
            }

            // Calculate minutes and seconds
            var minutes = Math.floor(timeLeft / 60000);
            var seconds = Math.floor((timeLeft % 60000) / 1000);

            // Ensure we don't show negative time
            if (minutes < 0) minutes = 0;
            if (seconds < 0) seconds = 0;

            // Format as MM:SS
            var formattedTime = String(minutes).padStart(2, '0') + ':' + String(seconds).padStart(2, '0');

            // Update display
            var timerValue = document.getElementById('otpTimerValue');
            if (timerValue) {
                timerValue.textContent = formattedTime;
                
                // Change color when less than 30 seconds
                if (timeLeft < 30000) {
                    timerValue.parentElement.className = 'text-danger fw-bold';
                } else if (timeLeft < 60000) {
                    timerValue.parentElement.className = 'text-warning fw-bold';
                } else {
                    timerValue.parentElement.className = 'text-muted';
                }
            }
        }

        // Update button visibility based on OTP expiry
        function updateOtpButtons() {
            var btnVerify = document.getElementById('<%= btnVerifyOtp.ClientID %>');
            var btnResend = document.getElementById('<%= btnResendOtp.ClientID %>');

            if (!btnVerify || !btnResend) return;

            var isExpired = false;
            if (otpExpiryTime) {
                var now = new Date();
                // Add 1 second buffer to prevent premature expiry detection
                isExpired = now.getTime() >= (otpExpiryTime.getTime() - 1000);
            }

            if (isExpired) {
                // Show only Resend button
                btnVerify.style.display = 'none';
                btnResend.style.display = 'inline-block';
            } else {
                // Show only Verify button
                btnVerify.style.display = 'inline-block';
                btnResend.style.display = 'none';
            }
        }

        // Reset OTP modal content when modal is closed
        function resetOtpModal() {
            try {
                // Clear OTP input field
                var txtOtp = document.getElementById('<%= txtOtp.ClientID %>');
                if (txtOtp) {
                    txtOtp.value = '';
                    txtOtp.textContent = '';
                }

                // Hide and clear error message completely
                var lblOtpError = document.getElementById('<%= lblOtpError.ClientID %>');
                if (lblOtpError) {
                    lblOtpError.style.display = 'none';
                    lblOtpError.style.visibility = 'hidden';
                    lblOtpError.innerHTML = '';
                    lblOtpError.textContent = '';
                    lblOtpError.className = 'alert alert-danger d-block mb-2';
                    lblOtpError.removeAttribute('role');
                }

                // Hide and clear success message completely
                var lblOtpSuccess = document.getElementById('<%= lblOtpSuccess.ClientID %>');
                if (lblOtpSuccess) {
                    lblOtpSuccess.style.display = 'none';
                    lblOtpSuccess.style.visibility = 'hidden';
                    lblOtpSuccess.innerHTML = '';
                    lblOtpSuccess.textContent = '';
                    lblOtpSuccess.className = 'alert d-block mb-2';
                    lblOtpSuccess.removeAttribute('role');
                }

                // Clear OTP message label
                var lblOtpMessage = document.getElementById('<%= lblOtpMessage.ClientID %>');
                if (lblOtpMessage) {
                    lblOtpMessage.innerHTML = '';
                    lblOtpMessage.textContent = '';
                    lblOtpMessage.style.display = 'none';
                    lblOtpMessage.style.visibility = 'hidden';
                }

                // Clear timer
                if (otpCountdownInterval) {
                    clearInterval(otpCountdownInterval);
                    otpCountdownInterval = null;
                }
                otpExpiryTime = null;

                // Hide timer container
                var timerContainer = document.getElementById('otpTimerContainer');
                if (timerContainer) {
                    timerContainer.style.display = 'none';
                }

                // Reset timer text and parent element
                var timerValue = document.getElementById('otpTimerValue');
                if (timerValue) {
                    timerValue.textContent = '--:--';
                    var timerText = timerValue.parentElement;
                    if (timerText) {
                        timerText.className = 'text-muted';
                    }
                }

                // Reset button visibility
                var btnVerify = document.getElementById('<%= btnVerifyOtp.ClientID %>');
                var btnResend = document.getElementById('<%= btnResendOtp.ClientID %>');
                if (btnVerify) {
                    btnVerify.style.display = 'inline-block';
                    btnVerify.style.visibility = 'visible';
                }
                if (btnResend) {
                    btnResend.style.display = 'none';
                    btnResend.style.visibility = 'hidden';
                }
            } catch (error) {
                console.error('Error in resetOtpModal:', error);
            }
        }

        // Flag to track if listeners are attached
        var otpModalListenersAttached = false;

        // Function to attach modal event listeners
        function attachModalEventListeners() {
            if (otpModalListenersAttached) {
                return; // Already attached, skip
            }
            
            var otpModal = document.getElementById('otpModal');
            if (otpModal) {
                // Bootstrap 5 event listener - fires when modal is completely hidden
                otpModal.addEventListener('hidden.bs.modal', function() {
                    resetOtpModal();
                }, { once: false });
                
                otpModalListenersAttached = true;
            }
        }

        // Initialize on page load
        document.addEventListener('DOMContentLoaded', function() {
            updateOtpButtons();
            attachModalEventListeners();
        });

        // Re-attach listeners after UpdatePanel postback
        if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function() {
                otpModalListenersAttached = false; // Reset flag after postback
                updateOtpButtons();
                attachModalEventListeners();
            });
        }
    </script>
</body>
</html>
