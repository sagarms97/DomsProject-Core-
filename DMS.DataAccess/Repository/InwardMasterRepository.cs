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

        // Method - 1
        //public void UpdateForwardedStatus(int InwardId, bool Forwarded)
        //{
        //    var obj = new InwardMaster
        //    {
        //        InwardID = InwardId,
        //        Forwarded = Forwarded
        //    };
        //    _db.InwardMaster.Attach(obj);
        //    _db.Entry(obj).Property(x => x.Forwarded).IsModified = true;
        //}


        // Method -2
        public void UpdateForwardedStatus(InwardMaster obj, params string[] properties)
        {
            _db.InwardMaster.Attach(obj);

            foreach (var property in properties)
            {
                _db.Entry(obj).Property(property).IsModified = true;
            }
        }

    }
}
