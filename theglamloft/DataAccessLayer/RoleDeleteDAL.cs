using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DataAccessLayer
{
    public class RoleDeleteDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteRole(int RoleId, int UserId)
        {
            DataTable dt1 = RDependancy(RoleId);
            if (dt1.Rows.Count > 0)
            {
                return dt1;
            }
            else
            {
                try
                {
                    SqlConnection con = new SqlConnection(constr);
                    SqlCommand cmd = new SqlCommand("UPDATE Roles SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE Role_Id = @RoleId", con);
                    cmd.Parameters.AddWithValue("@RoleId", RoleId);
                    cmd.Parameters.AddWithValue("@UserId", UserId);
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

        public DataTable RDependancy(int RoleId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from UserRoles where Role_Id = @RoleId", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@RoleId", RoleId);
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