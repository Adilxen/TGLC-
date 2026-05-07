using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace DataAccessLayer
{
    public class RoleWebFormAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public void SaveRoleWebForm(DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("InsertRoleWebforms", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@RoleId", Convert.ToInt32(dttable.Rows[i]["Role_Id"]));
                            cmd.Parameters.AddWithValue("@FormId", Convert.ToInt32(dttable.Rows[i]["Form_Id"]));
                            cmd.Parameters.AddWithValue("@InsertUser", Convert.ToInt32(InsertUser));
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
        public DataTable GetRoleWebForm(int RoleId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select rwf.Role_Id, r.Role_Name, rwf.Form_Id, wf.Form_Name, 0 as 'IsNew' from RoleWebForms rwf inner join Roles r on r.Role_Id = rwf.Role_Id inner join Webforms wf on wf.ID = rwf.Form_Id where rwf.Role_Id = @RoleId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@RoleId", RoleId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void DeleteRoleWebForm(DataTable dttable)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    int count = 0;
                    int roleid;
                    int formid;

                    List<int> values = new List<int>();
                    List<int> values1 = new List<int>();
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dttable.Rows.Count; i++)
                        {
                            roleid = Convert.ToInt32(dttable.Rows[i]["Role_Id"]);
                            formid = Convert.ToInt32(dttable.Rows[i]["Form_Id"]);
                            values.Add(formid);
                            values1.Add(roleid);
                        }
                        string valueString = string.Join(",", values);
                        string value1String = string.Join(",", values1);

                        SqlCommand cmd = new SqlCommand("Delete from RoleWebForms where Role_Id in (" + value1String + ") and Form_Id not in (" + valueString + ")", con);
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
        public DataTable GetRoles()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Roles WHERE Active = 1", con);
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
        public DataTable GetWebForms()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from WebForms Where Active = 1", con);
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
    }
}
