using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceDetailDeleteBL
    {
        ServiceDetailDeleteDAL DelServDetailDALobj = new ServiceDetailDeleteDAL();
        public DataTable DeleteServiceRecipe(int RecipeId, int UserId)
        {
            return DelServDetailDALobj.DeleteServiceRecipe(RecipeId, UserId);
        }
    }
}
