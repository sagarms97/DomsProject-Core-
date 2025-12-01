using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models.ViewModels
{
    public class DepartmentMemberVM
    {
        [ValidateNever]
        public string selectDeptName { get; set; }
       
        public DeptMembers DeptMembers { get; set; }

        [ValidateNever]
        public IEnumerable<DeptMembers> MembersList { get; set; }  // one more option for list the data in data table


        [ValidateNever]
        public IEnumerable<SelectListItem> DepartmentList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> YearList { get; set; }

        [ValidateNever]
        public IEnumerable<DepartmentCountDTO> MembersCount { get; set; }  // ✅ FIXED
    }

    public class DepartmentCountDTO
    {
        public string DepartmentName { get; set; }
        public int Count { get; set; }
    }
}
