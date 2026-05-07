using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class DeleteEmloyeeBL
    {
        DeleteEmployeeDAL DelEmpDALobj = new DeleteEmployeeDAL();


        public DataTable DeleteEmployee(int EmployeeId, int UserId)
        {
            return DelEmpDALobj.DeleteEmployee(EmployeeId, UserId);
        }
    }
}
