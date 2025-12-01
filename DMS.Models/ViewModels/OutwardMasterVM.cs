using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models.ViewModels
{
    public class OutwardMasterVM
    {
        public OutwardMaster OutwardMaster { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> DepartmentList { get; set; }   // this for dropdown
        [ValidateNever]
        public IEnumerable<SelectListItem> YearList { get; set; }   // this for dropdown

        [ValidateNever]
        public IEnumerable<OutwardMaster> outwardMasterList { get; set; }
    }
}
