using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models
{
    public class InwardMaster
    {
        [Key]
        public int InwardID { get; set; }
        [Required]
        public string? InwardNo { get; set; }         
        public DateTime InwardDate { get; set; } = DateTime.Now;
        [Required]
        public string? ReceivedFrom { get; set; }
        public string? ModeOfReceipt { get; set; }
        public string? ReferenceNo { get; set; }

        [Required]
        public string? Subject { get; set; }
        [Required]
        public string? Description { get; set; }
        public string? Quantity { get; set; }
        [Required]
        public string? Unit { get; set; }
        public string? Priority { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? Status { get; set; }
        public string? AcademicYear { get; set; }
        [ValidateNever]
        public string? FilePath { get; set; }
        [ValidateNever]
        public string? PhotoScan { get; set; }

        public bool? Forwarded { get; set; } = false;
    }
}
