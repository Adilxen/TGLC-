using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class DealInsertBL
    {
        DealInsertDAL insertdealdal = new DealInsertDAL();

        public DataTable GetDeal()
        {
            return insertdealdal.GetDeal();
        }

        public DataTable GetService()
        {
            return insertdealdal.GetService();
        }

        public DataTable CheckDuplicateonAdd(string DealName)
        {
            return insertdealdal.CheckDeplicateonAdd(DealName);
        }

        public DataTable SaveDeal(string DealName, decimal DealPrice, int DealType, int CatId, int UserId, string image)
        {
            return insertdealdal.SaveDeal(DealName, DealPrice, DealType, CatId, UserId,image);
        }

        public void UpdateDealService(DataTable dttable, int InsertUser)
        {
            insertdealdal.UpdateDealService(dttable, InsertUser);
        }

        public void SaveDealService(DataTable dttable, int UserId)
        {
            insertdealdal.SaveDealService(dttable, UserId);
        }
        public DataTable CheckDataForUpdate(int id, int ServiceId)
        {
            return insertdealdal.CheckDataForUpdate(id, ServiceId);
        }
        public DataTable GetDealEdit(int Dealid)
        {
            return insertdealdal.GetDealEdit(Dealid);
        }
        public DataTable GetDealServiceEdit(int Dealid)
        {
            return insertdealdal.GetDealServiceEdit(Dealid);
        }

        public DataTable CheckDuplicateonedit(int id)
        {
            return insertdealdal.CheckDuplicateonedit(id);
        }

        public DataTable UpdateDeal(string DealName, decimal DealPrice, int Userid, int Dealid)
        {
            return insertdealdal.UpdateDeal(DealName, DealPrice, Userid, Dealid);
        }

        public void DeleteDealService(DataTable dttable, int Userid)
        {
            insertdealdal.DeleteDealService(dttable, Userid);
        }

        public DataTable DeleteDeal(int id, int userid)
        {
            return insertdealdal.DeleteDeal(id, userid);
        }

        public DataTable GetDealCategory()
        {
            return insertdealdal.GetDealCategory();
        }
    }
}