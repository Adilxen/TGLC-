<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CallLogUpload.aspx.cs" Inherits="Salon_Portal.CallLogUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .upload-progress-box {
            display: none;
            align-items: center;
            gap: 10px;
            margin-top: 12px;
            padding: 10px 12px;
            border: 1px solid #cfe2ff;
            background: #eaf3ff;
            color: #084298;
            border-radius: 6px;
            font-weight: 600;
        }

        .upload-spinner {
            width: 16px;
            height: 16px;
            border: 2px solid #9ec5fe;
            border-top-color: #0d6efd;
            border-radius: 50%;
            animation: upload-spin 0.8s linear infinite;
        }

        @keyframes upload-spin {
            to { transform: rotate(360deg); }
        }
    </style>

    <script type="text/javascript">
        var uploadUiResetTimer = null;
        var incomingDefaultText = null;
        var outgoingDefaultText = null;

        function getUploadElements() {
            return {
                progressBox: document.getElementById('uploadProgressBox'),
                progressText: document.getElementById('uploadProgressText'),
                incomingBtn: document.getElementById('<%= btnUploadIncoming.ClientID %>'),
                outgoingBtn: document.getElementById('<%= btnUploadOutgoing.ClientID %>'),
                incomingFile: document.getElementById('<%= fuIncoming.ClientID %>'),
                outgoingFile: document.getElementById('<%= fuOutgoing.ClientID %>')
            };
        }

        function cacheDefaultButtonText() {
            var elements = getUploadElements();
            if (elements.incomingBtn && incomingDefaultText === null) {
                incomingDefaultText = elements.incomingBtn.value || 'Upload Incoming';
            }
            if (elements.outgoingBtn && outgoingDefaultText === null) {
                outgoingDefaultText = elements.outgoingBtn.value || 'Upload Outgoing';
            }
        }

        function resetUploadProgressUi() {
            var elements = getUploadElements();
            cacheDefaultButtonText();

            if (uploadUiResetTimer) {
                window.clearTimeout(uploadUiResetTimer);
                uploadUiResetTimer = null;
            }

            if (elements.progressBox) {
                elements.progressBox.style.display = 'none';
            }

            if (elements.incomingBtn) {
                elements.incomingBtn.disabled = false;
                elements.incomingBtn.value = incomingDefaultText || 'Upload Incoming';
            }

            if (elements.outgoingBtn) {
                elements.outgoingBtn.disabled = false;
                elements.outgoingBtn.value = outgoingDefaultText || 'Upload Outgoing';
            }
        }

        function getFileInput(direction, elements) {
            return direction === 'Incoming' ? elements.incomingFile : elements.outgoingFile;
        }

        function isValidCsvSelection(fileInput) {
            if (!fileInput || !fileInput.value) {
                return false;
            }

            return /\.csv$/i.test(fileInput.value.trim());
        }

        function setUploadButtonsBusyState() {
            var elements = getUploadElements();
            if (elements.incomingBtn) {
                elements.incomingBtn.disabled = true;
                elements.incomingBtn.value = 'Uploading...';
            }

            if (elements.outgoingBtn) {
                elements.outgoingBtn.disabled = true;
                elements.outgoingBtn.value = 'Uploading...';
            }
        }

        function showUploadProgress(direction) {
            var elements = getUploadElements();
            cacheDefaultButtonText();
            resetUploadProgressUi();

            var fileInput = getFileInput(direction, elements);
            if (!fileInput || !fileInput.value) {
                alert('Please select a CSV file first.');
                return false;
            }

            if (!isValidCsvSelection(fileInput)) {
                alert('Only .csv files are allowed.');
                return false;
            }

            if (elements.progressText) {
                elements.progressText.innerText = direction === 'Incoming'
                    ? 'Incoming file is uploading. Please wait...'
                    : 'Outgoing file is uploading. Please wait...';
            }

            if (elements.progressBox) {
                elements.progressBox.style.display = 'flex';
            }

            // Important: defer disabling buttons to avoid blocking WebForms postback.
            window.setTimeout(function () {
                setUploadButtonsBusyState();
            }, 0);

            // Fallback reset in case postback gets interrupted.
            uploadUiResetTimer = window.setTimeout(function () {
                resetUploadProgressUi();
            }, 15000);

            return true;
        }

        document.addEventListener('DOMContentLoaded', function () {
            cacheDefaultButtonText();
            resetUploadProgressUi();
        });

        window.addEventListener('pageshow', function () {
            resetUploadProgressUi();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="main" runat="server">
    <div class="container-fluid px-4">
        <div class="sticky-heading">
            <h1 class="mt-1">Call Log Upload</h1>
            <hr />
        </div>
        <form runat="server">
            <asp:Label ID="lblMessage" runat="server" Font-Bold="true" />
            <div id="uploadProgressBox" class="upload-progress-box">
                <span class="upload-spinner"></span>
                <span id="uploadProgressText">File is uploading. Please wait...</span>
            </div>
            <div class="row mt-3">
                <div class="col-md-6">
                    <div class="card">
                        <div class="card-header">Incoming CSV Upload</div>
                        <div class="card-body">
                            <asp:FileUpload ID="fuIncoming" runat="server" />
                            <asp:Button ID="btnUploadIncoming" runat="server" Text="Upload Incoming" CssClass="btn btn-dark mt-2"
                                OnClientClick="return showUploadProgress('Incoming');" OnClick="btnUploadIncoming_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="card">
                        <div class="card-header">Outgoing CSV Upload</div>
                        <div class="card-body">
                            <asp:FileUpload ID="fuOutgoing" runat="server" />
                            <asp:Button ID="btnUploadOutgoing" runat="server" Text="Upload Outgoing" CssClass="btn btn-dark mt-2"
                                OnClientClick="return showUploadProgress('Outgoing');" OnClick="btnUploadOutgoing_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mt-3">
                <div class="card-header">Upload Result</div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-2">
                            <asp:Label ID="Label1" runat="server" Text="Direction" Font-Bold="true" />
                            <asp:Label ID="lblDirection" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label2" runat="server" Text="Batch ID" Font-Bold="true" />
                            <asp:Label ID="lblBatchId" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label3" runat="server" Text="Total Rows" Font-Bold="true" />
                            <asp:Label ID="lblTotalRows" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label4" runat="server" Text="Accepted Rows" Font-Bold="true" />
                            <asp:Label ID="lblAcceptedRows" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label ID="Label5" runat="server" Text="Rejected Rows" Font-Bold="true" />
                            <asp:Label ID="lblRejectedRows" runat="server" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="gridview-scroll mt-3">
                        <asp:GridView ID="grdRejects" runat="server" AutoGenerateColumns="true" CssClass="table table-striped"
                            EmptyDataText="No rejected rows for this upload. If all rows were accepted, this table is empty - that is normal." />
                    </div>
                </div>
            </div>
        </form>
    </div>
</asp:Content>
