using Microsoft.Reporting.WebForms;
using MiddleLayer;
using QRCoder;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class ExecutiveQrReport : System.Web.UI.Page
    {
        private static string FormatExecutiveQrGeneratedAtUtc(DateTime generatedAtUtc)
        {
            DateTime utc = DateTime.SpecifyKind(generatedAtUtc, DateTimeKind.Utc);
            DateTime local = Cls_Common.TimeZoneHelper.ConvertToUserTimeZone(utc);
            return local.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        protected string FormatGeneratedAtForDisplay(object val)
        {
            if (val == null || val == DBNull.Value)
                return "—";
            DateTime utc = DateTime.SpecifyKind(Convert.ToDateTime(val, CultureInfo.InvariantCulture), DateTimeKind.Utc);
            return FormatExecutiveQrGeneratedAtUtc(utc);
        }

        private const string VkSavedBatch = "ExecQrSv_B";
        private const string VkSavedDf = "ExecQrSv_Df";
        private const string VkSavedDt = "ExecQrSv_Dt";
        private const string VkFilterLoaded = "ExecQrSv_Ok";
        private const int MaxBatchDropdownLabelLength = 64;
        private const int TrackingGridRowCap = 500;

        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private readonly CustomerInsertBL _customerInsert = new CustomerInsertBL();

        private int ReportBranchId => GetExecutiveModuleBranchId(Session, ddlWorkBranch);

        private string BranchRequiredMessage => IsSuperAdminUserSession(Session) ? BranchDropdownRequiredMessage : BranchSelectionRequiredMessage;

        private void TrySelectWorkBranchFromRedirectContext()
        {
            if (IsPostBack || ddlWorkBranch == null)
                return;

            int qb = 0;
            string qBranch = Request.QueryString["BranchId"];
            if (!string.IsNullOrWhiteSpace(qBranch))
                int.TryParse(qBranch.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out qb);

            if (qb <= 0 && Session["ExecutiveQrLastBranchId"] != null && Session["ExecutiveQrBatchId"] != null
                && Request.QueryString["BatchId"] != null)
            {
                long qBatch = 0;
                long sessBatch = 0;
                if (long.TryParse(Request.QueryString["BatchId"].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out qBatch)
                    && qBatch > 0
                    && long.TryParse(Convert.ToString(Session["ExecutiveQrBatchId"], CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out sessBatch)
                    && sessBatch == qBatch)
                {
                    int.TryParse(Convert.ToString(Session["ExecutiveQrLastBranchId"], CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out qb);
                }
            }

            if (qb <= 0)
                return;

            if (!IsSuperAdminUserSession(Session))
            {
                int ub = GetEffectiveBranchId(Session);
                if (ub > 0 && qb != ub)
                    return;
            }

            ListItem li = ddlWorkBranch.Items.FindByValue(qb.ToString(CultureInfo.InvariantCulture));
            if (li == null)
                return;

            ddlWorkBranch.ClearSelection();
            li.Selected = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindExecutiveBranchDropDown(ddlWorkBranch, Session, _customerInsert.GetBranch());
                }
                catch
                {
                }

                TrySelectWorkBranchFromRedirectContext();
            }

            RefreshWorkBranchHintUi(showBranchRequiredIfMissing: false);

            if (!IsPostBack)
            {
                ClearMessage();
                string today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (txtBatchGenFrom != null) txtBatchGenFrom.Text = today;
                if (txtBatchGenTo != null) txtBatchGenTo.Text = today;

                BindBatchDropdown();

                long batchFromQuery = 0;
                if (Request.QueryString["BatchId"] != null)
                    long.TryParse(Request.QueryString["BatchId"], out batchFromQuery);
                if (batchFromQuery <= 0 && Session["ExecutiveQrBatchId"] != null)
                    long.TryParse(Convert.ToString(Session["ExecutiveQrBatchId"]), out batchFromQuery);

                if (batchFromQuery > 0)
                {
                    ListBatchesAndSelect(batchFromQuery);

                    if (!IsBatchSelected(batchFromQuery))
                    {
                        txtBatchGenFrom.Text = string.Empty;
                        txtBatchGenTo.Text = string.Empty;
                        BindBatchDropdown();
                        ListBatchesAndSelect(batchFromQuery);
                    }

                    if (HasExecutiveModuleBranchContext(Session, ddlWorkBranch))
                        RunLoadReport();
                }
            }
        }

        protected void ddlWorkBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearMessage();
            RefreshWorkBranchHintUi(showBranchRequiredIfMissing: false);

            long keep = 0;
            long.TryParse(ddlBatch.SelectedValue, out keep);
            BindBatchDropdown();
            if (keep > 0)
                ListBatchesAndSelect(keep);

            ClearSummaryAndGrid();
            if (ReportViewer1 != null)
            {
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.Refresh();
            }
        }

        private void RefreshWorkBranchHintUi(bool showBranchRequiredIfMissing = false)
        {
            if (litWorkBranchHint == null) return;
            int bid = GetExecutiveModuleBranchId(Session, ddlWorkBranch);
            if (bid <= 0)
            {
                if (showBranchRequiredIfMissing)
                {
                    litWorkBranchHint.Visible = true;
                    litWorkBranchHint.Text = "<span class=\"text-danger small\">" + Server.HtmlEncode(BranchRequiredMessage) + "</span>";
                }
                else
                {
                    litWorkBranchHint.Visible = false;
                    litWorkBranchHint.Text = string.Empty;
                }
                return;
            }

            litWorkBranchHint.Visible = false;
            litWorkBranchHint.Text = string.Empty;
        }

        private void ClearMessage()
        {
            lblMsg.Visible = false;
            lblMsg.Text = string.Empty;
            lblMsg.CssClass = "d-none";
        }

        private void ShowAlert(string message, string bootstrapAlertClass)
        {
            lblMsg.Visible = true;
            lblMsg.Text = message;
            lblMsg.CssClass = "alert " + bootstrapAlertClass + " py-2 px-3 mb-3 d-block";
        }

        private string GetSelectedQrStatusFilter()
        {
            if (ddlQrStatus == null) return null;
            string v = ddlQrStatus.SelectedValue;
            return string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        }

        private void BindBatchDropdown()
        {
            RefreshWorkBranchHintUi(showBranchRequiredIfMissing: false);

            long preserve = 0;
            long.TryParse(ddlBatch.SelectedValue, out preserve);

            ddlBatch.Items.Clear();
            ddlBatch.Items.Add(new ListItem("-- Select batch --", ""));

            if (!HasExecutiveModuleBranchContext(Session, ddlWorkBranch))
                return;

            DataTable dt = execbl.ListExecutiveQrBatchesFiltered(
                null,
                ParseDate(txtBatchGenFrom),
                ParseDate(txtBatchGenTo),
                500,
                ReportBranchId);

            if (dt == null) return;

            foreach (DataRow r in dt.Rows)
            {
                long bid = Convert.ToInt64(r["BatchId"], CultureInfo.InvariantCulture);
                string batchNo = Convert.ToString(r["BatchNo"], CultureInfo.InvariantCulture);
                string genAtText = "—";
                if (r.Table.Columns.Contains("GeneratedAt") && r["GeneratedAt"] != DBNull.Value)
                {
                    DateTime genAtUtc = Convert.ToDateTime(r["GeneratedAt"], CultureInfo.InvariantCulture);
                    genAtText = FormatExecutiveQrGeneratedAtUtc(genAtUtc);
                }
                int qty = (r.Table.Columns.Contains("Quantity") && r["Quantity"] != DBNull.Value)
                    ? Convert.ToInt32(r["Quantity"], CultureInfo.InvariantCulture)
                    : 0;

                string text = string.Format(CultureInfo.InvariantCulture, "{0} | {1} | Qty {2}", batchNo, genAtText, qty);
                string display = text.Length > MaxBatchDropdownLabelLength ? text.Substring(0, MaxBatchDropdownLabelLength - 3) + "..." : text;
                var item = new ListItem(display, bid.ToString(CultureInfo.InvariantCulture));
                item.Attributes.Add("title", text);
                ddlBatch.Items.Add(item);
            }

            if (preserve > 0)
                ListBatchesAndSelect(preserve);
        }

        private static DateTime? ParseDate(TextBox tb)
        {
            if (tb == null) return null;
            DateTime d;
            if (DateTime.TryParse(tb.Text, out d)) return d.Date;
            return null;
        }

        private void ListBatchesAndSelect(long batchId)
        {
            string sv = batchId.ToString(CultureInfo.InvariantCulture);
            foreach (ListItem li in ddlBatch.Items)
            {
                if (li.Value == sv)
                {
                    ddlBatch.ClearSelection();
                    li.Selected = true;
                    return;
                }
            }
        }

        private bool IsBatchSelected(long batchId)
        {
            long sel = 0;
            long.TryParse(ddlBatch.SelectedValue, out sel);
            return sel > 0 && sel == batchId;
        }

        protected void btnLoadBatch_Click(object sender, EventArgs e)
        {
            ClearMessage();

            long keep = 0;
            long.TryParse(ddlBatch.SelectedValue, out keep);
            BindBatchDropdown();
            if (keep > 0)
                ListBatchesAndSelect(keep);

            RunLoadReport();
        }

        private void RunLoadReport()
        {
            if (!HasExecutiveModuleBranchContext(Session, ddlWorkBranch))
            {
                ClearSummaryAndGrid();
                RenderReportData(CreateEmptyExecutiveQrReportTable(), string.Empty);
                RefreshWorkBranchHintUi(showBranchRequiredIfMissing: true);
                ViewState[VkFilterLoaded] = false;
                return;
            }

            RefreshWorkBranchHintUi(showBranchRequiredIfMissing: false);

            long bid = 0;
            long.TryParse(ddlBatch.SelectedValue, out bid);
            DateTime? df = ParseDate(txtBatchGenFrom);
            DateTime? dto = ParseDate(txtBatchGenTo);

            if (df.HasValue && dto.HasValue && df.Value > dto.Value)
            {
                ClearSummaryAndGrid();
                RenderReportData(CreateEmptyExecutiveQrReportTable(), string.Empty);
                ShowAlert("Generated from must be on or before Generated to.", "alert-danger");
                ViewState[VkFilterLoaded] = false;
                return;
            }

            long? batchParam = bid > 0 ? (long?)bid : null;
            string st = GetSelectedQrStatusFilter();
            DataTable dt = execbl.GetExecutiveQrsForReport(batchParam, df, dto, st, 10000, ReportBranchId);

            if (dt == null || dt.Rows.Count == 0)
            {
                ClearSummaryAndGrid();
                RenderReportData(CreateEmptyExecutiveQrReportTable(), string.Empty);
                ShowAlert("No records match the selected filters.", "alert-warning");
                ViewState[VkFilterLoaded] = false;
                return;
            }

            BindSummaryCards(batchParam, df, dto);
            BindTrackingGrid(dt, st);

            SaveFilterSnapshot(batchParam, df, dto);
            BindReportData(dt, BuildTitleSuffix(batchParam, df, dto));
        }

        private static DataTable CreateEmptyExecutiveQrReportTable()
        {
            var t = new DataTable();
            t.Columns.Add("QrCode", typeof(string));
            return t;
        }

        private static DataTable CopyUnusedQrRowsForPrint(DataTable source)
        {
            if (source == null) return null;
            if (!source.Columns.Contains("QrStatus"))
                return source.Copy();

            DataTable t = source.Clone();
            foreach (DataRow row in source.Rows)
            {
                if (string.Equals(Convert.ToString(row["QrStatus"]), "Unused", StringComparison.OrdinalIgnoreCase))
                    t.ImportRow(row);
            }
            return t;
        }

        private void SaveFilterSnapshot(long? batchId, DateTime? from, DateTime? to)
        {
            ViewState[VkSavedBatch] = batchId.HasValue && batchId.Value > 0 ? batchId.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            ViewState[VkSavedDf] = from.HasValue ? from.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;
            ViewState[VkSavedDt] = to.HasValue ? to.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;
            ViewState[VkFilterLoaded] = true;
        }

        private bool TryReadSavedFilter(out long? batchId, out DateTime? from, out DateTime? to)
        {
            batchId = null;
            from = null;
            to = null;
            if (!Convert.ToBoolean(ViewState[VkFilterLoaded] ?? false))
                return false;

            string sb = Convert.ToString(ViewState[VkSavedBatch], CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(sb) && long.TryParse(sb, NumberStyles.Integer, CultureInfo.InvariantCulture, out long b) && b > 0)
                batchId = b;

            string sf = Convert.ToString(ViewState[VkSavedDf], CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(sf) && DateTime.TryParse(sf, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d1))
                from = d1.Date;

            string st = Convert.ToString(ViewState[VkSavedDt], CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(st) && DateTime.TryParse(st, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d2))
                to = d2.Date;

            return true;
        }

        private static string BuildTitleSuffix(long? batchId, DateTime? from, DateTime? to)
        {
            var parts = new List<string>();
            if (batchId.HasValue && batchId.Value > 0)
                parts.Add("batch " + batchId.Value.ToString(CultureInfo.InvariantCulture));
            if (from.HasValue && to.HasValue)
                parts.Add(from.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " to " + to.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            else if (from.HasValue)
                parts.Add("from " + from.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            else if (to.HasValue)
                parts.Add("until " + to.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (parts.Count == 0)
                return " — all (max 10,000)";
            return " — " + string.Join(", ", parts);
        }

        private void BindSummaryCards(long? batchId, DateTime? df, DateTime? dto)
        {
            DataTable summary = execbl.GetQrStatusSummary(batchId, df, dto, ReportBranchId);
            int total = 0, unused = 0, assigned = 0, blocked = 0, lost = 0;

            if (summary != null)
            {
                foreach (DataRow r in summary.Rows)
                {
                    string status = Convert.ToString(r["QrStatus"], CultureInfo.InvariantCulture);
                    int cnt = Convert.ToInt32(r["StatusCount"], CultureInfo.InvariantCulture);
                    total += cnt;
                    switch (status)
                    {
                        case "Unused": unused = cnt; break;
                        case "Assigned": assigned = cnt; break;
                        case "Blocked": blocked = cnt; break;
                        case "Lost": lost = cnt; break;
                    }
                }
            }

            litTotal.Text = total.ToString("N0", CultureInfo.InvariantCulture);
            litUnused.Text = unused.ToString("N0", CultureInfo.InvariantCulture);
            litAssigned.Text = assigned.ToString("N0", CultureInfo.InvariantCulture);
            litBlocked.Text = blocked.ToString("N0", CultureInfo.InvariantCulture);
            litLost.Text = lost.ToString("N0", CultureInfo.InvariantCulture);
            pnlSummary.Visible = true;
        }

        private void BindTrackingGrid(DataTable dt, string activeStatusFilter)
        {
            int totalRows = dt.Rows.Count;
            DataTable gridSource;

            if (totalRows > TrackingGridRowCap)
            {
                gridSource = dt.Clone();
                for (int i = 0; i < TrackingGridRowCap; i++)
                    gridSource.ImportRow(dt.Rows[i]);
            }
            else
            {
                gridSource = dt.Copy();
            }

            if (gridSource.Columns.Contains("QrCode"))
            {
                foreach (DataRow r in gridSource.Rows)
                    r["QrCode"] = MaskExecutiveQrForDisplay(Convert.ToString(r["QrCode"], CultureInfo.InvariantCulture));
            }

            gvTracking.DataSource = gridSource;
            gvTracking.DataBind();

            string countText;
            if (totalRows > TrackingGridRowCap)
                countText = string.Format(CultureInfo.InvariantCulture, "Showing first {0:N0} of {1:N0} records. Refine filters to see more.", TrackingGridRowCap, totalRows);
            else
                countText = string.Format(CultureInfo.InvariantCulture, "Showing {0:N0} record{1}.", totalRows, totalRows == 1 ? "" : "s");

            if (!string.IsNullOrWhiteSpace(activeStatusFilter))
                countText += " Filtered by status: " + activeStatusFilter + ".";

            litFilteredCount.Text = countText;
            pnlTracking.Visible = true;
        }

        private void ClearSummaryAndGrid()
        {
            pnlSummary.Visible = false;
            pnlTracking.Visible = false;
            gvTracking.DataSource = null;
            gvTracking.DataBind();
        }

        protected string GetStatusBadgeCss(object statusObj)
        {
            string s = Convert.ToString(statusObj, CultureInfo.InvariantCulture);
            switch (s)
            {
                case "Unused": return "badge bg-secondary";
                case "Assigned": return "badge bg-success";
                case "Blocked": return "badge bg-danger";
                case "Lost": return "badge bg-warning text-dark";
                default: return "badge bg-secondary";
            }
        }

        protected string FormatNullDash(object val)
        {
            string s = val == null || val == DBNull.Value ? null : Convert.ToString(val, CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(s) ? "—" : Server.HtmlEncode(s);
        }

        private void BindReportData(DataTable dt, string titleSuffix)
        {
            ClearMessage();
            RenderReportData(dt, titleSuffix);
        }

        private void RenderReportData(DataTable dt, string titleSuffix)
        {
            DataTable reportDt = CopyUnusedQrRowsForPrint(dt);

            if (reportDt != null && !reportDt.Columns.Contains("QrImage"))
                reportDt.Columns.Add("QrImage", typeof(byte[]));

            if (reportDt != null)
            {
                using (QRCodeGenerator gen = new QRCodeGenerator())
                {
                    foreach (DataRow r in reportDt.Rows)
                    {
                        string code = Convert.ToString(r["QrCode"], CultureInfo.InvariantCulture);
                        QRCodeData data = gen.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
                        PngByteQRCode png = new PngByteQRCode(data);
                        r["QrImage"] = png.GetGraphic(6);
                        r["QrCode"] = MaskExecutiveQrForDisplay(code);
                    }
                }
            }

            litReportTitle.Text = "Executive QR report" + titleSuffix;
            string reportPath = Server.MapPath("~/Reports/ExecutiveQrBatch.rdlc");

            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = reportPath;
            ReportViewer1.LocalReport.DataSources.Clear();

            ReportDataSource ds = new ReportDataSource("ExecutiveQrBatch", reportDt ?? new DataTable());
            ReportViewer1.LocalReport.DataSources.Add(ds);
            ReportViewer1.LocalReport.Refresh();
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            Export("PDF", "ExecutiveQrBatch.pdf");
        }

        protected void btnExportWord_Click(object sender, EventArgs e)
        {
            Export("WORDOPENXML", "ExecutiveQrBatch.docx");
        }

        private void RebindFromViewStateForExport()
        {
            if (!HasExecutiveModuleBranchContext(Session, ddlWorkBranch))
            {
                RefreshWorkBranchHintUi(showBranchRequiredIfMissing: true);
                return;
            }

            long? bid;
            DateTime? df;
            DateTime? dto;
            if (TryReadSavedFilter(out bid, out df, out dto))
            {
                string st = GetSelectedQrStatusFilter();
                DataTable dt = execbl.GetExecutiveQrsForReport(bid, df, dto, st, 10000, ReportBranchId);
                BindReportData(dt, BuildTitleSuffix(bid, df, dto));
                return;
            }

            long qBatch = 0;
            if (Request.QueryString["BatchId"] != null)
                long.TryParse(Request.QueryString["BatchId"], out qBatch);
            if (qBatch > 0)
            {
                string st = GetSelectedQrStatusFilter();
                DateTime? qf = ParseDate(txtBatchGenFrom);
                DateTime? qt = ParseDate(txtBatchGenTo);
                DataTable dt = execbl.GetExecutiveQrsForReport(qBatch, qf, qt, st, 10000, ReportBranchId);
                SaveFilterSnapshot(qBatch, qf, qt);
                BindReportData(dt, BuildTitleSuffix(qBatch, qf, qt));
            }
        }

        private void Export(string format, string fileName)
        {
            RebindFromViewStateForExport();

            if (ReportViewer1.LocalReport.DataSources.Count == 0)
            {
                ShowAlert("Please load a report before exporting.", "alert-warning");
                return;
            }

            try
            {
                Warning[] warnings;
                string[] streams;
                string mimeType;
                string encoding;
                string fileNameExtension;
                byte[] bytes = ReportViewer1.LocalReport.Render(format, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

                Response.Clear();
                Response.ContentType = mimeType;
                Response.AddHeader("Content-disposition", "attachment; filename=" + fileName);
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException)
                    throw;

                ShowAlert("Export failed. Please reload the report and try again.", "alert-danger");
            }
        }
    }
}

