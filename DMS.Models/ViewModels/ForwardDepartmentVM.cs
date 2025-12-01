using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models.ViewModels
{
    public class ForwardDepartmentVM
    {
        [ValidateNever]
        public int MemberId { get; set; }

        [ValidateNever]
        public int DepartmentID { get; set; }
        [ValidateNever]
        public string selectDeptName { get; set; }
        public ForwardDepartment ForwardDepartment { get; set; }

        [ValidateNever]
        public IEnumerable<InwardMaster> InwardMasterList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> DepartmentList { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> DeptMembersList { get; set; }

      
    }
}
