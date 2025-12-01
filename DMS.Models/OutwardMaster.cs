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
    public class OutwardMaster
    {
        [Key]
        public int OutwardID { get; set; }
        public string? OutwardNo { get; set; }
        public int DepartmentID { get; set; }
        public DateTime OutwardDate { get; set; } = DateTime.Now;
        public string? RecipientName { get; set; }
        public string? Subject { get; set; }
        public string? Remarks { get; set; }
        public string? AcademicYear { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? Status { get; set; }
        [ValidateNever]
        public string? FilePath { get; set; }

        [ForeignKey("DepartmentID")]                                      //so add navigation property to the outward table
        [ValidateNever]
        public DepartmentMaster DepartmentMaster { get; set; }

    }
}
