using DMS.DataAccess.Data;
using DMS.DataAccess.Repository.IRepository;
using DMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository
{
    public class ForwardDepartmentRepository : Repository<ForwardDepartment>, IForwardDepartmentRepository
    {
        private readonly ApplicationDBContext _db;
        public ForwardDepartmentRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }

        public void update(ForwardDepartment obj)
        {
            _db.ForwardDepartments.Update(obj);
        }
    }
}
