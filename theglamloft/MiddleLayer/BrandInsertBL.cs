using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BrandInsertBL
    {
        BrandAddDAL addBrand = new BrandAddDAL();
        public DataTable InsertBrand(string BrandName, int InsertUser)
        {
            return addBrand.InsertBrand(BrandName, InsertUser);
        }
        public DataTable FilterBrand(int BrandId)
        {
            return addBrand.FilterBrand(BrandId);
        }
        public DataTable UpdateBrand(int BrandId, string BrandName, int ModifyUser, DateTime ModifyDate)
        {
            return addBrand.UpdateBrand(BrandId, BrandName, ModifyUser, ModifyDate);
        }
        
        public DataTable FilterBrandName(int BrandId, string BrandName)
        {
            return addBrand.FilterBrandName(BrandId, BrandName);
        }
    }
}
