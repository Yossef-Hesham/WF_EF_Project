using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class StudCourse
    {
        public int CrsId { get; set; }

        public int StId { get; set; }

        public int? Grade { get; set; }

        public Course Crs { get; set; } = null!;

        public Student St { get; set; } = null!;
    }
}
