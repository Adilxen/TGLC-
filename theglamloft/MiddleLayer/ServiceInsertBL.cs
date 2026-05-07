using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceInsertBL
    {
        ServiceAddDAL addService = new ServiceAddDAL();
        public DataTable InsertService(int ServiceCode, string ServiceName, string ServiceDesc, decimal ServicePrice, int ServiceCat, int Gender, string ServiceImage, int points, int totalpoints, decimal minamt, decimal disamt, decimal appamount, string AccountNo, int InsertUser)
        {
            return addService.InsertService(ServiceCode, ServiceName, ServiceDesc, ServicePrice, ServiceCat, Gender, ServiceImage, points,totalpoints, minamt, disamt, appamount, AccountNo, InsertUser);
        }
        public DataTable FilterService(int ServiceId)
        {
            return addService.FilterService(ServiceId);
        }
        public DataTable UpdateService(int ServiceId, int ServiceCode, string ServiceName, string ServiceDesc, decimal ServicePrice, int ServiceCat, int Gender, string ServiceImage, int point, int totalpoint, decimal minamt, decimal discountamount, decimal appamount, int ModifyUser, DateTime ModifyDate)
        {
            return addService.UpdateService(ServiceId, ServiceCode, ServiceName, ServiceDesc, ServicePrice, ServiceCat, Gender, ServiceImage, point, totalpoint, minamt, discountamount, appamount, ModifyUser, ModifyDate);
        }
        public string GetServiceCode()
        {
            return addService.GetServiceCode();
        }
        public DataTable GetServiceCat()
        {
            return addService.GetServiceCat();
        }
        public DataTable GetGender()
        {
            return addService.GetGender();
        }
        public DataTable FilterServiceName(int ServiceId, string ServiceName)
        {
            return addService.FilterServiceName(ServiceId, ServiceName);
        }
        public DataTable CheckControlAccount(string Title)
        {
            return addService.CheckControlAccount(Title);
        }
        public string GetLastAccountNo()
        {
            return addService.GetLastAccountNo();
        }
    }
}
