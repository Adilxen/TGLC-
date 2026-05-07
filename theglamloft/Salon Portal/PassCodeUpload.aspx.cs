using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class PassCodeUpload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
        }

        protected void btnUploadPassCode_Click(object sender, EventArgs e)
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

            if (fupExcel.HasFile)
            {
                string fileExtension = Path.GetExtension(fupExcel.FileName).ToLower();
                if (fileExtension == ".xls" || fileExtension == ".xlsx")
                {
                    imgImage.ImageUrl = "/Documents_Server/doc.png"; // Ensure the file exists
                    imgImage.Visible = true;
                    using (var package = new ExcelPackage(fupExcel.FileContent))
                    {
                        // Accept EPPlus License Terms
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                        // Validate Column Headers
                        if (worksheet.Cells[1, 1].Text != "Branch" || worksheet.Cells[1, 2].Text != "PassCode" || worksheet.Cells[1, 3].Text != "Duration_In_Hrs" || worksheet.Cells[1, 4].Text != "Status")
                        {
                            lblimageMessage.Text = "Invalid Excel format! Ensure first row contains 'Branch', 'PassCode', 'Duration_In_Hrs', and 'Status'.";
                            lblimageMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Create DataTable
                        DataTable dt = new DataTable();
                        dt.Columns.Add("Branch", typeof(int));
                        dt.Columns.Add("PassCode", typeof(string));
                        dt.Columns.Add("Duration_In_Hrs", typeof(int));
                        dt.Columns.Add("Status", typeof(int));
                        dt.Columns.Add("Active", typeof(int));
                        dt.Columns.Add("Insert_User", typeof(int));  // Default: 1 (Admin or System)
                        dt.Columns.Add("Insert_Date", typeof(DateTime)); // Default: GETDATE()

                        HashSet<string> excelPassCodes = new HashSet<string>(); // To track duplicates
                        List<string> duplicateInExcel = new List<string>();

                        // Read Data from Excel
                        for (int row = 2; row <= worksheet.Dimension.End.Row; row++) // Start from row 2
                        {
                            int branch = Convert.ToInt32(worksheet.Cells[row, 1].Value);
                            string passCode = worksheet.Cells[row, 2].Text.Trim();
                            int duration = Convert.ToInt32(worksheet.Cells[row, 3].Value);
                            string status = worksheet.Cells[row, 4].Text.Trim();

                            if (excelPassCodes.Contains(passCode))
                            {
                                duplicateInExcel.Add(passCode);
                            }
                            else
                            {
                                excelPassCodes.Add(passCode);
                                dt.Rows.Add(branch, passCode, duration, status, 1, 1, userTime); // 1 as default Insert_User
                            }
                        }

                        // Check for Duplicates in Excel
                        if (duplicateInExcel.Count > 0)
                        {
                            lblimageMessage.Text = "Duplicate Pass Codes found in Excel: " + string.Join(", ", duplicateInExcel);
                            lblimageMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Check for Duplicates in Database
                        List<string> duplicateInDB = GetDuplicatePassCodesFromDB(excelPassCodes);
                        if (duplicateInDB.Count > 0)
                        {
                            lblimageMessage.Text = "Duplicate Pass Codes already exist in the database: " + string.Join(", ", duplicateInDB);
                            lblimageMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Insert Data into Database
                        InsertDataIntoDatabase(dt);
                        lblimageMessage.Text = "Data uploaded successfully!";
                        lblimageMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    lblimageMessage.Text = "Invalid file format. Please upload an Excel file.";
                }
            }
            else
            {
                lblimageMessage.Text = "Please select a file to upload.";
            }
        }

        // ✅ Checks for Duplicates in Database
        private List<string> GetDuplicatePassCodesFromDB(HashSet<string> passCodes)
        {
            List<string> existingPassCodes = new List<string>();
            string connString = ConfigurationManager.ConnectionStrings["model"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT PassCode FROM internet_passcode WHERE PassCode IN ('" + string.Join("','", passCodes) + "')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            existingPassCodes.Add(reader["PassCode"].ToString());
                        }
                    }
                }
            }
            return existingPassCodes;
        }

        // ✅ Inserts Data into `internet_passcode` Table
        private void InsertDataIntoDatabase(DataTable dt)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["model"].ConnectionString; // Read from web.config

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
                {
                    bulkCopy.DestinationTableName = "internet_passcode"; // Your SQL Table Name

                    // Map Excel columns to SQL table columns
                    bulkCopy.ColumnMappings.Add("Branch", "Branch");
                    bulkCopy.ColumnMappings.Add("PassCode", "PassCode");
                    bulkCopy.ColumnMappings.Add("Duration_In_Hrs", "Duration_In_Hrs");
                    bulkCopy.ColumnMappings.Add("Status", "Status");
                    bulkCopy.ColumnMappings.Add("Active", "Active");
                    bulkCopy.ColumnMappings.Add("Insert_User", "Insert_User");
                    bulkCopy.ColumnMappings.Add("Insert_Date", "Insert_Date");

                    try
                    {
                        bulkCopy.WriteToServer(dt);
                        lblimageMessage.Text = "Data uploaded successfully.";
                    }
                    catch (Exception ex)
                    {
                        lblimageMessage.Text = "Error: " + ex.Message;
                    }
                }
            }
        }
    }
}
