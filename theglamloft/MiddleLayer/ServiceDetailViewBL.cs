using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceDetailViewBL
    {
        ServiceDetailViewDAL RecipeDALobj = new ServiceDetailViewDAL();
        public DataTable AdminGetServiceRecipeMaster()
        {
            return RecipeDALobj.AdminGetServiceRecipeMaster();
        }
        public DataTable FilterServiceRecipeMaster(string ServiceName, string RecipeName, string CategoryName, int Gender, int PageNo, int NoofRecord)
        {
            return RecipeDALobj.FilterServiceRecipeMaster(ServiceName, RecipeName, CategoryName, Gender, PageNo, NoofRecord);
        }
        public DataTable FilterServiceRecipeMaster1(int PageNo, int NoofRecord)
        {
            return RecipeDALobj.FilterServiceRecipeMaster1(PageNo, NoofRecord);
        }
        public DataTable GetGender()
        {
            return RecipeDALobj.GetGender();
        }
    }
}
