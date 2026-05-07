using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace DataAccessLayer
{
    public class AppointmentAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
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
        public DataTable AdminGetCustomers(int BranchId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomersLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@MobileNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CNIC", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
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
        public DataTable FilterCustomer(string CustomerCode, string CustomerName,  string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomersLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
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
        public DataTable GetAvailableTimeSlots(string AppointmentDate ,int BranchId, int CustomerId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetAppointmentSlot", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(CustomerId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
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
        public DataTable GetAvailableTimeSlotsonEdit(string AppointmentDate, int BranchId, int CustomerId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetAppointmentSlotonEdit", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(CustomerId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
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

        public DataTable SaveAppointmentMaster(int CustomerId, string CustomerName, string CustomerCode, string CustPhoneNo, decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int BranchId, int InsertUser, int serviceperson,int confirmation, int viacall, int viamsg, string comment, int confirm, int cancel, int reschedule, int reccure,DataTable dtServices)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {                
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertAppointmentMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@CustPhoneNo", CustPhoneNo);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@AdvanceAmount", AdvanceAmount);
                    cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlotId", TimeSlotId);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@ServicePerson", serviceperson);
                    cmd.Parameters.AddWithValue("@confirmation", confirmation);
                    cmd.Parameters.AddWithValue("@viacall", viacall);
                    cmd.Parameters.AddWithValue("@viamessage", viamsg);
                    cmd.Parameters.AddWithValue("@Comment", comment);
                    cmd.Parameters.AddWithValue("@confirm", confirm);
                    cmd.Parameters.AddWithValue("@cancel", cancel);
                    cmd.Parameters.AddWithValue("@Reschedule", reschedule);
                    cmd.Parameters.AddWithValue("@Reccure", reccure);

                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtServices != null && dtServices.Rows.Count > 0)
                        for (int i = 0; i <= dtServices.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertAppointmentDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(dtServices.Rows[i]["Service_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtServices.Rows[i]["Service_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@DealId", Convert.ToDecimal(dtServices.Rows[i]["DealId"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }

                    if (CustPhoneNo != "" && CustomerCode != "")
                    {
                        SqlCommand cmdCustomer = new SqlCommand("AdminInsertCustomer", objConn, objTrans);
                        cmdCustomer.CommandType = System.Data.CommandType.StoredProcedure;
                        cmdCustomer.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                        cmdCustomer.Parameters.AddWithValue("@CustomerName", CustomerName);
                        cmdCustomer.Parameters.AddWithValue("@CustomerSO_WO", "");
                        cmdCustomer.Parameters.AddWithValue("@MobileNo", CustPhoneNo);
                        cmdCustomer.Parameters.AddWithValue("@CNIC", "");
                        cmdCustomer.Parameters.AddWithValue("@RegistrationDate", AppointmentDate);
                        cmdCustomer.Parameters.AddWithValue("@BranchId", BranchId);
                        cmdCustomer.Parameters.AddWithValue("@InsertUser", InsertUser);
                        cmdCustomer.ExecuteNonQuery();
                    }
                    SqlCommand cmd1 = new SqlCommand("AdminGetAppointmentNo", objConn, objTrans);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd1);
                    sda.Fill(dt);
                    objTrans.Commit();
                    return dt;                    
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                    return null;

                }
                finally
                {                    
                    objConn.Close();
                }                
            }
        }
        public DataTable GetMasterDataForEdit(int AppointmentId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Appointment_Master where Appointment_Id = @AppointmentId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetAppointmentServices(int AppointmentId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select ad.Service_Id, s.Service_Name, Price as Service_Amount, Appointment_Date, am.TimeSlot_Id, ts.TimeSlot_Description as Time, ad.Deal_id, 0 as 'IsNew' from Appointment_Detail ad inner join Services s on s.Service_Id = ad.Service_Id inner join Appointment_Master am on am.Appointment_Id = ad.AppointmentMaster_Id inner join TimeSlots ts on ts.TimeSlot_Id = am.TimeSlot_Id where am.Appointment_Id = @AppointmentId and ad.Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        
        public DataTable CheckAppointmentSale(int AppointmentId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminCheckAppointmentSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int id, int servid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Appointment_Detail where AppointmentMaster_Id = @id and Service_Id = @servid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@servid", servid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        //ye case run hoga jb User ny sirf Master table ki changes ki hain lekin service wohi hy.
        //ya service delete krky phr wohi service dubara add krli to
        public DataTable UpdateAppointment(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int reccure, DataTable dtProducts, int proid)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateAppointmentMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@AdvanceAmount", AdvanceAmount);
                    cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlotId", TimeSlotId);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@reccure", reccure);
                    cmd.ExecuteNonQuery();
                    
                    SqlCommand cmd1 = new SqlCommand("Select Appointment_No from Appointment_Master where Appointment_Id = @AppointmentId", objConn, objTrans);
                    cmd1.Parameters.AddWithValue("@AppointmentId", id);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd1);
                    sda.Fill(dt);
                    objTrans.Commit();
                    return dt;
                }
                catch (Exception)
                {
                    objTrans.Rollback();
                    return null;
                }
                finally
                {
                    objConn.Close();
                }
            }
        }
        public DataTable UpdateMasterInsertDetail(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int person, int reccure, DataTable dtServices)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateAppointmentMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@AdvanceAmount", AdvanceAmount);
                    cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlotId", TimeSlotId);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@serviceperson", person);
                    cmd.Parameters.AddWithValue("@reccure", reccure);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtServices != null && dtServices.Rows.Count > 0)
                        for (int i = 0; i <= dtServices.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertAppointmentDetailonEdit", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(dtServices.Rows[i]["Service_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtServices.Rows[i]["Service_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@DealId", Convert.ToDecimal(dtServices.Rows[i]["Deal_Id"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@AppointmentMasterId", id);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }

                    SqlCommand cmd1 = new SqlCommand("Select Appointment_No from Appointment_Master where Appointment_Id = @AppointmentId", objConn, objTrans);
                    cmd1.Parameters.AddWithValue("@AppointmentId", id);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd1);
                    sda.Fill(dt);
                    objTrans.Commit();
                    return dt;
                }
                catch (Exception)
                {
                    objTrans.Rollback();
                    return null;
                }
                finally
                {
                    objConn.Close();
                }
            }
        }
        public DataTable DeleteAppointService(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int person, DataTable dtServices)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateAppointmentMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@AdvanceAmount", AdvanceAmount);
                    cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlotId", TimeSlotId);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@serviceperson", person);
                    cmd.ExecuteNonQuery();

                    int count = 0;
                    int appid = 0;
                    int servid = 0;
                    List<int> values = new List<int>();
                    if (dtServices != null && dtServices.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtServices.Rows.Count; i++)
                        {
                            appid = id;
                            servid = Convert.ToInt32(dtServices.Rows[i]["Service_Id"]);
                            values.Add(servid);
                        }
                        string valuestring = string.Join(",", values);
                        SqlCommand cmddetail = new SqlCommand("Update Appointment_Detail set Active = 0, Modify_User = " + UpdateUser + " , Modify_Date = GETDATE() where AppointmentMaster_Id = " + id + " and Service_Id not in (" + valuestring + ")", objConn, objTrans);
                        
                        cmd.CommandType = System.Data.CommandType.Text;
                        cmddetail.ExecuteNonQuery();
                        count += 1;

                    }

                    SqlCommand cmd1 = new SqlCommand("Select Appointment_No from Appointment_Master where Appointment_Id = @AppointmentId", objConn, objTrans);
                    cmd1.Parameters.AddWithValue("@AppointmentId", id);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd1);
                    sda.Fill(dt);
                    objTrans.Commit();
                    return dt;
                }
                catch (Exception)
                {

                    objTrans.Rollback();
                    return null;
                }
                finally
                {
                    objConn.Close();
                }

            }
        }

        public void DeleteAppointMaster(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Appointment_Master set Active = 0 where Appointment_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteAppointDetail(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Appointment_Detail set Active = 0 where AppoinmentMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteAllAppointService( int UpdateUser, int id)
        {            
            
           SqlConnection objConn = new SqlConnection(constr);
           objConn.Open();
           SqlCommand cmddetail = new SqlCommand("Update Appointment_Detail set Active = 0, Modify_User = @UpdateUser, Modify_Date = GETDATE() where AppointmentMaster_Id = @id", objConn);
           cmddetail.CommandType = CommandType.Text;
           cmddetail.Parameters.AddWithValue("@UpdateUser", UpdateUser);
           cmddetail.Parameters.AddWithValue("@id", id);
           cmddetail.ExecuteNonQuery();    
            objConn.Close();
        }
        public DataTable CheckCustomerIdinApp(string mobileno, string AppointmentDate, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("CheckCust_inAppointMaster", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void updatefllowup(int confirmation, bool viacall, bool viamsg, string comment, bool confirm, bool cancel, bool reschedule, int appointment_id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("UpdateCustomerFollowup", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@confirmation", confirmation);
            cmd.Parameters.AddWithValue("@viacall", viacall);
            cmd.Parameters.AddWithValue("@viamsg", viamsg);
            cmd.Parameters.AddWithValue("@comment", comment);
            cmd.Parameters.AddWithValue("@confirm", confirm);
            cmd.Parameters.AddWithValue("@cancel", cancel);
            cmd.Parameters.AddWithValue("@reschedule", reschedule);
            cmd.Parameters.AddWithValue("@appointment_id", appointment_id);
            cmd.ExecuteNonQuery();
            con.Close();

        }


        public DataTable CheckUpdateFollowup(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Appointment_Master where Appointment_Id = @id and confirmation = 1", con);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@id",id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void updateonlymaster (decimal totalamount, decimal advanceamount, DateTime appointmentdate, int timeslot, int updateuser, int id, int serviceperson, int recuure)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("AdminUpdateAppointmentMaster", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TotalAmount", totalamount);
            cmd.Parameters.AddWithValue("@AdvanceAmount", advanceamount);
            cmd.Parameters.AddWithValue("@AppointmentDate", appointmentdate);
            cmd.Parameters.AddWithValue("@TimeSlotId", timeslot);
            cmd.Parameters.AddWithValue("@UpdateUser", updateuser);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@serviceperson", serviceperson);
            cmd.Parameters.AddWithValue("@reccure", recuure);
            cmd.ExecuteNonQuery();
            con.Close();
        }



        public DataTable GetDealServices(int dealid)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("SELECT \r\n    ds.service_id AS Service_Id, \r\n    s.Service_Name AS Service_Name, \r\n    s.Service_Price AS Service_Amount, \r\n    d.Deal_Price, \r\n    CAST(ROUND((d.Deal_Price) / (SELECT COUNT(*) FROM Deal_Services WHERE deal_id = @dealid), 2) AS DECIMAL(10, 2)) AS Actual_Price,\r\n    '1' AS IsNew \r\nFROM \r\n    Deal_Services ds\r\nINNER JOIN \r\n    Deal d ON d.Deal_Id = ds.Deal_Id\r\nINNER JOIN \r\n    Services s ON s.service_id = ds.Service_Id\r\nWHERE \r\n    d.deal_id = @dealid;", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@dealid", dealid);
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
    }

    
}
