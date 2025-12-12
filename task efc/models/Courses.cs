using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_efc.models
{
    internal class Courses
    {
        [Key]
        public int Course_Id { get; set; }
        [Unicode]
        public string? description { get; set; }
        public DateTime  End_Date{ get; set; }
 
        [Unicode,Column(TypeName ="nvarchar(80)")]
        public string Name { get; set; }
        public decimal price { get; set; }
        
        public DateTime Start_date { get; set; }
        public List<Student> Students { get; set; }


    }
}
