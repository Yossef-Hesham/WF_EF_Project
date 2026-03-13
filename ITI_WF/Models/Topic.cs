using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_WF.Models
{
    public class Topic
    {
        [Key]
        public int TopId { get; set; }

        public string? TopName { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
