using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class Department
    {
        [Key]

        public int DeptId { get; set; }

        public string? DeptName { get; set; }

        public string? DeptDesc { get; set; }

        public string? DeptLocation { get; set; }

        public int? DeptManager { get; set; }

        public DateOnly? ManagerHiredate { get; set; }

        public Instructor? DeptManagerNavigation { get; set; }

        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
