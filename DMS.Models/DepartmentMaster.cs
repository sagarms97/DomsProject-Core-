using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models
{
    public class DepartmentMaster
    {
        [Key]
        public int DepartmentID { get; set; }
        [Required]
        public string? DepartmentName { get; set; }
        [Required]
        public string? DepartmentCode { get; set; }
        [Required]
        public string? Description { get; set; }
        public string? AcademicYear { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? Status { get; set; }


    }
}
