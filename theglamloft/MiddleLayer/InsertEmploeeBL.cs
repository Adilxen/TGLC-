using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using DataAccessLayer;

namespace MiddleLayer
{
    public class InsertEmploeeBL
    {
        AddEmployeeDAL addemployee = new AddEmployeeDAL();

        public void InsertEmployee(string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int InsertUser, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, DataTable dtBenefits)
        {
            addemployee.InsertEmployee(EmployeeCode, EmployeeName, EmployeeLastName, EmployeeFatherName, EmployeeEmail, EmployeeAddress, EmployeeZipCode, PhoneNo, CNIC, CNICExpDate, EmpCategory, YearsOfExperience, Availability, Vaccination, Certification, Skills, JoinDate, EmployeeSalary, Benefits, BenefitPer, EmployeeType, InsertUser, BranchId, FileName1, FileType1, FilePath1, FileName2, FileType2, FilePath2, FileName3, FileType3, FilePath3, FileName4, FileType4, FilePath4, FileName5, FileType5, FilePath5, FileName6, FileType6, FilePath6, dtBenefits);
        }

        public DataTable FilterEmployee(int EmployeeId)
        {
            return addemployee.FilterEmployee(EmployeeId);
        }
        public void UpdateEmployee(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int ModifyUser, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6)
        {
             addemployee.UpdateEmployee(EmployeeId, EmployeeCode, EmployeeName, EmployeeLastName, EmployeeFatherName, EmployeeEmail, EmployeeAddress, EmployeeZipCode, PhoneNo, CNIC, CNICExpDate, EmpCategory, YearsOfExperience, Availability, Vaccination, Certification, Skills, JoinDate, EmployeeSalary, Benefits, BenefitPer, EmployeeType, ModifyUser, BranchId, FileName1, FileType1, FilePath1, FileName2, FileType2, FilePath2, FileName3, FileType3, FilePath3, FileName4, FileType4, FilePath4, FileName5, FileType5, FilePath5, FileName6, FileType6, FilePath6);

        }

        public string GetEmployeecode() 
        { 
            return addemployee.GetEmployeecode(); 
        }

        public DataTable GetEmp_Category()
        {
            return addemployee.GetEmp_Category();
        }

        public DataTable GetBenefits()
        {
            return addemployee.GetBenefits();
        }
        //public DataTable GetCommissionBenefit()
        //{
        //    return addemployee.GetCommissionBenefit();
        //}
        public DataTable GetBranch()
        {
            return addemployee.GetBranch();
        }
        public DataTable GetAvailability()
        {
            return addemployee.GetAvailability();
        }
        public DataTable GetVaccination()
        {
            return addemployee.GetVaccination();
        }
        public DataTable FilterEmpCNIC_Mob(string EmployeeCode, string CNIC, string MobileNo)
        {
            return addemployee.FilterEmpCNIC_Mob(EmployeeCode, CNIC, MobileNo);
        }
        public DataTable GetBenefitType(int BenefitId)
        {
            return addemployee.GetBenefitType(BenefitId);
        }
        public DataTable GetBenefitType()
        {
            return addemployee.GetBenefitType();
        }
        public DataTable GetEmployeeBenefitonEdit(int EmployeeId)
        {
            return addemployee.GetEmployeeBenefitonEdit(EmployeeId);
        }
        public DataTable CheckDataForUpdate(int id, int benefitid)
        {
            return addemployee.CheckDataForUpdate(id, benefitid);
        }
        public void UpdateEmployeeandBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits, int BenefitId)
        {
            addemployee.UpdateEmployeeandBenefit(EmployeeId, EmployeeCode, EmployeeName, EmployeeLastName, EmployeeFatherName, EmployeeEmail, EmployeeAddress, EmployeeZipCode, PhoneNo, CNIC, CNICExpDate, EmpCategory, YearsOfExperience, Availability, Vaccination, Certification, Skills, JoinDate, EmployeeSalary, Benefits, BenefitPer, EmployeeType, BranchId, FileName1, FileType1, FilePath1, FileName2, FileType2, FilePath2, FileName3, FileType3, FilePath3, FileName4, FileType4, FilePath4, FileName5, FileType5, FilePath5, FileName6, FileType6, FilePath6, UpdateUser, dtBenefits, BenefitId);
        }
        public void UpdateEmployeeInsertBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits)
        {
            addemployee.UpdateEmployeeInsertBenefit(EmployeeId, EmployeeCode, EmployeeName, EmployeeLastName, EmployeeFatherName, EmployeeEmail, EmployeeAddress, EmployeeZipCode, PhoneNo, CNIC, CNICExpDate, EmpCategory, YearsOfExperience, Availability, Vaccination, Certification, Skills, JoinDate, EmployeeSalary, Benefits, BenefitPer, EmployeeType, BranchId, FileName1, FileType1, FilePath1, FileName2, FileType2, FilePath2, FileName3, FileType3, FilePath3, FileName4, FileType4, FilePath4, FileName5, FileType5, FilePath5, FileName6, FileType6, FilePath6, UpdateUser, dtBenefits);
        }

        public void DeleteEmployeeBenefit(int EmployeeId, string EmployeeCode, string EmployeeName, string EmployeeLastName, string EmployeeFatherName, string EmployeeEmail, string EmployeeAddress, string EmployeeZipCode, string PhoneNo, string CNIC, DateTime CNICExpDate, int EmpCategory, int YearsOfExperience, int Availability, int Vaccination, string Certification, string Skills, DateTime JoinDate, decimal EmployeeSalary, int Benefits, decimal BenefitPer, int EmployeeType, int BranchId, string FileName1, string FileType1, string FilePath1, string FileName2, string FileType2, string FilePath2, string FileName3, string FileType3, string FilePath3, string FileName4, string FileType4, string FilePath4, string FileName5, string FileType5, string FilePath5, string FileName6, string FileType6, string FilePath6, int UpdateUser, DataTable dtBenefits)
        {
            addemployee.DeleteEmployeeBenefit(EmployeeId, EmployeeCode, EmployeeName, EmployeeLastName, EmployeeFatherName, EmployeeEmail, EmployeeAddress, EmployeeZipCode, PhoneNo, CNIC, CNICExpDate, EmpCategory, YearsOfExperience, Availability, Vaccination, Certification, Skills, JoinDate, EmployeeSalary, Benefits, BenefitPer, EmployeeType, BranchId, FileName1, FileType1, FilePath1, FileName2, FileType2, FilePath2, FileName3, FileType3, FilePath3, FileName4, FileType4, FilePath4, FileName5, FileType5, FilePath5, FileName6, FileType6, FilePath6, UpdateUser, dtBenefits);
        }

        public DataTable GetEmployeeType()
        {
            return addemployee.GetEmployeeType();
        }
    }
}
