using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BrandDeleteBL
    {
        BrandDeleteDAL DelBrandDALobj = new BrandDeleteDAL();
        public DataTable DeleteBrand(int BrandId, int UserId)
        {
            return DelBrandDALobj.DeleteBrand(BrandId, UserId);
        }
    }
}
