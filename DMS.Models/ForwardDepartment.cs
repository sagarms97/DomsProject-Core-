using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models
{
    public class ForwardDepartment
    {
        [Key]
        public int ForwardId { get; set; }
        public int InwardID { get; set; }
        public string InwardNo { get; set; }
        public int DepartmentID { get; set; }
        public int MemberID { get; set; }

        public string? ForwardedBy { get; set; }

        public DateTime? ForwardedDate { get; set; } = DateTime.Now;
        public string? ForwardedDocs { get; set; }
        public string? Remarks { get; set; }

        [ForeignKey("InwardID")]
        [ValidateNever]
        public InwardMaster InwardMaster { get; set; }

        [ForeignKey("DepartmentID")]
        [ValidateNever]
        public DepartmentMaster DepartmentMaster { get; set; }

        [ForeignKey("MemberID")]
        [ValidateNever]
        public DeptMembers DeptMembers  { get; set; }
       


    }
}
