using DMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository.IRepository
{
    public interface IDepartmentRepository : IRepository<DepartmentMaster>
    {
        void update(DepartmentMaster obj);
    }
}
