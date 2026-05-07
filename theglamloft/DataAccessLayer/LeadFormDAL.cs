using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class LeadDAL
{
    string constr = ConfigurationManager.ConnectionStrings["model"].ToString(); public class Lead
    {
        public string Customer_Name { get; set; }
        public string Phone_No { get; set; }
        public string Description { get; set; }
        public int Medium { get; set; }
        public string Branch { get; set; }
        public int Insert_User { get; set; }
    }
    public int InsertLead(Lead lead)
    {
        int result = 0;

        SqlConnection conn = new SqlConnection(constr);
        {
            using (SqlCommand cmd = new SqlCommand("InsertCustomer_Lead", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Customer_Name", lead.Customer_Name);
                cmd.Parameters.AddWithValue("@Phone_No", lead.Phone_No);
                cmd.Parameters.AddWithValue("@Medium", lead.Medium);
                cmd.Parameters.AddWithValue("@Description", lead.Description);
                cmd.Parameters.AddWithValue("@Branch", lead.Branch);
                cmd.Parameters.AddWithValue("@Insert_User", lead.Insert_User);

                conn.Open();
                result = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        return result; // -1 = duplicate, 1 = success
    }
}
