using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_efc.models
{
        enum contesnts{
       Application, pdf,zip, word
    }
    internal class HomeWork_Sub
    {
        public int? Id { get; set; }
        [Unicode(false)]
        public string? Content { get; set; }
        public contesnts? Content_Type { get; set; }
        public DateTime time { get; set; }
        public int Course_Id { get; set; }
        [ForeignKey(nameof(Course_Id))]
        public Courses courses { get; set; }
        public int Student_Id { get; set; }
        [ForeignKey(nameof(Student_Id))]
        public Student student { get; set; }
    }
}
