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
    public class UserRoleMappingDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable GetUsers()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select User_Id, User_Name from Users where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetRole()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select Role_Id, Role_Name from Roles where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public void SaveUserRole(DataTable dttable, int Userid)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    int count = 0;
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dttable.Rows.Count; i++)
                        {
                            SqlCommand cmd = new SqlCommand("InsertUserRole", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(dttable.Rows[i]["User_Id"]));
                            cmd.Parameters.AddWithValue("@RoleId", Convert.ToInt32(dttable.Rows[i]["Role_Id"]));
                            cmd.Parameters.AddWithValue("@InsertUser", Convert.ToInt32(Userid));
                            cmd.ExecuteNonQuery();
                            count += 1;
                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public DataTable GetUserRole(int Userid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select ur.User_Id, u.User_Name, ur.Role_Id, r.Role_Name, 0 as 'IsNew' from UserRoles ur inner join Users u on u.User_Id = ur.User_Id inner join Roles r on r.Role_Id = ur.Role_Id where ur.User_Id = @userid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@userid", Userid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteUserRole(DataTable dttable)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    int count = 0;
                    int userid;
                    int roleid;
                    List<int> values = new List<int>();
                    List<int> values1 = new List<int>();
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dttable.Rows.Count; i++)
                        {
                            userid = Convert.ToInt32(dttable.Rows[i]["User_Id"]);
                            roleid = Convert.ToInt32(dttable.Rows[i]["Role_Id"]);
                            values.Add(roleid);
                            values1.Add(userid);
                        }
                        string valueString = string.Join(",", values);
                        string value1String = string.Join(",", values1);

                        SqlCommand cmd = new SqlCommand("Delete from UserRoles where User_Id in (" + value1String + ") and Role_Id not in (" + valueString + ")", con);
                        cmd.CommandType = System.Data.CommandType.Text;
                        cmd.ExecuteNonQuery();
                        count += 1;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}