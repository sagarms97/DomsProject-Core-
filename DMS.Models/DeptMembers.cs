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
    public class DeptMembers
    {
        [Key]
        public int MemberId { get; set; }
        public int DepartmentID { get; set; }          // adding this line table will not know this is forienkey to the DepartmentMember table
        public string? AcademicYear { get; set; }
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }

        [EmailAddress]
        [Required]
        public string? Email { get; set; }
        [Required]
        [RegularExpression(@"[0-9]{10}$", ErrorMessage = "Enter a valid Phone number")]
        public string? Phone { get; set; }
        public string? Position { get; set; }
        [Required]
        public string? MemberType { get; set; }
        public string? DateOfJoining { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        [ValidateNever]
        public string? PhotoPath { get; set; }



        [ForeignKey("DepartmentID")]                                      //so add navigation property to the Deptmember table
        [ValidateNever]
        public  DepartmentMaster DepartmentMaster { get; set; }

    }
}
