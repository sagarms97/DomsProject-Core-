using DMS.DataAccess.Data;
using DMS.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDBContext _db;

        public IYearRepository AcademicYear {  get; private set; }
        public IDepartmentRepository DepartmentMaster { get; private set; }
        public IDepartmentMemRepossitory DepartmentMember { get; private set; }
        public IInwardMasterRepository InwardMaster { get; private set; }
        public IOutwardMasterRepository OutwardMaster { get; private set; }
        public IForwardDepartmentRepository ForwardDepartment {  get; private set; }
        public UnitOfWork(ApplicationDBContext db)
        {
            _db = db;
            AcademicYear = new YearRepository(_db);
            DepartmentMaster = new DepartmentRepository(_db);
            DepartmentMember = new DepartmentMemRepository(_db);
            InwardMaster = new InwardMasterRepository(_db);
            OutwardMaster = new OutwardMasterRepository(_db);
            ForwardDepartment = new ForwardDepartmentRepository(_db);
        }
        void IUnitOfWork.Save()
        {
            _db.SaveChanges();
        }
    }
}
