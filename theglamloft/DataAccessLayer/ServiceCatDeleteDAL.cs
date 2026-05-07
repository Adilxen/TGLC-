using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace DataAccessLayer
{
    public class ServiceCatDeleteDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteServiceCat(int CategoryId, int UserId)
        {
            DataTable dt1 = RDependancy(CategoryId);
            if (dt1.Rows.Count > 0)
            {
                return dt1;
            }
            else
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(constr))
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE ServiceCat SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId  WHERE Category_Id = @CategoryId", con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
                            cmd.Parameters.AddWithValue("@UserId", UserId);
                            DataTable dt = new DataTable();
                            SqlDataAdapter sda = new SqlDataAdapter(cmd);
                            sda.Fill(dt);
                            return dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
        public DataTable RDependancy(int CategoryId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("Select * from Services WHERE Active = 1 AND Service_Category = @CategoryId", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
                        DataTable dt = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // This below method i was using when user was selecting single category from dropdown in AddServiceForm before Popup implement
        //public DataTable RDependancy(int CategoryId)
        //{
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(constr))
        //        {
        //            using (SqlCommand cmd = new SqlCommand("Select * from Services WHERE Active = 1 AND Service_Category = @CategoryId", con))
        //            {
        //                cmd.CommandType = CommandType.Text;
        //                cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
        //                DataTable dt = new DataTable();
        //                SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //                sda.Fill(dt);
        //                return dt;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}
