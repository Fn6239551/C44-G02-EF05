using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Session01.Models
{
    //[PrimaryKey(nameof(CrsId),nameof(StdId))]
    public class StudentCourse
    {
        [ForeignKey(nameof(StudentCourse.Course))]
        public int CrsId { get; set; }
        public virtual Course Course { get; set; }
        //-------------------------------------
        [ForeignKey(nameof(Student))]
        public int StdId { get; set; }
        public virtual Student Student { get; set; }
    }
}
