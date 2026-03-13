using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class Student
    {
        [Key]
        public int StId { get; set; }

        public string? StFname { get; set; }

        public string? StLname { get; set; }

        public string? StAddress { get; set; }

        public int? StAge { get; set; }

        public int? DeptId { get; set; }

        public int? StSuper { get; set; }

        public Department? Dept { get; set; }

        public Student? StSuperNavigation { get; set; }

        public ICollection<Student> InverseStSuperNavigation { get; set; } = new List<Student>();

        public ICollection<StudCourse> StudCourses { get; set; } = new List<StudCourse>();
    }
}
