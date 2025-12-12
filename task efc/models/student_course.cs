using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_efc.models
{
        [PrimaryKey(nameof(Student_Id),nameof(Course_Id))]
    internal class student_course
    {
        public int Student_Id { get; set; }
        public int Course_Id { get; set; }
    }
}
