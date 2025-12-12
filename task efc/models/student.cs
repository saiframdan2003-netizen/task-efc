using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    internal class Student
    {
          [Key,Unicode(false)]
        public int Id { get; set; }
        
        public DateOnly? Birth_Date { get; set; }
        [Unicode,Column(TypeName ="nvarchar(100)")]
        public string Name { get; set; }
        [Unicode(false ),Column(TypeName ="varchar(10)")]
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public List<Courses> courses { get; set; }

    }
}
