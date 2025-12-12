using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_efc.models
{
    internal class Resourses
    {
        internal enum Types{ video, presentation, document, other }

        [Key]
        public int Resourse_ID { get; set; }
        public int courseId { get; set; }
        [Unicode,Column(TypeName ="nvarchar(50)")]
        public string? Name { get; set; }
         
        public Types? ResourceType { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
        [ForeignKey(nameof(courseId))]
        public Courses courses { get; set; }
        public int Course_Id { get; set; }

    }
}
