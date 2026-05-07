using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace DataAccessLayer
{
    public class AddEmployeeDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public void InsertEmployee(string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int InsertUser, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, DataTable dtBenefits)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objCon = new SqlConnection(constr))
            {
                try
                {
                    objCon.Open();
                    objTrans = objCon.BeginTransaction();
                    
                    SqlCommand cmd = new SqlCommand("AdminInsertEmployee", objCon, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                    cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                    cmd.Parameters.AddWithValue("@EmployeeLastName", EmployeeLastName);
                    cmd.Parameters.AddWithValue("@EmployeeFatherName", EmployeeFatherName);
                    cmd.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                    cmd.Parameters.AddWithValue("@EmployeeAddress", EmployeeAddress);
                    cmd.Parameters.AddWithValue("@EmployeeZipCode", EmployeeZipCode);
                    cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    cmd.Parameters.AddWithValue("@CNIC", CNIC);
                    cmd.Parameters.AddWithValue("@CNICExpDate", CNICExpDate);
                    cmd.Parameters.AddWithValue("@EmpCategory", EmpCategory);
                    cmd.Parameters.AddWithValue("@YearsOfExperience", YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Availability", Availability);
                    cmd.Parameters.AddWithValue("@VaccinationId", Vaccination);
                    cmd.Parameters.AddWithValue("@Certification", Certification);
                    cmd.Parameters.AddWithValue("@Skills", Skills);
                    cmd.Parameters.AddWithValue("@JoinDate", JoinDate);
                    cmd.Parameters.AddWithValue("@EmployeeSalary", EmployeeSalary);
                    cmd.Parameters.AddWithValue("@Benefits", Benefits);
                    //cmd.Parameters.AddWithValue("@BenefitPer", BenefitPer);
                    cmd.Parameters.AddWithValue("@EmployeeType", EmployeeType);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@FileName1", FileName1);
                    cmd.Parameters.AddWithValue("@FileType1", FileType1);
                    cmd.Parameters.AddWithValue("@FilePath1", FilePath1);
                    cmd.Parameters.AddWithValue("@FileCat1", Convert.ToString("CNIC Front"));
                    cmd.Parameters.AddWithValue("@FileName2", FileName2);
                    cmd.Parameters.AddWithValue("@FileType2", FileType2);
                    cmd.Parameters.AddWithValue("@FilePath2", FilePath2);
                    cmd.Parameters.AddWithValue("@FileCat2", Convert.ToString("CNIC Back"));
                    cmd.Parameters.AddWithValue("@FileName3", FileName3);
                    cmd.Parameters.AddWithValue("@FileType3", FileType3);
                    cmd.Parameters.AddWithValue("@FilePath3", FilePath3);
                    cmd.Parameters.AddWithValue("@FileCat3", Convert.ToString("NOC"));
                    cmd.Parameters.AddWithValue("@FileName4", FileName4);
                    cmd.Parameters.AddWithValue("@FileType4", FileType4);
                    cmd.Parameters.AddWithValue("@FilePath4", FilePath4);
                    cmd.Parameters.AddWithValue("@FileCat4", Convert.ToString("Resume"));
                    cmd.Parameters.AddWithValue("@FileName5", FileName5);
                    cmd.Parameters.AddWithValue("@FileType5", FileType5);
                    cmd.Parameters.AddWithValue("@FilePath5", FilePath5);
                    cmd.Parameters.AddWithValue("@FileCat5", Convert.ToString("Certificate"));
                    cmd.Parameters.AddWithValue("@FileName6", FileName6);
                    cmd.Parameters.AddWithValue("@FileType6", FileType6);
                    cmd.Parameters.AddWithValue("@FilePath6", FilePath6);
                    cmd.Parameters.AddWithValue("@FileCat6", Convert.ToString("Degree"));
                    cmd.ExecuteNonQuery();

                    int Count = 0;
                    if(dtBenefits != null && dtBenefits.Rows.Count > 0)
                    {
                        for(int i = 0; i <= dtBenefits.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdBenefit = new SqlCommand("AdminInsertEmployeeBenefit", objCon, objTrans);
                            cmdBenefit.CommandType = CommandType.StoredProcedure;
                            cmdBenefit.Parameters.AddWithValue("@BenefitId", Convert.ToInt32(dtBenefits.Rows[i]["BenefitId"]));
                            cmdBenefit.Parameters.AddWithValue("@BenefitAmount", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Amount"]));
                            cmdBenefit.Parameters.AddWithValue("@BenefitPercent", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Percent"]));
                            cmdBenefit.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdBenefit.ExecuteNonQuery();
                            Count += 1;
                        }
                    }

                    objTrans.Commit();

                }
                catch (Exception ex)
                {
                    objTrans.Rollback();
                }
                finally
                {
                    objCon.Close();
                }
            }

            
        }

        public DataTable FilterEmployee(int EmployeeId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Employees Where Employee_Id = @EmployeeId", con);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable UpdateEmployee(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int ModifyUser, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);

                // Create a SqlCommand object to execute the stored procedure
                SqlCommand cmd = new SqlCommand("AdminUpdateEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                int documentId1 = GetDocumentId(EmployeeId, "CNIC Front");
                int documentId2 = GetDocumentId(EmployeeId, "CNIC Back");
                int documentId3 = GetDocumentId(EmployeeId, "NOC");
                int documentId4 = GetDocumentId(EmployeeId, "Resume");
                int documentId5 = GetDocumentId(EmployeeId, "Certificate");
                int documentId6 = GetDocumentId(EmployeeId, "Degree");
                // Add the parameters for the stored procedure
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                cmd.Parameters.AddWithValue("@EmployeeLastName", EmployeeLastName);
                cmd.Parameters.AddWithValue("@EmployeeFatherName", EmployeeFatherName);
                cmd.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                cmd.Parameters.AddWithValue("@EmployeeAddress", EmployeeAddress);
                cmd.Parameters.AddWithValue("@EmployeeZipCode", EmployeeZipCode);
                cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@CNICExpDate", CNICExpDate);
                cmd.Parameters.AddWithValue("@EmpCategory", EmpCategory);
                cmd.Parameters.AddWithValue("@YearsOfExperience", YearsOfExperience);
                cmd.Parameters.AddWithValue("@Availability", Availability);
                cmd.Parameters.AddWithValue("@VaccinationId", Vaccination);
                cmd.Parameters.AddWithValue("@Certification", Certification);
                cmd.Parameters.AddWithValue("@Skills", Skills);
                cmd.Parameters.AddWithValue("@JoinDate", JoinDate);
                cmd.Parameters.AddWithValue("@EmployeeSalary", EmployeeSalary);
                cmd.Parameters.AddWithValue("@Benefits", Benefits);
                cmd.Parameters.AddWithValue("@BenefitPer", BenefitPer);
                cmd.Parameters.AddWithValue("@EmployeeType", EmployeeType);
                cmd.Parameters.AddWithValue("@Modify_User", ModifyUser);
                //cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@DocumentId1", documentId1);
                cmd.Parameters.AddWithValue("@FileName1", FileName1);
                cmd.Parameters.AddWithValue("@FileType1", FileType1);
                cmd.Parameters.AddWithValue("@FilePath1", FilePath1);
                cmd.Parameters.AddWithValue("@FileCat1", Convert.ToString("CNIC Front"));
                cmd.Parameters.AddWithValue("@DocumentId2", documentId2);
                cmd.Parameters.AddWithValue("@FileName2", FileName2);
                cmd.Parameters.AddWithValue("@FileType2", FileType2);
                cmd.Parameters.AddWithValue("@FilePath2", FilePath2);
                cmd.Parameters.AddWithValue("@FileCat2", Convert.ToString("CNIC Back"));
                cmd.Parameters.AddWithValue("@DocumentId3", documentId3);
                cmd.Parameters.AddWithValue("@FileName3", FileName3);
                cmd.Parameters.AddWithValue("@FileType3", FileType3);
                cmd.Parameters.AddWithValue("@FilePath3", FilePath3);
                cmd.Parameters.AddWithValue("@FileCat3", Convert.ToString("NOC"));
                cmd.Parameters.AddWithValue("@DocumentId4", documentId4);
                cmd.Parameters.AddWithValue("@FileName4", FileName4);
                cmd.Parameters.AddWithValue("@FileType4", FileType4);
                cmd.Parameters.AddWithValue("@FilePath4", FilePath4);
                cmd.Parameters.AddWithValue("@FileCat4", Convert.ToString("Resume"));
                cmd.Parameters.AddWithValue("@DocumentId5", documentId5);
                cmd.Parameters.AddWithValue("@FileName5", FileName5);
                cmd.Parameters.AddWithValue("@FileType5", FileType5);
                cmd.Parameters.AddWithValue("@FilePath5", FilePath5);
                cmd.Parameters.AddWithValue("@FileCat5", Convert.ToString("Certificate"));
                cmd.Parameters.AddWithValue("@DocumentId6", documentId6);
                cmd.Parameters.AddWithValue("@FileName6", FileName6);
                cmd.Parameters.AddWithValue("@FileType6", FileType6);
                cmd.Parameters.AddWithValue("@FilePath6", FilePath6);
                cmd.Parameters.AddWithValue("@FileCat6", Convert.ToString("Degree"));

                // Open the connection to the database
                con.Open();
                int result = cmd.ExecuteNonQuery();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int GetDocumentId(int employeeId, string fileCategory)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("SELECT Document_Id FROM UploadDocument WHERE Employee_Id = @EmployeeId AND Doc_Category = @FileCategory", con);
                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                cmd.Parameters.AddWithValue("@FileCategory", fileCategory);

                con.Open();
                object result = (int)cmd.ExecuteScalar();
                con.Close();

                if (result != null && result != DBNull.Value)
                {
                    int documentId = (int)result;
                    return documentId;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetEmployeecode()
        {
            try
            {
                string Employee_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Employee_Code)) FROM Employees", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Employee_Code = result.ToString();
                    if (Employee_Code == "")
                    {
                        Employee_Code = "0000";
                    }
                    con.Close();
                    return Employee_Code;
                }
                else
                {
                    con.Close();
                    return "0000";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetEmp_Category()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Emp_Category", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetBenefits()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Benefits WHERE Active = 1", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public DataTable GetCommissionBenefit()
        //{
        //    try
        //    {
        //        SqlConnection con = new SqlConnection(constr);
        //        SqlCommand cmd = new SqlCommand("select * from Benefits WHERE Active = 1 and Benefit_Name = 'Commission'", con);
        //        cmd.CommandType = System.Data.CommandType.Text;
        //        DataTable dt = new DataTable();
        //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //        sda.Fill(dt);
        //        return dt;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Branch", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAvailability()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Availability", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetVaccination()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Vaccination", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //using this Filter to check duplication of Mob/CNIC
        public DataTable FilterEmpCNIC_Mob(string EmployeeCode, string CNIC, string MobileNo)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Employees Where Employee_Code = @EmployeeCode OR Employee_CNIC = @CNIC OR Phone_No = @PhoneNo", con);
                cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@PhoneNo", MobileNo);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public DataTable GetBenefitType(int BenefitId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetBenefitType", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BenefitId", BenefitId);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetBenefitType()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Benefits_Type WHERE Active = 1", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetEmployeeBenefitonEdit(int EmployeeId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select eb.BenefitId, b.Benefit_Name, eb.Benefit_Amount, eb.Benefit_Percent, 0 as 'IsNew' from Employee_Benefits eb inner join Benefits b on b.Benefit_Id = eb.BenefitId inner join Employees e on e.Employee_Id = eb.EmployeeId where eb.EmployeeId = @EmployeeId and eb.Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int id, int benefitid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Employee_Benefits where EmployeeId = @id and BenefitId = @benefitid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@benefitid", benefitid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void UpdateEmployeeandBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits, int BenefitId)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateEmployee", objConn, objTrans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int documentId1 = GetDocumentId(EmployeeId, "CNIC Front");
                    int documentId2 = GetDocumentId(EmployeeId, "CNIC Back");
                    int documentId3 = GetDocumentId(EmployeeId, "NOC");
                    int documentId4 = GetDocumentId(EmployeeId, "Resume");
                    int documentId5 = GetDocumentId(EmployeeId, "Certificate");
                    int documentId6 = GetDocumentId(EmployeeId, "Degree");
                    // Add the parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                    cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                    cmd.Parameters.AddWithValue("@EmployeeLastName", EmployeeLastName);
                    cmd.Parameters.AddWithValue("@EmployeeFatherName", EmployeeFatherName);
                    cmd.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                    cmd.Parameters.AddWithValue("@EmployeeAddress", EmployeeAddress);
                    cmd.Parameters.AddWithValue("@EmployeeZipCode", EmployeeZipCode);
                    cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    cmd.Parameters.AddWithValue("@CNIC", CNIC);
                    cmd.Parameters.AddWithValue("@CNICExpDate", CNICExpDate);
                    cmd.Parameters.AddWithValue("@EmpCategory", EmpCategory);
                    cmd.Parameters.AddWithValue("@YearsOfExperience", YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Availability", Availability);
                    cmd.Parameters.AddWithValue("@VaccinationId", Vaccination);
                    cmd.Parameters.AddWithValue("@Certification", Certification);
                    cmd.Parameters.AddWithValue("@Skills", Skills);
                    cmd.Parameters.AddWithValue("@JoinDate", JoinDate);
                    cmd.Parameters.AddWithValue("@EmployeeSalary", EmployeeSalary);
                    cmd.Parameters.AddWithValue("@Benefits", Benefits);
                    cmd.Parameters.AddWithValue("@BenefitPer", BenefitPer);
                    cmd.Parameters.AddWithValue("@EmployeeType", EmployeeType);
                    //cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@DocumentId1", documentId1);
                    cmd.Parameters.AddWithValue("@FileName1", FileName1);
                    cmd.Parameters.AddWithValue("@FileType1", FileType1);
                    cmd.Parameters.AddWithValue("@FilePath1", FilePath1);
                    cmd.Parameters.AddWithValue("@FileCat1", Convert.ToString("CNIC Front"));
                    cmd.Parameters.AddWithValue("@DocumentId2", documentId2);
                    cmd.Parameters.AddWithValue("@FileName2", FileName2);
                    cmd.Parameters.AddWithValue("@FileType2", FileType2);
                    cmd.Parameters.AddWithValue("@FilePath2", FilePath2);
                    cmd.Parameters.AddWithValue("@FileCat2", Convert.ToString("CNIC Back"));
                    cmd.Parameters.AddWithValue("@DocumentId3", documentId3);
                    cmd.Parameters.AddWithValue("@FileName3", FileName3);
                    cmd.Parameters.AddWithValue("@FileType3", FileType3);
                    cmd.Parameters.AddWithValue("@FilePath3", FilePath3);
                    cmd.Parameters.AddWithValue("@FileCat3", Convert.ToString("NOC"));
                    cmd.Parameters.AddWithValue("@DocumentId4", documentId4);
                    cmd.Parameters.AddWithValue("@FileName4", FileName4);
                    cmd.Parameters.AddWithValue("@FileType4", FileType4);
                    cmd.Parameters.AddWithValue("@FilePath4", FilePath4);
                    cmd.Parameters.AddWithValue("@FileCat4", Convert.ToString("Resume"));
                    cmd.Parameters.AddWithValue("@DocumentId5", documentId5);
                    cmd.Parameters.AddWithValue("@FileName5", FileName5);
                    cmd.Parameters.AddWithValue("@FileType5", FileType5);
                    cmd.Parameters.AddWithValue("@FilePath5", FilePath5);
                    cmd.Parameters.AddWithValue("@FileCat5", Convert.ToString("Certificate"));
                    cmd.Parameters.AddWithValue("@DocumentId6", documentId6);
                    cmd.Parameters.AddWithValue("@FileName6", FileName6);
                    cmd.Parameters.AddWithValue("@FileType6", FileType6);
                    cmd.Parameters.AddWithValue("@FilePath6", FilePath6);
                    cmd.Parameters.AddWithValue("@FileCat6", Convert.ToString("Degree"));
                    cmd.Parameters.AddWithValue("@Modify_User", UpdateUser);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtBenefits != null && dtBenefits.Rows.Count > 0)
                        for (int i = 0; i <= dtBenefits.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminUpdateEmployeeBenefit", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@BenefitId", Convert.ToInt32(dtBenefits.Rows[i]["BenefitId"]));
                            cmdDetail.Parameters.AddWithValue("@BenefitAmount", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@BenefitPercent", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Percent"]));
                            cmdDetail.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                            //cmdDetail.Parameters.AddWithValue("@BenefitId", BenefitId);
                            cmdDetail.Parameters.AddWithValue("@id", EmployeeId);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public void UpdateEmployeeInsertBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateEmployee", objConn, objTrans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int documentId1 = GetDocumentId(EmployeeId, "CNIC Front");
                    int documentId2 = GetDocumentId(EmployeeId, "CNIC Back");
                    int documentId3 = GetDocumentId(EmployeeId, "NOC");
                    int documentId4 = GetDocumentId(EmployeeId, "Resume");
                    int documentId5 = GetDocumentId(EmployeeId, "Certificate");
                    int documentId6 = GetDocumentId(EmployeeId, "Degree");
                    // Add the parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                    cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                    cmd.Parameters.AddWithValue("@EmployeeLastName", EmployeeLastName);
                    cmd.Parameters.AddWithValue("@EmployeeFatherName", EmployeeFatherName);
                    cmd.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                    cmd.Parameters.AddWithValue("@EmployeeAddress", EmployeeAddress);
                    cmd.Parameters.AddWithValue("@EmployeeZipCode", EmployeeZipCode);
                    cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    cmd.Parameters.AddWithValue("@CNIC", CNIC);
                    cmd.Parameters.AddWithValue("@CNICExpDate", CNICExpDate);
                    cmd.Parameters.AddWithValue("@EmpCategory", EmpCategory);
                    cmd.Parameters.AddWithValue("@YearsOfExperience", YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Availability", Availability);
                    cmd.Parameters.AddWithValue("@VaccinationId", Vaccination);
                    cmd.Parameters.AddWithValue("@Certification", Certification);
                    cmd.Parameters.AddWithValue("@Skills", Skills);
                    cmd.Parameters.AddWithValue("@JoinDate", JoinDate);
                    cmd.Parameters.AddWithValue("@EmployeeSalary", EmployeeSalary);
                    cmd.Parameters.AddWithValue("@Benefits", Benefits);
                    cmd.Parameters.AddWithValue("@BenefitPer", BenefitPer);
                    cmd.Parameters.AddWithValue("@EmployeeType", EmployeeType);
                    //cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@DocumentId1", documentId1);
                    cmd.Parameters.AddWithValue("@FileName1", FileName1);
                    cmd.Parameters.AddWithValue("@FileType1", FileType1);
                    cmd.Parameters.AddWithValue("@FilePath1", FilePath1);
                    cmd.Parameters.AddWithValue("@FileCat1", Convert.ToString("CNIC Front"));
                    cmd.Parameters.AddWithValue("@DocumentId2", documentId2);
                    cmd.Parameters.AddWithValue("@FileName2", FileName2);
                    cmd.Parameters.AddWithValue("@FileType2", FileType2);
                    cmd.Parameters.AddWithValue("@FilePath2", FilePath2);
                    cmd.Parameters.AddWithValue("@FileCat2", Convert.ToString("CNIC Back"));
                    cmd.Parameters.AddWithValue("@DocumentId3", documentId3);
                    cmd.Parameters.AddWithValue("@FileName3", FileName3);
                    cmd.Parameters.AddWithValue("@FileType3", FileType3);
                    cmd.Parameters.AddWithValue("@FilePath3", FilePath3);
                    cmd.Parameters.AddWithValue("@FileCat3", Convert.ToString("NOC"));
                    cmd.Parameters.AddWithValue("@DocumentId4", documentId4);
                    cmd.Parameters.AddWithValue("@FileName4", FileName4);
                    cmd.Parameters.AddWithValue("@FileType4", FileType4);
                    cmd.Parameters.AddWithValue("@FilePath4", FilePath4);
                    cmd.Parameters.AddWithValue("@FileCat4", Convert.ToString("Resume"));
                    cmd.Parameters.AddWithValue("@DocumentId5", documentId5);
                    cmd.Parameters.AddWithValue("@FileName5", FileName5);
                    cmd.Parameters.AddWithValue("@FileType5", FileType5);
                    cmd.Parameters.AddWithValue("@FilePath5", FilePath5);
                    cmd.Parameters.AddWithValue("@FileCat5", Convert.ToString("Certificate"));
                    cmd.Parameters.AddWithValue("@DocumentId6", documentId6);
                    cmd.Parameters.AddWithValue("@FileName6", FileName6);
                    cmd.Parameters.AddWithValue("@FileType6", FileType6);
                    cmd.Parameters.AddWithValue("@FilePath6", FilePath6);
                    cmd.Parameters.AddWithValue("@FileCat6", Convert.ToString("Degree"));
                    cmd.Parameters.AddWithValue("@Modify_User", UpdateUser);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtBenefits != null && dtBenefits.Rows.Count > 0)
                        for (int i = 0; i <= dtBenefits.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertEmployeeBenefitonEdit", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@BenefitId", Convert.ToInt32(dtBenefits.Rows[i]["BenefitId"]));
                            cmdDetail.Parameters.AddWithValue("@BenefitAmount", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@BenefitPercent", Convert.ToInt32(dtBenefits.Rows[i]["Benefit_Percent"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception)
                {
                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public void DeleteEmployeeBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateEmployee", objConn, objTrans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int documentId1 = GetDocumentId(EmployeeId, "CNIC Front");
                    int documentId2 = GetDocumentId(EmployeeId, "CNIC Back");
                    int documentId3 = GetDocumentId(EmployeeId, "NOC");
                    int documentId4 = GetDocumentId(EmployeeId, "Resume");
                    int documentId5 = GetDocumentId(EmployeeId, "Certificate");
                    int documentId6 = GetDocumentId(EmployeeId, "Degree");
                    // Add the parameters for the stored procedure
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                    cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                    cmd.Parameters.AddWithValue("@EmployeeLastName", EmployeeLastName);
                    cmd.Parameters.AddWithValue("@EmployeeFatherName", EmployeeFatherName);
                    cmd.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                    cmd.Parameters.AddWithValue("@EmployeeAddress", EmployeeAddress);
                    cmd.Parameters.AddWithValue("@EmployeeZipCode", EmployeeZipCode);
                    cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    cmd.Parameters.AddWithValue("@CNIC", CNIC);
                    cmd.Parameters.AddWithValue("@CNICExpDate", CNICExpDate);
                    cmd.Parameters.AddWithValue("@EmpCategory", EmpCategory);
                    cmd.Parameters.AddWithValue("@YearsOfExperience", YearsOfExperience);
                    cmd.Parameters.AddWithValue("@Availability", Availability);
                    cmd.Parameters.AddWithValue("@VaccinationId", Vaccination);
                    cmd.Parameters.AddWithValue("@Certification", Certification);
                    cmd.Parameters.AddWithValue("@Skills", Skills);
                    cmd.Parameters.AddWithValue("@JoinDate", JoinDate);
                    cmd.Parameters.AddWithValue("@EmployeeSalary", EmployeeSalary);
                    cmd.Parameters.AddWithValue("@Benefits", Benefits);
                    cmd.Parameters.AddWithValue("@BenefitPer", BenefitPer);
                    cmd.Parameters.AddWithValue("@EmployeeType", EmployeeType);
                    //cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@DocumentId1", documentId1);
                    cmd.Parameters.AddWithValue("@FileName1", FileName1);
                    cmd.Parameters.AddWithValue("@FileType1", FileType1);
                    cmd.Parameters.AddWithValue("@FilePath1", FilePath1);
                    cmd.Parameters.AddWithValue("@FileCat1", Convert.ToString("CNIC Front"));
                    cmd.Parameters.AddWithValue("@DocumentId2", documentId2);
                    cmd.Parameters.AddWithValue("@FileName2", FileName2);
                    cmd.Parameters.AddWithValue("@FileType2", FileType2);
                    cmd.Parameters.AddWithValue("@FilePath2", FilePath2);
                    cmd.Parameters.AddWithValue("@FileCat2", Convert.ToString("CNIC Back"));
                    cmd.Parameters.AddWithValue("@DocumentId3", documentId3);
                    cmd.Parameters.AddWithValue("@FileName3", FileName3);
                    cmd.Parameters.AddWithValue("@FileType3", FileType3);
                    cmd.Parameters.AddWithValue("@FilePath3", FilePath3);
                    cmd.Parameters.AddWithValue("@FileCat3", Convert.ToString("NOC"));
                    cmd.Parameters.AddWithValue("@DocumentId4", documentId4);
                    cmd.Parameters.AddWithValue("@FileName4", FileName4);
                    cmd.Parameters.AddWithValue("@FileType4", FileType4);
                    cmd.Parameters.AddWithValue("@FilePath4", FilePath4);
                    cmd.Parameters.AddWithValue("@FileCat4", Convert.ToString("Resume"));
                    cmd.Parameters.AddWithValue("@DocumentId5", documentId5);
                    cmd.Parameters.AddWithValue("@FileName5", FileName5);
                    cmd.Parameters.AddWithValue("@FileType5", FileType5);
                    cmd.Parameters.AddWithValue("@FilePath5", FilePath5);
                    cmd.Parameters.AddWithValue("@FileCat5", Convert.ToString("Certificate"));
                    cmd.Parameters.AddWithValue("@DocumentId6", documentId6);
                    cmd.Parameters.AddWithValue("@FileName6", FileName6);
                    cmd.Parameters.AddWithValue("@FileType6", FileType6);
                    cmd.Parameters.AddWithValue("@FilePath6", FilePath6);
                    cmd.Parameters.AddWithValue("@FileCat6", Convert.ToString("Degree"));
                    cmd.Parameters.AddWithValue("@Modify_User", UpdateUser);
                    cmd.ExecuteNonQuery();

                    int count = 0;
                    int empid = 0;  //employeeId
                    int benid = 0;  //benefitId
                    List<int> values = new List<int>();
                    if (dtBenefits != null && dtBenefits.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtBenefits.Rows.Count; i++)
                        {
                            empid = EmployeeId;
                            benid = Convert.ToInt32(dtBenefits.Rows[i]["BenefitId"]);
                            values.Add(benid);
                        }
                        string valuestring = string.Join(",", values);
                        SqlCommand cmddetail = new SqlCommand("Update Employee_Benefits set Active = 0, Modify_User = " + UpdateUser + " , Modify_Date = GETDATE() where EmployeeId = " + EmployeeId + " and BenefitId not in (" + valuestring + ")", objConn, objTrans);

                        cmd.CommandType = System.Data.CommandType.Text;
                        cmddetail.ExecuteNonQuery();
                        count += 1;

                    }
                    else
                    {
                        if (dtBenefits != null && dtBenefits.Rows.Count == 0)
                        {
                            SqlCommand cmddetail = new SqlCommand("Update Employee_Benefits set Active = 0, Modify_User = " + UpdateUser + " , Modify_Date = GETDATE() where EmployeeId = " + EmployeeId + " ", objConn, objTrans);

                            cmd.CommandType = System.Data.CommandType.Text;
                            cmddetail.ExecuteNonQuery();
                        }
                    }

                    
                    objTrans.Commit();
                }
                catch (Exception)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }

            }
        }

        public DataTable GetEmployeeType()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Employee_Type where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}