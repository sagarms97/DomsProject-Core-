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
    public  class InwardMasterRepository : Repository<InwardMaster>, IInwardMasterRepository
    {
        private readonly ApplicationDBContext _db;

        public InwardMasterRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }

        public void update(InwardMaster obj)
        {
            _db.InwardMaster.Update(obj);
        }
    }
}
