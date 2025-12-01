using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models.ViewModels
{
    public class InwardMasterVM
    {
        [Required]
        public string? SearchInwardNo { get; set; }
        public InwardMaster InwardMaster {  get; set; }

        [ValidateNever]
        public IEnumerable<InwardMaster> InwardMasterList { get; set; }      //Show data table / list

        
        [ValidateNever]
        public IEnumerable<SelectListItem> DepartmentListDropdown { get; set; }

        
        [ValidateNever]
        public IEnumerable<SelectListItem> MemberList { get; set; }
    }
}
