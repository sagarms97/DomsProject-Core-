using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IYearRepository AcademicYear {  get; }
        IDepartmentRepository DepartmentMaster { get; }

        IDepartmentMemRepossitory DepartmentMember { get; }
        IInwardMasterRepository InwardMaster { get; }
        IOutwardMasterRepository OutwardMaster { get; }
        IForwardDepartmentRepository ForwardDepartment {  get; }
        void Save();
    }
}
