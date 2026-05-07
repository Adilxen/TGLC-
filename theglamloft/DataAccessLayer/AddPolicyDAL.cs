using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class AddPolicyDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetEmployee(string EmployeeCode, string EmployeeName, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetEmployeesLookup", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", 0);
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@PhoneNo", "");
            cmd.Parameters.AddWithValue("@JoiningDate", null);
            cmd.Parameters.AddWithValue("@EmpCategory", "");
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetBranch()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Branch where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public DataTable GetOffDays()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Days", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public int GetEmployeeid(string employeecode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Employee_Id from Employees where Employee_Code = @code", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", employeecode);
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int employeeid = Convert.ToInt32(result);
                return employeeid;
            }
            else
            {
                return 0;
            }
        }


        public DataTable CheckDuplication(int employeeid) //changes in DAL due to FS-569 added condtion Active = 1 in where clause
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Payroll_Policy where employee_id = @id and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", employeeid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void SavePolicy(int Employeeid, int Branchid, int Offday, int Leaveallow, int Noofleaves, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int User, DataTable dtinouttime)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("InsertPayrollPolicy ", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Employeeid", Employeeid);
                    cmd.Parameters.AddWithValue("@Branchid", Branchid);
                    cmd.Parameters.AddWithValue("@Offday", Offday);
                    cmd.Parameters.AddWithValue("@Leaveallow", Leaveallow);
                    cmd.Parameters.AddWithValue("@Noofleaves", Noofleaves);
                    cmd.Parameters.AddWithValue("@Halfdayallow", Halfdayallow);
                    cmd.Parameters.AddWithValue("@Halfdayhours", Halfdayhours);
                    cmd.Parameters.AddWithValue("@Noofhalfday", Noofhalfday);
                    cmd.Parameters.AddWithValue("@Advanceallow", Advanceallow);
                    cmd.Parameters.AddWithValue("@Loanallow", Loanallow);
                    cmd.Parameters.AddWithValue("@User", User);
                    cmd.ExecuteNonQuery();

                    int Count = 0;
                    if (dtinouttime != null && dtinouttime.Rows.Count > 0)
                    {
                        for (int i = 0; i <= dtinouttime.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("InsertEmployeeInOutTime", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@EmployeeId", Employeeid);
                            cmdDetail.Parameters.AddWithValue("@DayId", Convert.ToInt32(dtinouttime.Rows[i]["Day_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Intime", Convert.ToDateTime(dtinouttime.Rows[i]["Time_In"]));
                            cmdDetail.Parameters.AddWithValue("@outtime", Convert.ToDateTime(dtinouttime.Rows[i]["Time_Out"]));
                            cmdDetail.Parameters.AddWithValue("@User", User);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                        objTrans.Commit();
                    }
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public DataTable GetMasterDataForEdit(int policyid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select\r\n\tpp.Policy_Id,\r\n\te.Employee_Code,\r\n\te.Employee_Name,\r\n\tpp.Branch_Id,\r\n\tpp.Off_Day,\r\n\tpp.Leave_Allow,\r\n\tpp.No_Of_Leaves,\r\n\tpp.Half_Day_Allow,\r\n\tpp.No_Of_HalfDay,\r\n\tpp.Half_Day_Hours,\r\n\tpp.Advance_Allow,\r\n\tpp.Loan_Allow\r\nfrom Payroll_Policy pp\r\ninner join Employees e on e.Employee_Id = pp.Employee_Id\r\nwhere pp.Policy_Id = @PolicyId", con);
            cmd.Parameters.AddWithValue("@PolicyId", policyid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetGridviewData(int Employeeid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select\r\n\tet.Day_Id,\r\n\td.Day_Name as Day,\r\n\tConvert(varchar(30),et.In_Time,100) as Time_In,\r\n\tConvert(varchar,et.Out_Time,100) as Time_Out\r\n, \r\n 0 as IsNew From Employee_InOutTime et\r\ninner join Days d on d.Day_Id = et.Day_Id\r\nwhere Employee_Id = @employeeid order by et.Day_Id", con);
            cmd.Parameters.AddWithValue("@employeeid", Employeeid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }


        public void UpdatePolicy (int Offday, int Leaveallow, int Noofleave, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int updateuser, int Policyid, DataTable dtinouttime, int Employeeid)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("UpdatePayrollPolicy ", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Offday",Offday);
                    cmd.Parameters.AddWithValue("@Leaveallow",Leaveallow);
                    cmd.Parameters.AddWithValue("@Noofleave",Noofleave);
                    cmd.Parameters.AddWithValue("@Halfdayallow",Halfdayallow);
                    cmd.Parameters.AddWithValue("@Halfdayhours",Halfdayhours);
                    cmd.Parameters.AddWithValue("@Noofhalfday",Noofhalfday);
                    cmd.Parameters.AddWithValue("@Advanceallow",Advanceallow);
                    cmd.Parameters.AddWithValue("@Loanallow",Loanallow);
                    cmd.Parameters.AddWithValue("@UpdateUser",updateuser);
                    cmd.Parameters.AddWithValue("@policyid",Policyid);
                    cmd.ExecuteNonQuery();

                    int Count = 0;
                    if (dtinouttime != null && dtinouttime.Rows.Count > 0)
                    {
                        for (int i = 0; i <= dtinouttime.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("UpdateEmployeeInOutTime", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@Intime", dtinouttime.Rows[i]["Time_In"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Outtme", dtinouttime.Rows[i]["Time_Out"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Updateuser",updateuser);
                            cmdDetail.Parameters.AddWithValue("@Employeeid", Employeeid);
                            cmdDetail.Parameters.AddWithValue("@Dayid", dtinouttime.Rows[i]["Day_Id"].ToString());
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                        objTrans.Commit();
                    }
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }


        public void UpdateAllEmployeePolicy(int Offday, int Leaveallow, int Noofleave, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int updateuser, int branchid, DataTable dtinouttime)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("UpdatePayrollPolicyAll", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Offday", Offday);
                    cmd.Parameters.AddWithValue("@Leaveallow", Leaveallow);
                    cmd.Parameters.AddWithValue("@Noofleave", Noofleave);
                    cmd.Parameters.AddWithValue("@Halfdayallow", Halfdayallow);
                    cmd.Parameters.AddWithValue("@Halfdayhours", Halfdayhours);
                    cmd.Parameters.AddWithValue("@Noofhalfday", Noofhalfday);
                    cmd.Parameters.AddWithValue("@Advanceallow", Advanceallow);
                    cmd.Parameters.AddWithValue("@Loanallow", Loanallow);
                    cmd.Parameters.AddWithValue("@UpdateUser", updateuser);
                    cmd.Parameters.AddWithValue("@branchid", branchid);
                    cmd.ExecuteNonQuery();

                    int Count = 0;
                    if (dtinouttime != null && dtinouttime.Rows.Count > 0)
                    {
                        for (int i = 0; i <= dtinouttime.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("UpdateEmployeeInOutTimeAll", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@Intime", dtinouttime.Rows[i]["Time_In"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Outtme", dtinouttime.Rows[i]["Time_Out"].ToString());
                            cmdDetail.Parameters.AddWithValue("@Updateuser", updateuser);
                            cmdDetail.Parameters.AddWithValue("@branchid", branchid);
                            cmdDetail.Parameters.AddWithValue("@Dayid", dtinouttime.Rows[i]["Day_Id"].ToString());
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                        objTrans.Commit();
                    }
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public int Employeewisebrancid(string Employeecode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Branch_Id from Employees where Employee_Code = @code", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", Employeecode);
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int branchid = Convert.ToInt32(result);
                return branchid;
            }
            else
            {
                return 0;
            }
        }
    }
    
}
