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
    public class DepartmentRepository : Repository<DepartmentMaster>, IDepartmentRepository
    {
        private ApplicationDBContext _db;

        public DepartmentRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }
        public void update(DepartmentMaster obj)
        {
            _db.DepartmentMasters.Update(obj);
        }
    }
}
