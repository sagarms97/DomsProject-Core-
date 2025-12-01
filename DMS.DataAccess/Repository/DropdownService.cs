using DMS.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository
{
    public class DropdownService : IDropdownService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DropdownService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<SelectListItem> GetAcademicYears()
        {
            return _unitOfWork.AcademicYear.GetAll().Select(u => new SelectListItem
            {
                Text = u.AcademicYear,
                Value = u.AcademicYear
            });
        }

        public IEnumerable<SelectListItem> GetDepartments()
        {
            var list = _unitOfWork.DepartmentMaster.GetAll()
     .Select(u => new SelectListItem
     {
         Text = u.DepartmentName,
         Value = u.DepartmentID.ToString()
     })
     .ToList();

            // Add “All” at first
            list.Insert(0, new SelectListItem
            {
                Text = "All Departments",
                Value = "-1"   // or "" depending on your logic
            });

            return list;

        }

        public IEnumerable<SelectListItem> GetOnlyDepartments()
        {
            return _unitOfWork.DepartmentMaster.GetAll().Select(u => new SelectListItem
            {
                Text = u.DepartmentName,
                Value = u.DepartmentID.ToString()
            });
        }
        public IEnumerable<SelectListItem> GetMembers()
        {
            return _unitOfWork.DepartmentMember.GetAll().Select(u => new SelectListItem
            {
                Text = u.FirstName,
                Value = u.MemberId.ToString()
            });
        }
    }
}
