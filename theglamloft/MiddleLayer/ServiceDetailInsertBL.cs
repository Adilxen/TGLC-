using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceDetailInsertBL
    {
        ServiceDetailAddDAL addServiceRecipe = new ServiceDetailAddDAL();
        public void InsertServiceRecipeMaster(int ServiceId, string RecipeName, int Duration, string ServiceImage, int Gender, int InsertUser, DataTable ServiceRecipeDetail)
        {
            addServiceRecipe.InsertServiceRecipeMaster(ServiceId, RecipeName, Duration, ServiceImage, Gender, InsertUser, ServiceRecipeDetail);
        }
        public void UpdateServiceRecipeMaster(int RecipeMasterId, int ServiceId, string RecipeName, int Duration, string ServiceImage, int Gender, int ModifyUser, DateTime ModifyDate, DataTable dtRecipeDetail, List<int> deletedDetailIds = null)
        {
            addServiceRecipe.UpdateServiceRecipeMaster(RecipeMasterId, ServiceId, RecipeName, Duration, ServiceImage, Gender, ModifyUser, ModifyDate, dtRecipeDetail, deletedDetailIds);
        }
        public DataTable GetGender()
        {
            return addServiceRecipe.GetGender();
        }
        public DataTable GetServices()
        {
            return addServiceRecipe.GetServices();
        }
        public DataTable GetProducts()
        {
            return addServiceRecipe.GetProducts();
        }
        public DataTable AdminGetServiceProduct(int ServiceId)
        {
            return addServiceRecipe.AdminGetServiceProduct(ServiceId);
        }
        public DataTable AdminGetRecipeDetail(int RecipeMasterId)
        {
            return addServiceRecipe.AdminGetRecipeDetail(RecipeMasterId);
        }
        public DataTable FilterServiceProduct(int SPMId, int ServiceId, int ProductId)
        {
            return addServiceRecipe.FilterServiceProduct(SPMId, ServiceId, ProductId);
        }
        public DataTable FilterRecipeName(int ServiceId, string RecipeName)
        {
            return addServiceRecipe.FilterRecipeName(ServiceId, RecipeName);
        }
        public DataTable FilterServiceRecipeMaster(int RecipeMasterId)
        {
            return addServiceRecipe.FilterServiceRecipeMaster(RecipeMasterId);
        }
        
        /// <summary>
        /// Get Recipe Master by Service Id - to check if recipe already exists
        /// </summary>
        public DataTable GetRecipeMasterByServiceId(int ServiceId)
        {
            return addServiceRecipe.GetRecipeMasterByServiceId(ServiceId);
        }
        
        /// <summary>
        /// Get Recipe Details by Service Id - to load existing recipe details
        /// </summary>
        public DataTable GetRecipeDetailByServiceId(int ServiceId)
        {
            return addServiceRecipe.GetRecipeDetailByServiceId(ServiceId);
        }
    }
}
