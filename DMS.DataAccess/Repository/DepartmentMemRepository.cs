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
    public class DepartmentMemRepository : Repository<DeptMembers>, IDepartmentMemRepossitory
    {
        private ApplicationDBContext _db;
        public DepartmentMemRepository(ApplicationDBContext db) : base(db)
        {
            _db = db;
        }
        public void update(DeptMembers obj)
        {
            // _db.DepartmentMemberMaster.Update(obj);
            var objFromDb = _db.DepartmentMemberMaster.FirstOrDefault(u => u.MemberId == obj.MemberId);    // this is manual mapping
            if (objFromDb != null)
            {
                objFromDb.FirstName = obj.FirstName;
                objFromDb.MiddleName = obj.MiddleName;
                objFromDb.LastName = obj.LastName;
                objFromDb.Email = obj.Email;
                objFromDb.Phone = obj.Phone;
                objFromDb.Position = obj.Position;
                objFromDb.Status = obj.Status;
                objFromDb.AcademicYear = obj.AcademicYear;
                objFromDb.MemberType = obj.MemberType;
                objFromDb.DateOfJoining = obj.DateOfJoining;
                objFromDb.UpdatedDate = obj.UpdatedDate;
                if (obj.PhotoPath != null)
                {
                    objFromDb.PhotoPath = obj.PhotoPath;
                }

            }
        }
    }
}
