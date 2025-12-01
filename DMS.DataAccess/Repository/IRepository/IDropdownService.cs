using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Repository.IRepository
{
    public interface IDropdownService
    {
        IEnumerable<SelectListItem> GetAcademicYears();
        IEnumerable<SelectListItem> GetDepartments();
        IEnumerable<SelectListItem> GetMembers();
        IEnumerable<SelectListItem> GetOnlyDepartments();

    }
}
