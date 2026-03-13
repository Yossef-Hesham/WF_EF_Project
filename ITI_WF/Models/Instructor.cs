using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class Instructor
    {
        [Key]

        public int InsId { get; set; }

        public string? InsName { get; set; }

        public string? InsDegree { get; set; }

        public decimal? Salary { get; set; }

        public int? DeptId { get; set; }

        public Department? Dept { get; set; }

        public ICollection<Department> Departments { get; set; } = new List<Department>();

        public ICollection<InsCourse> InsCourses { get; set; } = new List<InsCourse>();
    }
}
