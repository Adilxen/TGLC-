using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ServiceDetailDeleteDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteServiceRecipe(int RecipeId, int UserId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("Update ServiceRecipeMaster SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE RecipeMaster_Id = @RecipeId Update ServiceRecipeDetail Set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId Where RecipeMaster_Id = @RecipeId", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@RecipeId", RecipeId);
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

}

