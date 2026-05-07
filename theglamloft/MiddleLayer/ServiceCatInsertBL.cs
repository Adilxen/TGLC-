using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceCatInsertBL
    {
        ServiceCatAddDAL addServiceCat = new ServiceCatAddDAL();
        public DataTable InsertServiceCat(string CategoryName, string CategoryDesc, string image, int InsertUser)
        {
            return addServiceCat.InsertServiceCat(CategoryName, CategoryDesc, image, InsertUser); 
        }
        public DataTable FilterServiceCat(int CategoryId)
        {
            return addServiceCat.FilterServiceCat(CategoryId);
        }
        public DataTable UpdateServiceCat(int CategoryId, string CategoryName, string CategoryDesc, string Image, int ModifyUser, DateTime ModifyDate)
        {
            return addServiceCat.UpdateServiceCat(CategoryId, CategoryName, CategoryDesc, Image, ModifyUser, ModifyDate);
        }
        public DataTable GetServiceCat()
        {
            return addServiceCat.GetServiceCat();
        }
        public DataTable FilterCategoryName(int CategoryId, string CategoryName)
        {
            return addServiceCat.FilterCategoryName(CategoryId, CategoryName);
        }

        public DataTable UpdateServiceCatWithoutImage(int CategoryId, string CategoryName, string CategoryDesc, string Image, int ModifyUser, DateTime ModifyDate)
        {
            return addServiceCat.UpdateServiceCatWithoutImage(CategoryId,CategoryName,CategoryDesc, Image, ModifyUser, ModifyDate);
        }
    }
}
