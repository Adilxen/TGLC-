using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;


namespace MiddleLayer
{
    public class AddControlFormBL
    {
        AddControlFormDAL addcontroldal = new AddControlFormDAL();

        public string GetCode()
        {
            return addcontroldal.GetLastCode();
        }

        public DataTable GetMasterAccount()
        {
            return addcontroldal.GetMasterAccount();
        }

        public DataTable CheckDuplication(string Title)
        {
            return addcontroldal.CheckDuplication(Title);
        }

        public DataTable SaveAccount(string Code, string Title, int Master, int User)
        {
            return addcontroldal.SaveAccount(Code, Title, Master, User);
        }

        public DataTable GetDataForEdit(int id)
        {
            return addcontroldal.GetDataForEdit(id);
        }

        public DataTable UpdateControlAccount(string Title, int User, int Id)
        {
            return addcontroldal.UpdateControlAccount(Title, User, Id);
        }


    }
}
