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
    public class OutwardMasterRepository : Repository<OutwardMaster>,IOutwardMasterRepository
    {
        private readonly ApplicationDBContext _db;

        public OutwardMasterRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }

        public void update(OutwardMaster obj)
        {
            _db.OutwardMaster.Update(obj);
        }
    }
}
