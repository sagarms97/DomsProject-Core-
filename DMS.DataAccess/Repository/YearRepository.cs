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
    public class YearRepository : Repository<Year>, IYearRepository
    {
        private  ApplicationDBContext _db;
        public YearRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }
        public void update(Year obj)
        {
           _db.AcademicYear.Update(obj);
        }
    }
}
