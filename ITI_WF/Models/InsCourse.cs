using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class InsCourse
    {
        public int InsId { get; set; }

        public int CrsId { get; set; }

        public string? Evaluation { get; set; }

        public Instructor Ins { get; set; } = null!;

        public Course Crs { get; set; } = null!;
    }
}
