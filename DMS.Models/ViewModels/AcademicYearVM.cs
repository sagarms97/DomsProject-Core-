using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.Models.ViewModels
{
    public class AcademicYearVM
    {
        public Year Year { get; set; } = new Year();
        // public List<Year> YearList { get; set; } = new List<Year>();

        [ValidateNever]
        public IEnumerable<Year> YearList { get; set; }
    }
}
