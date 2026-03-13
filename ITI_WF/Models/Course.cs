using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    
        public class Course
        {
            [Key]
            public int CrsId { get; set; }

            public string? CrsName { get; set; }

            public int? CrsDuration { get; set; }

            public int? TopId { get; set; }

            public Topic? Top { get; set; }

            public ICollection<InsCourse> InsCourses { get; set; } = new List<InsCourse>();

            public ICollection<StudCourse> StudCourses { get; set; } = new List<StudCourse>();
        
    }
}
